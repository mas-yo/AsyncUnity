using System;
using System.Collections.Generic;
using System.Threading;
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
        public Func<CancellationToken, UniTask> InitializeFunc { get; init; }
        public FUnc<GameEntityBase, Maybe<int>> HasInteractionFunc { get; init; }
        public Func<GameEntityBase, GameEvent> InteractFunc { get; init; }
    }
}