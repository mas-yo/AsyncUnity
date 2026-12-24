using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AsyncUnity.Core;
using Core;
using CSharpFunctionalExtensions;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;

namespace AsyncUnity.Core
{
    public static class AsyncScene
    {

        public class ReactionTask
        {
            public UniTask Task { get; set; }
            public CancellationTokenSource Cts { get; set; }
        }
        
        private static async UniTask RunAfterAsync(UniTask previous, Func<CancellationToken, UniTask> reaction, CancellationToken token)
        {
            await previous;
            
            if (token.IsCancellationRequested)
            {
                return;
            }

            await reaction(token).SuppressCancellationThrow();
        }
        public static Queue<GameEvent> SetupEventReaction(GameEntityBase entity, CancellationToken token)
        {
            var eventQueue = new Queue<GameEvent>();

            if (entity.GetEventReactionFunc == null)
            {
                return eventQueue;
            }

            var currentReaction = new ReactionTask()
            {
                Task = UniTask.CompletedTask,
                Cts = CancellationTokenSource.CreateLinkedTokenSource(token)
            };
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    while (eventQueue.TryDequeue(out var evt))
                    {
                        var reaction = entity.GetEventReactionFunc(evt);
                        if (reaction.HasNoValue)
                        {
                            continue;
                        }

                        if (reaction.Value.CancelCurrentReaction)
                        {
                            currentReaction.Cts.Cancel();
                            var newCts = CancellationTokenSource.CreateLinkedTokenSource(token);
                            currentReaction = new ReactionTask()
                            {
                                Task = reaction.Value.Reaction(newCts.Token).SuppressCancellationThrow(),
                                Cts = newCts
                            };
                        }
                        else
                        {
                            currentReaction.Task = RunAfterAsync(currentReaction.Task, reaction.Value.Reaction, currentReaction.Cts.Token);
                        }
                    }
                },
                token).Forget();

            return eventQueue;
        }
        
        private struct EntitySet
        {
            public GameEntityBase Entity;
            public Queue<GameEvent> EventQueue;
        }

        public static async UniTask StartAsync(
            IList<GameEntityBase> entities,
            Func<GameEntityBase, IEnumerable<GameEntityBase>> getInteractorFunc,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);

            var entitySets = entities.Select(x => new EntitySet()
            {
                Entity = x,
                EventQueue = SetupEventReaction(x, tokenSource.Token),
            });

            foreach (var entity in entities)
            {
                if (entity.InitializeFunc != null)
                {
                    await entity.InitializeFunc(token);
                }
            }

            await foreach (var _ in UniTaskAsyncEnumerable.EveryUpdate())
            {
                foreach (var en in entitySets)
                {
                    en.Entity.UpdateFunc();
                    var e = getInteractorFunc(en.Entity);
                    foreach (var interactor in e)
                    {
                        var ev = en.Entity.InteractFunc(interactor);
                        en.EventQueue.Enqueue(ev);
                    }
                }
            }
            
            tokenSource.Cancel();
        }
    }
}