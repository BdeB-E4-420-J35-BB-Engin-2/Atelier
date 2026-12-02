using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class CollisionLogger : MonoBehaviour
    {
        bool isCollision;
        string message;

        private void OnCollisionEnter(Collision collision)
        {
            message = $"[Image {Time.frameCount}] [Collision] - {name} - {collision.gameObject.name}";
            Debug.Log(message);
            //isCollision = true;
        }

        private void OnGUI()
        {
            //GUILayout.Label(message);
        }
    }
}