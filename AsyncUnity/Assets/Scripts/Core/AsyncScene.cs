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

        public static Queue<GameEvent> SetupUpdate(GameEntityBase entity, CancellationToken token)
        {
            var eventQueue = new Queue<GameEvent>();

            if (entity.UpdateFunc == null)
            {
                return eventQueue;
            }

            var currentReaction = Maybe<(GameEventReaction Reaction, CancellationTokenSource Cts)>.None;
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    var winnerReaction = Maybe<GameEventReaction>.None;
                    while (eventQueue.TryDequeue(out var evt))
                    {
                        //TODO: get whether cancel or reserve next, rather than priority
                        var reaction = entity.GetEventReactionFunc(evt);
                        if (reaction.HasNoValue)
                        {
                            continue;
                        }
                        if (currentReaction.HasValue && currentReaction.Value.Reaction.Priority >= reaction.Value.Priority)
                        {
                            continue;
                        }
                        if (winnerReaction.HasValue && winnerReaction.Value.Priority > reaction.Value.Priority)
                        {
                            continue;
                        }
                        winnerReaction = reaction.Value;
                    }

                    if (winnerReaction.HasValue)
                    {
                        if (currentReaction.HasValue)
                        {
                            currentReaction.Value.Cts.Cancel();
                        }

                        var reaction = winnerReaction.Value;
                        var newCts = CancellationTokenSource.CreateLinkedTokenSource(token);
                        currentReaction = (reaction, newCts);

                        UniTask.Void(async () =>
                        {
                            try
                            {
                                await reaction.Reaction(newCts.Token);
                            }
                            catch (Exception e) when (e is not OperationCanceledException)
                            {
                                // Debug.LogException(e);
                            }
                            finally
                            {
                                if (!newCts.IsCancellationRequested)
                                {
                                    currentReaction = Maybe.None;
                                }
                                newCts.Dispose();
                            }
                        });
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