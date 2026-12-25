using AsyncUnity.Core;
using AsyncUnity.Sample.Views;
using AsyncUnity.Sample.Events;
using CSharpFunctionalExtensions;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace AsyncUnity.Sample.Entities
{
    
    public struct FieldObjectComponent
    {
        public bool IsPlayerControlled;
        public IReadOnlyFieldObjectView View { get; init; }
    }
    public static class FieldObject
    {
        public static async UniTask<GameEntity<FieldObjectComponent>> CreateAsync(bool isPlayer)
        {
            var view = await FieldObjectView.CreateAsync("Prefabs/FieldEntityView", Vector3Int.zero, "");

            return new GameEntity<FieldObjectComponent>()
            {
                GetComponentFunc = () => new  FieldObjectComponent() { IsPlayerControlled = isPlayer, View = view },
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
        
    }
}