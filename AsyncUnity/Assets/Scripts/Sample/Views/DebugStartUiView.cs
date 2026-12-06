using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace AsyncUnity.Sample.Views
{
    public class DebugStartUiView
    {
        private readonly DebugStartUiViewComponents _components;
        
        public static async UniTask<DebugStartUiView> CreateAsync(CancellationToken token)
        {
            var prefab = await Resources.LoadAsync<GameObject>("Prefabs/DebugStartUi");
            var obj = (GameObject)Object.Instantiate(prefab);
            var components = obj.GetComponent<DebugStartUiViewComponents>();
            return new DebugStartUiView(components);
        }
        
        private DebugStartUiView(DebugStartUiViewComponents components)
        {
            _components = components;
        }

        public async UniTask OnClickButtonAsync(CancellationToken token)
        {
            await _components.StartButton.OnClickAsync(token);
        }
    }
}