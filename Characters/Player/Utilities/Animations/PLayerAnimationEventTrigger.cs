using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    public class PLayerAnimationEventTrigger : MonoBehaviour
    {
        private Player player;

        private void Awake()
        {
            player = transform.parent.GetComponent<Player>();
        }

        public void TriggerOnMovementStateAnimationEnterEvent()
        {
            if(IsInAnimationTransition())//检查是否在动画过渡中
            {
                Debug.LogWarning("Animation transition is in progress, cannot trigger OnMovementStateAnimationEnterEvent.");
                return;
            }

            player.OnMovementStateAnimationEnterEvent();
        }

        public void TriggerOnMovementStateAnimationExitEvent()
        {
            if (IsInAnimationTransition())//检查是否在动画过渡中
            {
                Debug.LogWarning("Animation transition is in progress, cannot trigger OnMovementStateAnimationEnterEvent.");
                return;
            }

            player.OnMovementStateAnimationExitEvent();
        }

        public void TriggerOnMovementStateAnimationTransitionEvent()
        {
            if (IsInAnimationTransition())//检查是否在动画过渡中
            {
                Debug.LogWarning("Animation transition is in progress, cannot trigger OnMovementStateAnimationEnterEvent.");
                return;
            }

            player.OnMovementStateAnimationTransitionEvent();
        }

        private bool IsInAnimationTransition(int layerIndex=0)
        {
            return player.Animator.IsInTransition(layerIndex);
        }

    }
}
