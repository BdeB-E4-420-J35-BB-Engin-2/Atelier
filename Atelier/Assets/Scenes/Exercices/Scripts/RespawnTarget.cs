using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class RespawnTarget : MonoBehaviour
    {
        private Vector3 _respawnPoint;
        private Rigidbody _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            _respawnPoint = transform.position;
            GlobalEvent.OnTriggeredEvent += Respawn;
        }

        private void OnDestroy()
        {
            GlobalEvent.OnTriggeredEvent -= Respawn;
        }

        private void Respawn()
        {
            if (_rigidbody)
            {
                _rigidbody.position = _respawnPoint;
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;
            }
            else
                transform.position = _respawnPoint;
        }
    }
}