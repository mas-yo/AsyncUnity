using AsyncUnity.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

namespace AsyncUnity.Sample.Entities
{
    public struct InputComponent
    {
        public Vector3 moveInput;
        //TODO: attack button and so on.
    }

    public static class Input
    {
        public static GameEntity<InputComponent> Create()
        {
            var move = Vector3.zero;
            return new GameEntity<InputComponent>()
            {
                GetComponentFunc = () => new InputComponent() { moveInput = move },
                UpdateFunc = () =>
                {
                    float x = 0f;
                    float z = 0f;
                    if (Keyboard.current.aKey.wasPressedThisFrame)
                    {
                        x -= 1f;
                    }
                    if (Keyboard.current.dKey.wasPressedThisFrame)
                    {
                        x += 1f;
                    }
                    if (Keyboard.current.wKey.wasPressedThisFrame)
                    {
                        z += 1f;
                    }
                    if (Keyboard.current.sKey.wasPressedThisFrame)
                    {
                        z -= 1f;
                    }

                    move = new Vector3(x, 0f, z);
                }
            };
        }
        
    }
}