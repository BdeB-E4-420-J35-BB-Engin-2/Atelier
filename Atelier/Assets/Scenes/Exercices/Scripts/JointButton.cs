using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class JointButton : MonoBehaviour
    {
        [SerializeField] private float _pressDistance = 0.15f;
        [SerializeField] private Renderer _lamp;

        private float _restDistance;
        private bool _isPressed = false; // garde l'état du bouton

        private void Awake()
        {
            _restDistance = transform.localPosition.y;
            if (_lamp)
                _lamp.material.color = Color.red;
        }

        private void Update()
        {
            if (!_lamp)
                return;

            var distance = _restDistance - transform.localPosition.y;
            var distanceReached = distance > _pressDistance;
            if (_isPressed == distanceReached) 
                return;
            // Si mon état change, je met à jour _isPressed
            _isPressed = distanceReached;
            
            _lamp.material.color = _isPressed ? Color.green: Color.red;
        }
    }
}