using System.Threading;
using AsyncUnity.Sample.Views;
using AsyncUnity.Views;
using UnityEngine;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace AsyncUnity.Sample
{
    public class TitleScene
    {
        public struct Result
        {
        }

        public static async UniTask<Result> StartAsync(CancellationToken token)
        {
            await SceneManager.LoadSceneAsync("TitleScene", LoadSceneMode.Single);

            var titleUiView = await TitleUiView.CreateAsync(token);

            await titleUiView.OnClickButtonAsync(token);
            
            return new Result();
        }
    }
}
