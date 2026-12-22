using System;
using System.Collections.Generic;
using System.Threading;
using Core;
using CSharpFunctionalExtensions;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public class GameEntity<T> : GameEntityBase
    {
        public Func<T> GetComponentFunc { get; init; }

    }
    public class GameEntityBase
    {
        public Func<Func<GameEvent>, CancellationToken, UniTask> UpdateFunc { get; init; }
        public Func<GameEvent, CancellationToken, (UniTask, int)> GetEventTaskFunc { get; init; }
        public Func<CancellationToken, UniTask> InitializeFunc { get; init; }
        public Func<GameEntityBase, Maybe<CacheParams>> HasInteractionFunc { get; init; }
        public Func<GameEntityBase, GameEvent> InteractFunc { get; init; }
    }
}