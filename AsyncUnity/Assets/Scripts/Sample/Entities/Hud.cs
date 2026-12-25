using System.Threading;
using AsyncUnity.Core;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample.Entities
{
    public struct GameHudComponent
    {
        public GameHudView View;
    }

    public static class Hud
    {
        public static async UniTask<GameEntity<GameHudComponent>> CreateAsync(CancellationToken token)
        {
            var view = await GameHudView.CreateAsync(token);
            return new GameEntity<GameHudComponent>()
            {
                GetComponent = () => new GameHudComponent() { View = view },
            };
        }
    }
}