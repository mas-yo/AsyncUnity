using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AsyncUnity.Core;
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

            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    await entity.UpdateFunc(eventQueue.Dequeue, token);
                },
                token).Forget();

            return eventQueue;
        }
        
        private struct InteractorCacheEntry
        {
            public GameEntityBase Entity;
            public Maybe<int> ExpireFrameCount;
        }

        public static async UniTask StartAsync(
            IList<GameEntityBase> entities,
            Func<GameEntityBase, GameEntityBase> getInteractorFunc,
            Func<GameEvent[]> getEventFunc,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            // var events = new List<GameEvent>();

            var entitiesAndEvents = entities.Select(x => 
                (Entity: x, EventQueue: SetupUpdate(x, token), InteractorCache: new List<InteractorCacheEntry>()));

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

                foreach (var en in entitiesAndEvents)
                {
                    var e = getInteractorFunc(en.Entity);
                    var ev = en.Entity.InteractFunc(e);
                    en.EventQueue.Enqueue(ev);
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