using System;
using System.Collections.Generic;
using System.Threading;
using Core;
using Cysharp.Threading.Tasks;

namespace AsyncUnity.Core
{
    public class GameEntity<T> : GameEntityBase
    {
        public Func<T> GetComponentFunc { get; init; }

    }
    public class GameEntityBase
    {
        private Dictionary<Type, GameComponent> _components = new();

        public void SetComponent<T>(T component) where T : GameComponent
        {
            _components[typeof(T)] = component;
        }
        public bool HasComponent<T>()
        {
            return _components.ContainsKey(typeof(T));
        }
        public bool TryGetComponent<T>(out T component) where T : GameComponent
        {
            if (_components.ContainsKey(typeof(T)))
            {
                component = _components[typeof(T)] as T;
                return true;
            }

            component = null;
            return false;
        }
        public Func<IEnumerable<GameComponent>> GetComponentsFunc { get; init; }
        public Func<IEnumerable<GameEvent>, CancellationToken, UniTask> ProcessEventFunc { get; init; }
        public Func<CancellationToken, UniTask> InitializeFunc { get; init; }
        public Action UpdateFunc { get; init; }
        
    }
}