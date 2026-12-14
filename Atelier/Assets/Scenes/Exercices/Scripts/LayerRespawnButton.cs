using UnityEngine;

namespace Scenes.Exercices.Scripts
{
    public class LayerRespawnButton : RespawnButton
    {
        [SerializeField] private LayerMask _filter;
        
        private bool CanTrigger(LayerMask mask)
        {
            var layerMask = (1 << mask);
            return _filter == layerMask;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (CanTrigger(other.gameObject.layer))
                GlobalEvent.TriggerEvent();
        }
    }
}