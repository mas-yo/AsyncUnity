using System;
using System.Collections.Generic;
using System.Threading;
using AsyncUnity.Sample.Views;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using AsyncUnity.Core;
using Core;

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

        public struct GameLogicComponent
        {
        }

        public record InputComponent : GameComponent
        {
            public Vector3 Move;

            public static InputComponent Update()
            {
                var x = 0f;
                var z = 0f;
                x += Keyboard.current.aKey.isPressed ? -1 : 0;
                x += Keyboard.current.dKey.isPressed ? 1 : 0;
                z += Keyboard.current.wKey.isPressed ? 1 : 0;
                z += Keyboard.current.sKey.isPressed ? -1 : 0;
                return new InputComponent
                {
                    Move = new Vector3(x, 0f, z)
                };
            }
        }

        public record CameraTargetComponent : GameComponent
        {
            public Vector3 Target;
        }
        public record FieldEntityComponent : GameComponent
        {
            public FieldEntityView View { get; init; }

            public static FieldEntityComponent UpdateWithInput(FieldEntityComponent self, InputComponent input)
            {
                self.View.Move(input.Move);
                return self;
            }
        }

        public struct CameraComponent
        {
            public GameCamera GameCamera { get; init; }
            public static CameraComponent Update(CameraComponent self, CameraTargetComponent target)
            {
                self.GameCamera.SetTarget(target.Target);
                return self;
            }
        }

        private static GameEntityBase CreatePlayer(FieldEntityView view)
        {
            var entity = new GameEntityBase();
            entity.SetComponent(new CameraTargetComponent());
            entity.SetComponent(new InputComponent());
            entity.SetComponent(new FieldEntityComponent() { View = view } );
            return entity;
        }

        private static GameEntityBase CreateObject(FieldEntityView view)
        {
            var entity = new GameEntityBase();
            entity.SetComponent(new FieldEntityComponent() { View = view } );
            return entity;
        }

        private static async UniTask<GameEntity<CameraComponent>> CreateCameraAsync(IReadOnlyFieldEntityView view)
        {
            var camera = await GameCamera.CreateAsync();
            return new GameEntity<CameraComponent>
            {
                UpdateFunc = () =>
                {
                    camera.SetTarget(view.Position);
                }
            };
        }

        public static GameEvent[] Interaction(GameEntityBase entity1, GameEntityBase entity2)
        {
            if (entity1 is GameEntity<InputComponent> && entity2 is GameEntity<GameLogicComponent>
                || entity1 is GameEntity<GameLogicComponent> && entity2 is GameEntity<InputComponent>)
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


        public static async UniTask<Result> StartAsync(CancellationToken token)
        {

            var tokenSource = CancellationTokenSource.CreateLinkedTokenSource(token);
        
            await SceneManager.LoadSceneAsync("EmptyScene", LoadSceneMode.Single);
            
            var entities = new List<GameEntityBase>();

            var gameLogic = new GameEntity<GameLogicComponent>();
            var controllerInput = new GameEntity<InputComponent>();

            var playerView = await FieldEntityView.CreateAsync("Prefabs/FieldEntityView", Vector3Int.zero, "");
            var someObjectView = await FieldEntityView.CreateAsync("Prefabs/FieldEntityView", Vector3Int.zero, "");
            var player = CreatePlayer(playerView);
            var someObject = CreateObject(someObjectView);
            
            var cameraEntity = await CreateCameraAsync(playerView);
            
            entities.Add(gameLogic);
            entities.Add(controllerInput);
            entities.Add(cameraEntity);
            entities.Add(player);
            entities.Add(someObject);

            await AsyncScene.StartAsync(
                async (token) =>
                {
                    GameComponentUpdater.UpdateWithAllEntities(entities, CameraComponent.Update);
                    GameComponentUpdater.Update(entities, InputComponent.Update);
                    GameComponentUpdater.UpdateInSameEntity<FieldEntityComponent, InputComponent, FieldEntityComponent>(entities, FieldEntityComponent.UpdateWithInput);
                },
                
                tokenSource.Token);
            
            tokenSource.Cancel();

            return new Result();
        }
        
    }
}