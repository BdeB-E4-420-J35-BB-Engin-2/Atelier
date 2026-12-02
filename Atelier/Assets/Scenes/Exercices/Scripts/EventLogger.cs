using System;
using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class EventLogger : MonoBehaviour
    {
        private float _defaultFrameRate;
        private float _defaultFixedRate;
        
        // Initialisation
        private void Awake() => Debug.Log($"[Image {Time.frameCount}] - {name} Awake");
        private void OnEnable() => Debug.Log($"[Image {Time.frameCount}] - {name} OnEnable");

        // Start game loop
        private void Start()
        {
            Application.targetFrameRate = 60;
            _defaultFrameRate = 1f/Time.unscaledDeltaTime;
            _defaultFixedRate = Time.timeScale * (1f/Time.fixedDeltaTime);

            Debug.Log($"[Image {Time.frameCount}] - {name} Start");
            Debug.Log($"[FrameRate] - {_defaultFrameRate} FPS");
            Debug.Log($"[FixedRate] - {_defaultFixedRate} FPS");
        }

        private void Update()
        {
            Debug.Log("Update");
        }

        private void FixedUpdate()
        {
            Debug.Log("FixedUpdate");
        }

        // Release
        private void OnDisable() => Debug.Log($"[Image {Time.frameCount}] - {name} OnDisable");
        private void OnDestroy() => Debug.Log($"[Image {Time.frameCount}] - {name} OnDestroy");
        
        //debug
        private void OnGUI()
        {
            var defaultFrameRate = 1f/Time.unscaledDeltaTime;
            var defaultFixedRate = Time.timeScale * (1f/Time.fixedDeltaTime);
            GUILayout.Label($"[FrameRate] - {defaultFrameRate:F2} FPS");
            GUILayout.Label($"[FixedRate] - {defaultFixedRate:F2} FPS");
        }
    }
}