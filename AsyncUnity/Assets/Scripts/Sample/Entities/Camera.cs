using AsyncUnity.Core;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample.Entities
{
    public struct CameraComponent
    {
            
    }

    public static class Camera
    {
        public static async UniTask<GameEntity<CameraComponent>> CreateAsync(IReadOnlyFieldObjectView view)
        {
            var camera = await GameCamera.CreateAsync();
            return new GameEntity<CameraComponent>
            {
                UpdateFunc = () =>
                {
                    camera.SetTarget(view.Position);
                }
            };
        }

    }
}