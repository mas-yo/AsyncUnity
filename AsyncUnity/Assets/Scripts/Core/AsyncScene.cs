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

        public static void SetupProcessEvent<TEvent>(IEnumerable<TEvent> events, IInteractable<TEvent> entity, CancellationToken token)
        {
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    await entity.ProcessEventsAsync(events, token);
                    
                },
                token).Forget();
        }

        public static void SetupUpdate(IUpdatable updatable, CancellationToken token)
        {
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAsync(
                _ =>
                {
                    updatable.Update();
                }, token).Forget();
        }

        public static async UniTask StartAsync<TEntity, TEvent>(
            IEnumerable<TEntity> entities,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            var events = new List<TEvent>();

            foreach (var entity in entities)
            {
                if (entity is IInteractable<TEvent> intaractable)
                {
                    SetupProcessEvent(events, intaractable, token);
                }

                if (entity is IUpdatable updatable)
                {
                    SetupUpdate(updatable, token);
                }

                if (entity is IInitializable initializable)
                {
                    await initializable.InitializeAsync();
                }
            }

            await foreach (var _ in UniTaskAsyncEnumerable.EveryUpdate())
            {
                events.Clear();
                var intaractables = entities.Where(e => e is IInteractable<TEvent>).Cast<IInteractable<TEvent>>().ToArray();
                foreach (var self in intaractables)
                {
                    foreach (var other in intaractables)
                    {
                        events.AddRange(self.CreateEvents(other));
                    }
                }
            }
            
            tokenSource.Cancel();
        }
    }
}