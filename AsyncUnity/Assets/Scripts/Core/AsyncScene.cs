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

        public static void SetupProcessEvent(IEnumerable<GameEvent> events, GameEntity entity, CancellationToken token)
        {
            if (entity.ProcessEventFunc == null)
            {
                return;
            }
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    var copy = events.ToArray();
                    await entity.ProcessEventFunc(copy, token);
                    
                },
                token).Forget();
        }

        public static void SetupUpdate(GameEntity entity, CancellationToken token)
        {
            if (entity.UpdateFunc == null)
            {
                return;
            }
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAsync(
                _ =>
                {
                    entity.UpdateFunc();
                }, token).Forget();
        }

        public static async UniTask StartAsync(
            IEnumerable<GameEntity> entities,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            var events = new List<GameEvent>();

            foreach (var entity in entities)
            {
                SetupProcessEvent(events, entity, token);
                SetupUpdate(entity, token);

                if (entity.InitializeFunc != null)
                {
                    await entity.InitializeFunc(token);
                }
            }

            await foreach (var _ in UniTaskAsyncEnumerable.EveryUpdate())
            {
                events.Clear();
                foreach (var self in entities)
                {
                    if (self.MakeEventFunc == null)
                    {
                        continue;
                    }
                    foreach (var other in entities)
                    {
                        events.AddRange(self.MakeEventFunc(other));
                    }
                }
            }
            
            tokenSource.Cancel();
        }
    }
}