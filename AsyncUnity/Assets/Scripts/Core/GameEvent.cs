// using System;
// using System.Collections.Generic;
// using System.Linq;
//
// namespace AsyncUnity.Core
// {
//     
//     public class GameEvent<TEntity, TEvent>
//     {
//         public TEvent EventType { get; init; }
//         
//         public TEntity ActorEntity { get; private set; }
//         public TEntity ReceiverEntity { get; private set; }
//
//         public GameEvent(TEvent eventType, TEntity actorEntity, TEntity receiverEntity)
//         {
//             EventType = eventType;
//             ActorEntity = actorEntity;
//             ReceiverEntity = receiverEntity;
//         }
//     }
//
//     // public class GameEventListener
//     // {
//     //     public GameEntity TargetEntity { get; init; }
//     //     public GameEventType EventType { get; init; }
//     //     public Action<IReadOnlyGameEntity> EventListener { get; init; }
//     //
//     //     public IEnumerable<GameEvent> EnumerateTargetEvents()
//     //     {
//     //         return TargetEntity.GameEvents.Where(e => e.EventType == EventType);
//     //     }
//     // }
// }
