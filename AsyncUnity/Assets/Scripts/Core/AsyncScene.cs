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

        // public static TEvent[] CreateEvents<TEvent>(IEnumerable<IInteractable<TEvent>> entities)
        // {
        //     var events = new List<TEvent>();
        //     foreach (var entity in entities)
        //     {
        //         foreach (var entity2 in entities)
        //         {
        //             events.AddRange(entity.CreateEvents(entity2));
        //         }
        //     }
        //     return  events.ToArray();
        // }

        public static Queue<GameEvent> SetupUpdate(GameEntityBase entity, CancellationToken token)
        {
            var eventQueue = new Queue<GameEvent>();

            if (entity.UpdateFunc == null)
            {
                return eventQueue;
            }

            Maybe<(UniTask Task, int Priority, CancellationTokenSource tokenSource)> currentTask = Maybe.None;

            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    await UniTask.WaitUntil(eventQueue.Any, PlayerLoopTiming.Update, token);

                    while (eventQueue.TryDequeue(out var evt))
                    {
                        var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
                        var (task, priority) = entity.GetEventTaskFunc(evt, tokenSource.Token);

                        if (currentTask.HasValue && currentTask.Value.Priority < priority)
                        {
                            currentTask.Value.tokenSource.Cancel();
                            currentTask = Maybe.From((task, priority, tokenSource));
                            task.Forget();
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