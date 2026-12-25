using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using AsyncUnity.Core;
using AsyncUnity.Core.Utils;
using AsyncUnity.Sample.Entities;
using Core;
using CSharpFunctionalExtensions;
using UnityEditor.Experimental.GraphView;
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





        public struct GameLogicComponent
        {
        }



        public struct GameHudComponent
        {
            public GameHudView View;
        }


        private static async UniTask<GameEntity<GameHudComponent>> CreateHudAsync(CancellationToken token)
        {
            var view = await GameHudView.CreateAsync(token);
            return new GameEntity<GameHudComponent>()
            {
                GetComponentFunc = () => new GameHudComponent() { View = view },
            };
        }


        private static IEnumerable<GameEntityBase> EnumerateInteractor(IReadOnlyList<GameEntityBase> entities, GameEntity<FieldObjectComponent> fieldObject)
        {
            foreach (var other in entities)
            {
                if (fieldObject.GetComponentFunc().IsPlayerControlled && other is GameEntity<InputComponent>)
                {
                    yield return other;
                }

                if (other is GameEntity<FieldObjectComponent>)
                {
                    yield return other;
                }
            }
        }

        private static IEnumerable<GameEntityBase> EnumerateInteractor(IReadOnlyList<GameEntityBase> entities, GameEntity<InputComponent> input)
        {
            foreach (var other in entities)
            {
                if (other is GameEntity<GameLogicComponent>)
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

            if (entity is GameEntity<InputComponent> input)
            {
                interactor.AddRange(EnumerateInteractor(entities, input));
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

                var gameLogic = new GameEntity<GameLogicComponent>();

                var input = Input.Create();
                var player = await FieldObject.CreateAsync(true);
                var someObject = await FieldObject.CreateAsync(false);

                var camera = await Camera.CreateAsync(player.GetComponentFunc().View);

                entities.Add(input);
                entities.Add(gameLogic);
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