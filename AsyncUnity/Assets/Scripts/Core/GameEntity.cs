using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public class GameEntity
    {
        public Func<GameEntity, GameEvent[]> MakeEventFunc { get; init; }
        public Func<IEnumerable<GameEvent>, CancellationToken, UniTask> ProcessEventFunc { get; init; }
        public Func<CancellationToken, UniTask> InitializeFunc { get; init; }
        public Action UpdateFunc { get; init; }

    }
}