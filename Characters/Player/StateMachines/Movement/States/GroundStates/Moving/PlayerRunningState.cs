using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GenshinlmpactMovementSystem
{
    public class PlayerRunningState : PlayerMovingState
    {
        private float startTime;

        private PlayerSprintData sprintData;
        public PlayerRunningState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            sprintData = movementData.SprintData;
        }

        #region IState Methods
        public override void Enter()
        {
            stateMachine .ReusableData.MovementSpeedModifier = movementData.RunData.SpeedModifier;

            base.Enter();

            StartAnimation(stateMachine.Player.AnimationData.RunParameterHash);

            stateMachine.ReusableData.CurrentJumpForce = airborneData.JumpData.MediumForce;

            startTime = Time.time;
        }

        public override void Exit()
        {
            base.Exit();

            StopAnimation(stateMachine.Player.AnimationData.RunParameterHash);
        }

        public override void Update()
        {
            base.Update();

            if(!stateMachine.ReusableData.ShouldWalk)
            {
                return;//shouldwalk为false，应该跑步
            }

            if (Time.time < startTime + sprintData.RunToWalkTime)
            {
                return; //没有足够长的时间过渡到跑步状态
            }

            StopRunning();
        }

        #endregion

        #region Main Methods
        private void StopRunning()
        {
            if (stateMachine.ReusableData.MovementInput == Vector2.zero)
            {
                stateMachine.ChangeState(stateMachine.IdlingState);//无输入进入‘待机状态
                return;
            }

            stateMachine.ChangeState(stateMachine.WalkingState);//否则步行状态
        }
        #endregion

        #region Input Methods
        protected override void OnMovementCanceled(InputAction.CallbackContext context)
        {
            stateMachine.ChangeState(stateMachine.MediumStoppingState);

            base.OnMovementCanceled(context);
        }
        protected override void OnWalkToggleStarted(InputAction.CallbackContext context)
        {
            base.OnWalkToggleStarted(context);

            stateMachine.ChangeState(stateMachine.WalkingState);
        }

        #endregion
    }
}
