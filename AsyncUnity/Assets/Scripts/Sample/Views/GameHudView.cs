using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Sample.Views
{
    public class GameHudView
    {
        private readonly GameHudViewComponents _components;


        public async static UniTask<GameHudView> CreateAsync(CancellationToken token)
        {
            return new GameHudView(null);
        }

        private GameHudView(GameHudViewComponents components)
        {
            _components = components;
        }

        public IReadOnlyList<string> ButtonEvents => _components.ButtonEventListener.Events;


    }
}