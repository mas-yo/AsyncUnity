using System.Collections.Generic;
using System.Threading;
using AsyncUnity.Core;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public interface IInteractable<TEvent>
    {

        public TEvent[] CreateEvents(IInteractable<TEvent> otherEntity);
        public UniTask ProcessEventsAsync(IEnumerable<TEvent> events, CancellationToken token);

    }
}