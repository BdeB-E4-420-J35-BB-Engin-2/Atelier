using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class RespawnButton : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            GlobalEvent.TriggerEvent();
        }
    }
}