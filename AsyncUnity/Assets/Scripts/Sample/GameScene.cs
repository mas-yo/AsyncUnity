using System.Collections.Generic;
using System.Threading;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;
using AsyncUnity.Core;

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

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
        
            await SceneManager.LoadSceneAsync("GameScene", LoadSceneMode.Single);
            
            var entities = new List<GameEntity>();

            var camera = await GameCamera.CreateAsync();
            
            entities.Add(camera);

            await AsyncScene.StartAsync<GameEntity, GameEvent>(entities, tokenSource.Token);


            // await Game.SetupGameAsync(
            //     environmentAccessor,
            //     () => retry = true,
            //     () => nextStage = true,
                //     tokenSource.Token);


            
            tokenSource.Cancel();

            return new Result();
        }
        
    }
}