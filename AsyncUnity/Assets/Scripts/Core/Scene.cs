using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AsyncUnity.Core;
using Core;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.Linq;

namespace AsyncUnity
{
    public static class Scene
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

        public static void SetupProcessEvent<TEntity, TEvent>(IEnumerable<GameEvent<TEntity, TEvent>> events, IInteractable<TEntity, TEvent> entity, CancellationToken token)
        {
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    await entity.ProcessEventsAsync(events);
                    
                },
                token).Forget();
        }

        public static void SetupUpdate(IUpdatable updatable, CancellationToken token)
        {
            UniTaskAsyncEnumerable.EveryUpdate().ForEachAwaitAsync(
                async _ =>
                {
                    updatable.Update();
                }, token).Forget();
        }
        public static void BeforeStart()
        {
            //create eneities
            //StartAsync
            
        }

        public static async UniTask StartAsync<TEntity, TEvent>(
            IEnumerable<TEntity> entities,
            Func<IReadOnlyList<GameEvent<TEntity, TEvent>>, UniTask> eventProcessor,
            CancellationToken token
        )
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
            var events = new List<GameEvent<TEntity, TEvent>>();

            foreach (var entity in entities)
            {
                if (entity is IInteractable<TEntity, TEvent> intaractable)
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
                var intaractables = entities.Where(e => e is IInteractable<TEntity, TEvent>).Cast<IInteractable<TEntity, TEvent>>().ToArray();
                foreach (var self in intaractables)
                {
                    foreach (var other in intaractables)
                    {
                        events.AddRange(self.CreateEvents(other));
                    }
                }
                
                await eventProcessor(events);
            }
        }
    }
}