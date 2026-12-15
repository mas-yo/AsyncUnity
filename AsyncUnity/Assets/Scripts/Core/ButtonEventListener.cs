using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Core
{
    public class ButtonEventListener : MonoBehaviour
    {
        [SerializeField] private readonly Button[] _buttons;
        private int _currentIndex = 0;
        private List<string>[] _events = { new(), new() };
        public IReadOnlyList<string> Events => _events[_currentIndex];
        
        private void OnButtonEvent(string param)
        {
            var index = Math.Abs(_currentIndex - 1);
            _events[index].Add(param);
        }

        private void Start()
        {
            foreach (var button in _buttons)
            {
                button.onClick.AddListener(() => OnButtonEvent(button.name));
            }
            
        }

        private void OnDestroy()
        {
            foreach (var button in _buttons)
            {
                button.onClick.RemoveAllListeners();
            }
        }

        private void LateUpdate()
        {
            _events[_currentIndex].Clear();
            _currentIndex = Math.Abs(_currentIndex - 1);
        }

    }
}