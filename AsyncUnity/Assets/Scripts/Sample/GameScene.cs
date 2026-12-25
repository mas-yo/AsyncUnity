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

        private static IEnumerable<GameEntityBase> EnumerateInteractor(IReadOnlyList<GameEntityBase> entities, GameEntity<FieldObjectComponent> fieldObject)
        {
            foreach (var other in entities)
            {
                if (fieldObject.GetComponent().IsPlayerControlled && other is GameEntity<InputComponent>)
                {
                    yield return other;
                }

                if (other is GameEntity<FieldObjectComponent>)
                {
                    yield return other;
                }
            }
        }

        private static IEnumerable<GameEntityBase> GetInteractor(IReadOnlyList<GameEntityBase> entities, GameEntityBase entity)
        {
            var interactor = new List<GameEntityBase>();
            if (entity is GameEntity<FieldObjectComponent> fieldEntity)
            {
                interactor.AddRange(EnumerateInteractor(entities, fieldEntity));
            }

            return interactor;
        }

        public static async UniTask<Result> StartAsync(CancellationToken token)
        {

            using var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);

            try
            {
                await SceneManager.LoadSceneAsync("EmptyScene", LoadSceneMode.Single);

                var entities = new List<GameEntityBase>();

                var input = Input.Create();
                var player = await FieldObject.CreateAsync(true);
                var someObject = await FieldObject.CreateAsync(false);

                var camera = await Camera.CreateAsync(player.GetComponent().View);

                entities.Add(input);
                entities.Add(camera);
                entities.Add(player);
                entities.Add(someObject);

                await AsyncScene.StartAsync(entities,
                    (e) => GetInteractor(entities, e),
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