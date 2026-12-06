using AsyncUnity.Views;
using UnityEngine;

namespace AsyncUnity.Sample.Views
{
    public class GameEntityViewComponents : MonoBehaviour
    {
        [SerializeField] public Transform Transform;
        [SerializeField] public Animator? Animator;
        [SerializeField] public AnimationEventListener? AnimationEventListener;
    }
}