using System.Threading;
using AsyncUnity.Views;
using UnityEngine;
using Cysharp.Threading.Tasks;
using MessagePack;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace AsyncUnity.Scenes
{
    public class TitleScene
    {
        public struct Result
        {
        }

        public static async UniTask<Result> StartAsync(string apiBaseUrl, string apiVersion, CancellationToken token)
        {
            await SceneManager.LoadSceneAsync("TitleScene", LoadSceneMode.Single);

            var titleUiView = await TitleUiView.CreateAsync(token);

            await titleUiView.OnClickButtonAsync(token);
            
            return new Result();
        }
    }
}
