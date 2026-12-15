using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class CurveMotion : MonoBehaviour
    {
        [SerializeField] private Vector3 _offset = new(0f, 3f, 0f);
        [SerializeField] private float _duration = 1f;
        [SerializeField] private AnimationCurve _curve = AnimationCurve.Linear(0f, 0f, 1f, 1f);

        private Vector3 _startPoint;

        private void Start()
        {
            _startPoint = transform.position;
        }

        private void Update()
        {
            // permet d'Appliquer un mouvement continu indéfiniment
            var p = Mathf.PingPong(Time.time / _duration, 1f);

            // la courbe est parcouru continuellement de gauche à droite
            var t = _curve.Evaluate(p);

            // on applique le lerp (entre 0 et 1) à chaque pas 
            transform.position = Vector3.LerpUnclamped(_startPoint, _startPoint + _offset, t);
        }
    }
}