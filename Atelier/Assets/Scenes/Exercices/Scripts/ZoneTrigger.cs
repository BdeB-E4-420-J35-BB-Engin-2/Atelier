using System;
using UnityEditor.Rendering;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class ZoneTrigger : MonoBehaviour
    {
        private void Start()
        {
            
        }

        private void OnTriggerEnter(Collider other)
        {
            var message = $"[Image {Time.frameCount}] [Trigger Enter] - {name} - {other.gameObject.name}";
            Debug.Log(message);
        }
        
        private void OnTriggerExit(Collider other)
        {
            var message = $"[Image {Time.frameCount}] [Trigger Exit] - {name} - {other.gameObject.name}";
            Debug.Log(message);
        }
    }
}