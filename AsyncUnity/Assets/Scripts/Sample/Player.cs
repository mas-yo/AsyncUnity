using System.Collections.Generic;
using AsyncUnity.Core;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample
{
    public class Player : GameEntity, IInteractable<GameEntity, GameEvent>
    {
        
        public GameEvent<GameEntity, GameEvent>[] CreateEvents(IInteractable<GameEntity, GameEvent> otherEntity)
        {
            
        }

        public async UniTask ProcessEventsAsync(IEnumerable<GameEvent<GameEntity, GameEvent>> events)
        {
            
        }
   
    }
}