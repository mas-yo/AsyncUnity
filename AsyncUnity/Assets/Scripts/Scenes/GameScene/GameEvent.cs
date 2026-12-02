using System;
using System.Collections.Generic;
using System.Linq;

namespace AsyncUnity.Scenes.GameScene
{
    public enum GameEventType
    {
        EntityOver,
        EntityAttack,
        EntityCollision,
    }
    
    public partial class GameEvent
    {
        public GameEventType EventType { get; init; }
        
        public string EventTypeName => EventType.ToString();
        
        public GameEntity ActorEntity { get; private set; }

        public GameEvent(GameEventType eventType, GameEntity actor)
        {
            EventType = eventType;
            ActorEntity = actor;
        }
    }

    public class GameEventListener
    {
        public GameEntity TargetEntity { get; init; }
        public GameEventType EventType { get; init; }
        public Action<IReadOnlyGameEntity> EventListener { get; init; }

        public IEnumerable<GameEvent> EnumerateTargetEvents()
        {
            return TargetEntity.GameEvents.Where(e => e.EventType == EventType);
        }
    }
}
