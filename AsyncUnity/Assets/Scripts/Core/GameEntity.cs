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
        public Func<T> GetComponent { get; init; }

    }
    public class GameEntityBase
    {
        public Action Update { get; init; }
        public Func<GameEvent, Maybe<(Func<CancellationToken, UniTask> Reaction, bool CancelCurrentReaction)>> GetEventReaction { get; init; }
        public Func<CancellationToken, UniTask> Initialize { get; init; }
        public Func<GameEntityBase, Maybe<GameEvent>> MakeEvent { get; init; }
    }
}