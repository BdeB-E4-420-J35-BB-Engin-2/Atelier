using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public  class GlobalEvent: MonoBehaviour
    {
        public static event Action OnTriggeredEvent;
        
        public static void TriggerEvent()
        {
            OnTriggeredEvent?.Invoke();
        }
    }
}