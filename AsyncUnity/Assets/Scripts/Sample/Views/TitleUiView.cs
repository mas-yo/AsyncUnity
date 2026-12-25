using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace AsyncUnity.Sample.Views
{
    public class TitleUiView
    {
        private readonly TitleUiViewComponents _components;
        
        public static async UniTask<TitleUiView> CreateAsync(CancellationToken token)
        {
            var prefab = await Resources.LoadAsync<GameObject>("Prefabs/TitleUi");
            var obj = (GameObject)Object.Instantiate(prefab);
            var components = obj.GetComponent<TitleUiViewComponents>();
            return new TitleUiView(components);
        }
        
        private TitleUiView(TitleUiViewComponents components)
        {
            _components = components;
        }

        public async UniTask OnClickButtonAsync(CancellationToken token)
        {
            await _components.StartButton.OnClickAsync(token);
        }
        
    }
}