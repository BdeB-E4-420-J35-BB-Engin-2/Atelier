using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class LerpMotion : MonoBehaviour
    {
        [SerializeField] private Vector3 _offset = new(0f, 3f, 0f);
        [SerializeField] private float _duration = 1f;

        private Vector3 _startPoint;

        private void Start()
        {
            _startPoint = transform.position;
        }

        private void Update()
        {
            transform.position = Vector3.Lerp(_startPoint, _startPoint + _offset, Time.time / _duration);
        }
    }
}