using System;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace Core
{
    public readonly struct GameEventReaction
    {
        public Func<CancellationToken, UniTask> Reaction { get; init; }
        public readonly bool CancelCurrentReaction { get; init; }
    }
}