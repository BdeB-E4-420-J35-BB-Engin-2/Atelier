using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class TriggerRespawn : MonoBehaviour
    {
        [SerializeField] private RespawnZone _respawnZone;
        [SerializeField] private Transform _respawnPoint;
        
        private Rigidbody _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void Start()
        {
            _respawnZone.Respawn = OnRespawn;
        }

        private void OnDestroy()
        {
            _respawnZone.Respawn = null;
        }

        private void OnRespawn()
        {
            if (_rigidbody)
            {
                _rigidbody.position = _respawnPoint.position;
                _rigidbody.linearVelocity = Vector3.zero;
                _rigidbody.angularVelocity = Vector3.zero;
            }
            else
                transform.position = _respawnPoint.position;
        }
    }
}