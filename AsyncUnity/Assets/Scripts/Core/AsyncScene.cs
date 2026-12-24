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
        public static Queue<GameEvent> SetupUpdate(GameEntityBase entity, CancellationToken token)
        {
            var eventQueue = new Queue<GameEvent>();

            if (entity.UpdateFunc == null)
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
        
        // private struct InteractorCacheEntry
        // {
        //     public GameEntityBase Entity;
        //     public CacheParams CacheParams;
        // }

        private struct EntitySet
        {
            public GameEntityBase Entity;
            public Queue<GameEvent> EventQueue;
            // public List<InteractorCacheEntry> InteractorCache;
        }

        public static async UniTask StartAsync(
            IList<GameEntityBase> entities,
            Func<GameEntityBase, IEnumerable<GameEntityBase>> getInteractorFunc,
            // Func<GameEvent[]> getEventFunc,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            // var events = new List<GameEvent>();

            var entitySets = entities.Select(x => new EntitySet()
            {
                Entity = x,
                EventQueue = SetupUpdate(x, tokenSource.Token),
                // InteractorCache = new List<InteractorCacheEntry>()
            });

            foreach (var entity in entities)
            {
                // SetupUpdate(events, entity, token);

                if (entity.InitializeFunc != null)
                {
                    await entity.InitializeFunc(token);
                }
            }

            await foreach (var _ in UniTaskAsyncEnumerable.EveryUpdate())
            {
                // events.Clear();
                // events.AddRange(getEventFunc());

                foreach (var en in entitySets)
                {
                    var e = getInteractorFunc(en.Entity);
                    foreach (var interactor in e)
                    {
                        var ev = en.Entity.InteractFunc(interactor);
                        en.EventQueue.Enqueue(ev);
                    }
                }

                // for (int i = 0; i < entities.Count; i++)
                // {
                //     var entity1 = entities[i];
                //     events.AddRange(makeEventFunc(entity1));
                //     for (int j = i + 1; j < entities.Count; j++)
                //     {
                //         var entity2 = entities[j];
                //         events.AddRange(interactionFunc(entity1, entity2));
                //     }
                // }
                
                //call event listener
                // foreach (var entity in entities)
                // {
                //     foreach (var ev in events)
                //     {
                //         entity.EventSelectorFunc(ev);
                //         
                //     }
                // }
            }
            
            tokenSource.Cancel();
        }
    }
}