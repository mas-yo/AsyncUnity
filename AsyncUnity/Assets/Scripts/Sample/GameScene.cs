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
using Core;
using CSharpFunctionalExtensions;
using UnityEditor.Experimental.GraphView;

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


        public record MoveIntentEvent : GameEvent
        {
            public Vector3 input;
        }

        public record AttackHitEvent : GameEvent
        {
            public GameEntity<FieldEntityComponent> Attacker;
            public GameEntity<FieldEntityComponent> Target;

        }

        public record AttackButtonEvent : GameEvent
        {
            
        }

        public struct GameLogicComponent
        {
        }

        public struct InputComponent
        {
            public Vector3 moveInput;
            //TODO: attack button and so on.
        }

        public struct FieldEntityComponent
        {
            public bool IsPlayerControlled;
            public IReadOnlyFieldEntityView View { get; init; }
        }

        public struct CameraComponent
        {
            
        }

        public struct GameHudComponent
        {
            public GameHudView View;
        }

        private static GameEntity<FieldEntityComponent> CreatePlayer(FieldEntityView view)
        {
            return new GameEntity<FieldEntityComponent>()
            {
                GetComponentFunc = () => new  FieldEntityComponent() { IsPlayerControlled = true, View = view },
                GetEventReactionFunc = (gameEvent) =>
                {
                    if (gameEvent is AttackButtonEvent)
                    {
                        return ((c) => view.PlayAnimationAndWaitAsync("attack"), false);
                    }

                    if (gameEvent is AttackHitEvent atk && atk.Target.GetComponentFunc().View == view)
                    {
                        return ((c) => view.PlayAnimationAndWaitAsync("damage"), true);
                    }

                    if (gameEvent is MoveIntentEvent mv)
                    {
                        //TODO check whether current state is cancellable
                        bool cancel = true;
                        if (cancel)
                        {
                            return ((c) => view.MoveAsync(view.Position + mv.input, c), cancel);
                        }
                    }
                    return Maybe.None;

                },
                MakeEventFunc = (otherEntity) =>
                {
                    if (otherEntity is GameEntity<InputComponent> input)
                    {
                        var move = input.GetComponentFunc().moveInput;
                        if (move == Vector3.zero)
                        {
                            return Maybe.None;
                        }

                        return new MoveIntentEvent()
                        {
                            input = move,
                        };
                    }
                    return Maybe.None;
                }
            };
        }

        private static GameEntity<FieldEntityComponent> CreateObject(FieldEntityView view)
        {
            return new GameEntity<FieldEntityComponent>()
            {
                GetComponentFunc = () => new  FieldEntityComponent() { View = view },
            };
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

        private static async UniTask<GameEntity<InputComponent>> CreateInputAsync()
        {
            var move = Vector3.zero;
            return new GameEntity<InputComponent>()
            {
                GetComponentFunc = () => new InputComponent() { moveInput = move },
                UpdateFunc = () =>
                {
                    float x = 0f;
                    float z = 0f;
                    if (Keyboard.current.aKey.wasPressedThisFrame)
                    {
                        x -= 1f;
                    }
                    if (Keyboard.current.dKey.wasPressedThisFrame)
                    {
                        x += 1f;
                    }
                    if (Keyboard.current.wKey.wasPressedThisFrame)
                    {
                        z += 1f;
                    }
                    if (Keyboard.current.sKey.wasPressedThisFrame)
                    {
                        z -= 1f;
                    }

                    move = new Vector3(x, 0f, z);
                }
            };
        }

        private static async UniTask<GameEntity<GameHudComponent>> CreateHudAsync(CancellationToken token)
        {
            var view = await GameHudView.CreateAsync(token);
            return new GameEntity<GameHudComponent>()
            {
                GetComponentFunc = () => new GameHudComponent() { View = view },
            };
        }


        private static IEnumerable<GameEntityBase> EnumerateInteractor(IReadOnlyList<GameEntityBase> entities, GameEntity<FieldEntityComponent> fieldEntity)
        {
            foreach (var other in entities)
            {
                if (fieldEntity.GetComponentFunc().IsPlayerControlled && other is GameEntity<InputComponent>)
                {
                    yield return other;
                }

                if (other is GameEntity<FieldEntityComponent>)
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
            if (entity is GameEntity<FieldEntityComponent> fieldEntity)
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

                var input = await CreateInputAsync();
                var playerView = await FieldEntityView.CreateAsync("Prefabs/FieldEntityView", Vector3Int.zero, "");
                var someObjectView = await FieldEntityView.CreateAsync("Prefabs/FieldEntityView", Vector3Int.zero, "");
                var player = CreatePlayer(playerView);
                var someObject = CreateObject(someObjectView);

                var cameraEntity = await CreateCameraAsync(playerView);

                entities.Add(input);
                entities.Add(gameLogic);
                entities.Add(cameraEntity);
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