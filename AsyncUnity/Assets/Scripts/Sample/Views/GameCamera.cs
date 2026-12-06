using System;
using AsyncUnity.Core;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Object = UnityEngine.Object;

namespace AsyncUnity.Sample.Views
{
    public class GameCamera
    {
        private readonly GameCameraComponents _components;
        
        public static async UniTask<GameCamera> CreateAsync()
        {
            var prefab = await Resources.LoadAsync<GameObject>("Prefabs/GameCamera");
            var obj = (GameObject)Object.Instantiate(prefab);
            var components = obj.GetComponent<GameCameraComponents>();
            
            return new GameCamera(components);
        }

        private GameCamera(GameCameraComponents components)
        {
            _components = components;
        }

        public void SetTarget(Vector3 target)
        {
            var t = new Vector3(target.x, 0f, target.z);
            _components.transform.position = t + new Vector3(0, 14, -2f);
            _components.transform.LookAt(t + new Vector3(0, 0, 6.5f));
        }

        public Vector3 WorldToScreenPoint(Vector3 position)
        {
            return _components.Camera.WorldToScreenPoint(position);
        }
        
    }
}