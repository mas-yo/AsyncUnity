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
        public Func<IEnumerable<GameEvent>, CancellationToken, UniTask> ProcessEventFunc { get; init; }
        public Func<CancellationToken, UniTask> InitializeFunc { get; init; }
        public Action UpdateFunc { get; init; }
        
    }
}