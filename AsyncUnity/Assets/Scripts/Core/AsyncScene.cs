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

        public static void SetupUpdate(IEnumerable<GameEvent> events, GameEntityBase entity, CancellationToken token)
        {
            if (entity.UpdateFunc == null)
            {
                return;
            }
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    await entity.UpdateFunc(events.ToArray, token);
                },
                token).Forget();
        }
        
        
        public struct EntityAccessor
        {
            public Func<IEnumerable<GameEntityBase>> Entities;
            public Func<GameEntityBase, GameEntityBase> GetNearEntity;
        }

        public static async UniTask StartAsync(
            IList<GameEntityBase> entities,
            Func<GameEvent[]> getEventFunc,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            var events = new List<GameEvent>();

            foreach (var entity in entities)
            {
                SetupUpdate(events, entity, token);

                if (entity.InitializeFunc != null)
                {
                    await entity.InitializeFunc(token);
                }
            }

            await foreach (var _ in UniTaskAsyncEnumerable.EveryUpdate())
            {
                events.Clear();
                events.AddRange(getEventFunc());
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