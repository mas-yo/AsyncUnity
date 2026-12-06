using System.Collections.Generic;
using AsyncUnity.Core;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public interface IInteractable<TEntity, TEvent>
    {

        public GameEvent<TEntity, TEvent>[] CreateEvents(IInteractable<TEntity, TEvent> otherEntity);
        public UniTask ProcessEventsAsync(IEnumerable<GameEvent<TEntity, TEvent>> events);

    }
}