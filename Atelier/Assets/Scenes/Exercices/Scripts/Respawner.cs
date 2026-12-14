using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class Respawner : MonoBehaviour
    {
        private Vector3 _respawnPoint;
        private Rigidbody _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            GlobalEvent.OnTriggeredEvent += Respawn;
            _respawnPoint = transform.position;
        }

        private void OnDestroy()
        {
            GlobalEvent.OnTriggeredEvent -= Respawn;
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.name.Equals("Ground"))
                return;
            
            Respawn();
        }

        [ContextMenu("Respawn")]
        public void Respawn()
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

        private void OnDrawGizmos()
        {
            if (_respawnPoint != null)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawWireSphere(_respawnPoint, 0.5f);
            }
        }
    }
}