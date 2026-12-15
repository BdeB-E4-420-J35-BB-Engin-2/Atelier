using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class SquatchStretch : MonoBehaviour
    {
        [SerializeField] private float _height;

        private Vector3 _initialScale;
        private float _groundY;

        const float ballSize = 1.0f;

        private void Awake()
        {
            _initialScale = transform.localScale;
            _groundY = transform.position.y;
        }

        private void Update()
        {
            var position = transform.position;
            var ratioY = (position.y - _groundY) / _height;
            var rationXZ = 1f - ratioY;

            // 1 = taille normale : écrasée au sol (0.65), étirée en haut (1.35)
            var stretchY = Remap(ratioY, 0f, 1f, 0.65f, 1.35f);
            var stretchXZ = Remap(rationXZ, 0f, 1f, 0.65f, 1.35f); 

            var scaleY = _initialScale.y * stretchY;
            transform.localScale = new Vector3(_initialScale.x * stretchXZ, scaleY,
                _initialScale.z * stretchXZ);

            // Garde le bas de la balle au même niveau qu'au repos
            position.y += (ballSize * 0.5f) * (scaleY - _initialScale.y);
            transform.position = position;
        }

        private float Remap(float value, float inMin, float inMax, float outMin, float outMax)
        {
            var t = Mathf.InverseLerp(inMin, inMax, value); // normalise en 0..1 (clampé)
            return Mathf.Lerp(outMin, outMax, t);             // projette dans la nouvelle plage (clampé)
        }
    }
}
