using System.Collections.Generic;
using System.Threading;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using AsyncUnity.Core;
using AsyncUnity.Sample.Entities;
using Camera = AsyncUnity.Sample.Entities.Camera;
using Input = AsyncUnity.Sample.Entities.Input;

namespace AsyncUnity.Sample
{
    public static class GameScene
    {

        public enum ResultNext
        {
            NoStage,
            NextStage,
            Retry,
        }
        public struct Result
        {
            public ResultNext ResultNext;
        }

        public static async UniTask<Result> StartAsync(CancellationToken token)
        {

            using var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);

            try
            {
                await SceneManager.LoadSceneAsync("EmptyScene", LoadSceneMode.Single);

                var entityContainer = new GameEntityContainer();

                var input = Input.Create();
                var player = await FieldObject.CreateAsync(true);
                var someObject = await FieldObject.CreateAsync(false);

                var camera = await Camera.CreateAsync(player.GetComponent().View);

                entityContainer.Add(input);
                entityContainer.Add(camera);
                entityContainer.Add(player);
                entityContainer.Add(someObject);

                await AsyncScene.StartAsync(entityContainer.Entities,
                    entityContainer.GetInteractor,
                    tokenSource.Token);
            }
            finally
            {
                tokenSource.Cancel();
            }
            

            return new Result();
        }
        
    }
}