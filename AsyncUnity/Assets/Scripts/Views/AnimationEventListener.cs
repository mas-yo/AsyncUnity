using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace AsyncUnity.Views
{
    public class AnimationEventListener : MonoBehaviour
    {
        private int _currentIndex = 0;
        private List<string>[] _events = { new(), new() };
        public IReadOnlyList<string> Events => _events[_currentIndex];
        
        public void OnAnimationEvent(string param)
        {
            var index = Math.Abs(_currentIndex - 1);
            _events[index].Add(param);
        }

        private void LateUpdate()
        {
            _events[_currentIndex].Clear();
            _currentIndex = Math.Abs(_currentIndex - 1);
        }
        
    }
}
