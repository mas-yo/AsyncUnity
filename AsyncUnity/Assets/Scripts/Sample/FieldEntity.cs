using System.Collections.Generic;
using System.Threading;
using AsyncUnity.Core;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample
{
    public class FieldEntity : GameEntity, IInteractable<GameEvent>
    {
        private readonly FieldEntityView _view;
        public IReadOnlyFieldEntityView View => _view;
        
        public GameEvent[] CreateEvents(IInteractable<GameEvent> otherEntity)
        {
            return new[] { new GameEvent() };
        }

        public async UniTask ProcessEventsAsync(IEnumerable<GameEvent> events, CancellationToken token)
        {
            foreach (var e in events)
            {
                if (e is MoveInput m)
                {
                    await _view.MoveAsync(m.Input, token);
                }
            }
        }
   
    }
}