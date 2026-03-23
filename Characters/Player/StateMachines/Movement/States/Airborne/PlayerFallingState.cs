using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    public class PlayerFallingState : PlayerAirborneState
    {
        private PlayerFallData fallData;

        private Vector3 playerPositionOnEnter;

        public PlayerFallingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            fallData = airborneData.FallData;
        }

        #region IState Methods
        public override void Enter()
        {
            base.Enter();

            StartAnimation(stateMachine.Player.AnimationData.FallParameterHash);

            playerPositionOnEnter = stateMachine.Player.transform.position;//记录进入下落状态时的玩家位置

            stateMachine.ReusableData.MovementSpeedModifier = 0f;//将速度修改器设置为0，实现下落时不允许移动

            ResetVerticalVelocity();//重置垂直速度，确保下落状态下的速度是从0开始的
        }

        public override void Exit()
        {
            base.Exit();

            StopAnimation(stateMachine.Player.AnimationData.FallParameterHash);
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            LimitVerticalVelocity();
        }

        #endregion

        #region Reusable Methods
        protected override void ResetSprintState()
        {         
        }

        protected override void OnContactWithGround(Collider collider)//还可以向其中添加坠落伤害逻辑
        {
            float fallDistance = playerPositionOnEnter.y - stateMachine.Player.transform.position.y ;//计算下落距离
            
            if(fallDistance < fallData.MinimumDistanceToBeConsideredHardFall)//如果下落距离大于等于硬着陆距离
            {
                stateMachine.ChangeState(stateMachine.LightLandingState);

                return;
            }

            if(stateMachine.ReusableData.ShouldWalk && !stateMachine.ReusableData.ShouldSprint||stateMachine.ReusableData.MovementInput == Vector2.zero)//如果按了走路键或没有输入
            {
                stateMachine.ChangeState(stateMachine.HardLandingState);

                return;
            }

            stateMachine.ChangeState(stateMachine.RollingState);           

        }
        #endregion

        #region Main Methods
        private void LimitVerticalVelocity()
        {
            Vector3 playerVerticalVelocity = GetPlayerVerticalVelocity();

            if (playerVerticalVelocity.y >= -fallData.FallSpeedLimit)//负数比较-16快于-15
            {
                return;
            }

            Vector3 limitedVelocity = new Vector3(0f, -fallData.FallSpeedLimit - playerVerticalVelocity.y, 0f);

            stateMachine.Player.Rigidbody.AddForce(limitedVelocity, ForceMode.VelocityChange);
        }

        #endregion
    }
}
