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


        public record MoveInputEvent : GameEvent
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
            
        }

        public struct FieldEntityComponent
        {
            public IReadOnlyFieldEntityView View { get; init; }
        }

        public struct CameraComponent
        {
            
        }

        public struct GameHudComponent
        {
            public GameHudView View;
        }

        private static UniTask<T> WaitEvent<T>(Func<GameEvent[]> getEventFunc, CancellationToken token)
        where T : GameEvent
        {
            return UniTask.WaitUntilValueChanged(getEventFunc, (func) =>
            {
                var res = func().FirstOrDefault(x => x is T) as T;
                return res;
            },
                PlayerLoopTiming.Update, null, token);
        }

        private static GameEntity<FieldEntityComponent> CreatePlayer(FieldEntityView view)
        {
            return new GameEntity<FieldEntityComponent>()
            {
                GetComponentFunc = () => new  FieldEntityComponent() { View = view },
                UpdateFunc = async (getEventFunc, token) =>
                {
                    Func<CancellationToken, UniTask<AttackHitEvent>> waitAttackHit = (c) => WaitEvent<AttackHitEvent>(getEventFunc, c);
                    Func<CancellationToken, UniTask<AttackButtonEvent>> waitAttackButton =
                        (c) => WaitEvent<AttackButtonEvent>(getEventFunc, c);

                    await UniTaskUtil.WaitAndCancel(
                        token,
                        waitAttackHit,
                        waitAttackButton
                    );
                    
                    //
                    // Debug.Log("attack");
                    //
                    // var x = 0f;
                    // var z = 0f;
                    // x += Keyboard.current.aKey.isPressed ? -1 : 0;
                    // x += Keyboard.current.dKey.isPressed ? 1 : 0;
                    // z += Keyboard.current.wKey.isPressed ? 1 : 0;
                    // z += Keyboard.current.sKey.isPressed ? -1 : 0;
                    // await view.MoveAsync(view.Position + new Vector3(x, 0f, z), token);
                    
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
                UpdateFunc = async (events, token) =>
                {
                    camera.SetTarget(view.Position);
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

        public static GameEvent[] Interaction(GameEntityBase entity1, GameEntityBase entity2)
        {
            var events = new List<GameEvent>();
            if (entity1 is GameEntity<FieldEntityComponent> e1 && entity2 is GameEntity<FieldEntityComponent> e2)
            {
                if (e1.GetComponentFunc().View.AnimationEvents.Contains("Attack"))
                {
                    if (Vector3.Distance(e1.GetComponentFunc().View.Position, e2.GetComponentFunc().View.Position) <
                        0.5f)
                    {
                        events.Add(new AttackHitEvent()
                        {
                            Attacker = e1,
                            Target = e2,
                        });
                    }
                }
            }
            return events.ToArray();
        }

        public static GameEvent[] MakeEvent(GameEntityBase entity)
        {
            var events = new List<GameEvent>();

            if (entity is GameEntity<GameHudComponent> hud)
            {
                if (hud.GetComponentFunc().View.ButtonEvents.Contains("AttackButton"))
                {
                    events.Add(new AttackButtonEvent());
                }
            }
            
            return events.ToArray();
        }

        private static GameEvent[] MakeEvents(IReadOnlyList<GameEntityBase> entities)
        {
            var events = new List<GameEvent>();
            for (int i = 0; i < entities.Count; i++)
            {
                var entity1 = entities[i];
                events.AddRange(MakeEvent(entity1));
                for (int j = i + 1; j < entities.Count; j++)
                {
                    var entity2 = entities[j];
                    events.AddRange(Interaction(entity1, entity2));
                }
            }

            return events.ToArray();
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

            await AsyncScene.StartAsync(entities,
                () => MakeEvents(entities),
                tokenSource.Token);
            
            tokenSource.Cancel();

            return new Result();
        }
        
    }
}