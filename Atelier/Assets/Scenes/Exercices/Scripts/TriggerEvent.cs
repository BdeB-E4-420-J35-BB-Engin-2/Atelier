using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class TriggerEvent : MonoBehaviour
    {
        //[SerializeField] private UnityAction _onTriggered;
        public Action OnTriggeredEvent;

        private void OnTriggerEnter(Collider other)
        {
            Debug.Log("Triggered");
            OnTriggeredEvent?.Invoke();
        }
        
        // action Funciton tests
        private void TestActionFunction()
        {
            // Création d'une action lambda
            // ----------------------------
            Action lambda = () =>
            {
                Debug.Log("Triggered");
            };
            
            // appel de la fonction lambda
            lambda(); 
            lambda.Invoke();
            
            // Creation d'un pointeur sur fonction
            // -----------------------------------
            Action refTesFunc = TestFunc;
            refTesFunc();
            refTesFunc.Invoke();
        }

        void TestFunc()
        {
            Debug.Log("Test");
        }
    }
}