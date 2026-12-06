using System;
using System.Collections.Generic;
using System.Threading;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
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


        public record MoveInputEvent : GameEvent
        {
            public Vector3 input;
        }


        public static async UniTask<Result> StartAsync(CancellationToken token)
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
        
            await SceneManager.LoadSceneAsync("EmptyScene", LoadSceneMode.Single);
            
            var entities = new List<GameEntity>();

            var gameLogic = new GameEntity();

            var controllerInput = new GameEntity()
            {
                MakeEventFunc = (e) =>
                {
                    if (e == gameLogic)
                    {
                        var x = 0f;
                        var z = 0f;
                        x += Keyboard.current.aKey.isPressed ? -1 : 0;
                        x += Keyboard.current.dKey.isPressed ? 1 : 0;
                        z += Keyboard.current.wKey.isPressed ? 1 : 0;
                        z += Keyboard.current.sKey.isPressed ? -1 : 0;
                        return new [] { new MoveInputEvent()
                        {
                            input = new Vector3(x, 0f, z)
                        }};
                    }

                    return Array.Empty<GameEvent>();
                }
            };

            var playerView = await FieldEntityView.CreateAsync("Prefabs/FieldEntityView", Vector3Int.zero, "");
            var player = new GameEntity()
            {
                MakeEventFunc = (e) =>
                {
                    return new GameEvent[] { };
                },
                ProcessEventFunc = async (events, token) =>
                {
                    foreach (var e in events)
                    {
                        if (e is MoveInputEvent input)
                        {
                            await playerView.MoveAsync(playerView.Position + input.input, token);
                        }

                    }
                }
            };
            
            var camera = await GameCamera.CreateAsync();
            camera.SetTarget(playerView.Position);
            var cameraEntity = new GameEntity()
            {
                UpdateFunc = () =>
                {
                    // camera.SetTarget(playerView.Position);
                }
            };
            
            entities.Add(gameLogic);
            entities.Add(controllerInput);
            entities.Add(cameraEntity);
            entities.Add(player);

            await AsyncScene.StartAsync(entities, tokenSource.Token);
            
            tokenSource.Cancel();

            return new Result();
        }
        
    }
}