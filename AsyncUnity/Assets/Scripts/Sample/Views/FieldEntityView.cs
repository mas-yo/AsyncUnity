using System.Collections.Generic;
using UnityEngine;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using AsyncUnity.Scenes.Game1;
using System.Threading;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Object = UnityEngine.Object;

namespace AsyncUnity.Sample.Views
{
    public interface IReadOnlyFieldEntityView
    {
        public string Name { get; }
        public Vector3 Position { get; }
        public bool IsMoving { get; }
        public float MovingProgress { get; }
        public Quaternion Rotation { get; }

        public IReadOnlyList<string>? AnimationEvents { get; }
        
    }
    public class FieldEntityView : IReadOnlyFieldEntityView
    {
        private const float MoveDuration = 0.2f;

        public string Name { get; set; }
        public Vector3 Position => _components.Transform.position;
        public bool IsMoving => _currentMoveTween != null && _currentMoveTween.IsActive() && _currentMoveTween.IsPlaying();

        public IReadOnlyList<string>? AnimationEvents => _components.AnimationEventListener?.Events;
        
        private TweenerCore<Vector3, Vector3, VectorOptions>? _currentMoveTween;
        private TweenerCore<Quaternion, Quaternion, NoOptions>? _currentRotateTween;
        public float MovingProgress => _currentMoveTween?.ElapsedPercentage() ?? 0f;

        public Quaternion Rotation => _components.Transform.rotation;
        
        private FieldEntityViewComponents _components;
        // private Queue<string> _animationEvents = new Queue<string>();

        
        public static async UniTask<FieldEntityView> CreateAsync(string prefabPath, Vector3Int position, string name)
        {
            var prefab = await Resources.LoadAsync<GameObject>(prefabPath);
            var obj = (GameObject)Object.Instantiate(prefab);
            obj.name = name;
            obj.transform.position = GridMap.GridPositionToWorld(position);
            var components = obj.GetComponent<FieldEntityViewComponents>();
            
            return new FieldEntityView(components, name);
        }

        private FieldEntityView(FieldEntityViewComponents components, string name)
        {
            Name = name;
            _components = components;
        }

        public void PlayAnimation(string name)
        {
            _components.Animator.Play(name, -1, 0f);
        }

        public async UniTask PlayAnimationAndWaitAsync(string name)
        {
            PlayAnimation(name);
            await WaitAnimationEndAsync(name);
        }

        public async UniTask WaitAnimationEndAsync(string name)
        {
            await UniTask.WaitUntil(() => 
            {
                var stateInfo = _components.Animator.GetCurrentAnimatorStateInfo(0);
                return stateInfo.IsName(name) && stateInfo.normalizedTime >= 1.0f;
            });
        }

        public void ChangeMoveTarget(Vector3 pos)
        {
            if (_currentMoveTween != null)
            {
                _currentMoveTween.ChangeEndValue(pos, snapStartValue: true);
            }
        }

        public void Move(Vector3 addPos)
        {
            _components.Transform.position += addPos;
        }

        public async UniTask MoveAsync(Vector3 nextPos, CancellationToken token)
        {
            if (_currentMoveTween != null)
            {
                _currentMoveTween.Kill();
            }
            var linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, _components.GetCancellationTokenOnDestroy());
            _currentMoveTween = _components.Transform.DOMove(nextPos, MoveDuration).SetEase(Ease.Linear);
            await _currentMoveTween.ToUniTask(TweenCancelBehaviour.Kill, linkedTokenSource.Token);
        }
        public async UniTask RotateAsync(Quaternion nextRot, CancellationToken token)
        {
            if (_currentRotateTween != null)
            {
                _currentRotateTween.Kill();
            }
            var linkedTokenSource = CancellationTokenSource.CreateLinkedTokenSource(token, _components.GetCancellationTokenOnDestroy());
            _currentRotateTween = _components.Transform.DORotateQuaternion(nextRot, MoveDuration / 2f);
            await _currentRotateTween.ToUniTask(TweenCancelBehaviour.Kill, linkedTokenSource.Token);
        }
        private async UniTask TurnAsync(Vector3 eulerAngles)
        {
            var nextRot = Quaternion.Euler(eulerAngles);
            await _components.Transform
                .DORotateQuaternion(nextRot, MoveDuration / 2f)
                .AsyncWaitForCompletion()
                .AsUniTask();
        }

    }
}