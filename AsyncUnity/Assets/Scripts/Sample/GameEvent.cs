using UnityEngine;

namespace AsyncUnity.Sample
{
    public record GameEvent
    {
    }

    public record MoveInput : GameEvent
    {
        public Vector3 Input { get; set; }
    }
}