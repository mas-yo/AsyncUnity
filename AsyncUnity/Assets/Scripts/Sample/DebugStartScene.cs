using System;
using Cysharp.Threading.Tasks;
using System.Threading;
using AsyncUnity.Sample.Views;
using AsyncUnity.Views;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Object = UnityEngine.Object;

namespace AsyncUnity.Sample
{
    public static class DebugStartScene
    {
        public struct Result
        {
        }

        public static async UniTask<Result> StartAsync(CancellationToken token)
        {
            await SceneManager.LoadSceneAsync("DebugStartScene", LoadSceneMode.Single);

            var debugStartUiView = await DebugStartUiView.CreateAsync(token);

            await debugStartUiView.OnClickButtonAsync(token);
            
            return new Result();
        }
    }
}