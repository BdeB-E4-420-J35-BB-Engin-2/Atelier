using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class RespawnZone : MonoBehaviour
    {
        public Action Respawn;
        
        private void OnTriggerEnter(Collider other)
        {
            Respawn?.Invoke();
        }
    }
}