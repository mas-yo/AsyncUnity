using AsyncUnity.Core;
using UnityEngine;

namespace AsyncUnity.Sample.Events
{
    public record MoveIntentEvent : GameEvent
    {
        public Vector3 input;
    }
}