using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    public interface IState
    {
        public void Enter();
        public void Exit();
        public void HandleInput();
        public void Update();
        public void PhysicsUpdate();
        public void OnAnimationEnterEvent();//可用于动画进入第一帧时免伤
        public void OnAnimationExitEvent();//可用于动画进入最后一帧时免伤
        public void OnAnimationTransitionEvent();//当动画进入某帧时用于转换其他状态
        public void OnTriggerEnter(Collider collider);
        public void OnTriggerExit(Collider collider);
    }
}
