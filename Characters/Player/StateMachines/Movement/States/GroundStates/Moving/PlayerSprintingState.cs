using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GenshinlmpactMovementSystem
{
    public class PlayerSprintingState : PlayerMovingState//疾跑
    {
        private PlayerSprintData sprintData;

        private float startTime;

        private bool keepSprinting;//判断是否保持疾跑
        private bool shouldResetSprintstate;

        public PlayerSprintingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            sprintData = movementData.SprintData;
        }

        #region IState Methods
        public override void Enter()
        {
            stateMachine.ReusableData.MovementSpeedModifier=sprintData.SpeedModifier;

            base.Enter();

            StartAnimation(stateMachine.Player.AnimationData.SprintParameterHash);

            stateMachine.ReusableData.CurrentJumpForce = airborneData.JumpData.StrongForce;

            shouldResetSprintstate = true;

            startTime = Time.time;       
        
        }

        public override void Exit()
        {
            base.Exit();

            StopAnimation(stateMachine.Player.AnimationData.SprintParameterHash);

            if (shouldResetSprintstate)
            {                
                keepSprinting = false;

                stateMachine.ReusableData.ShouldSprint = false;//重置疾跑状态
            }

        }

        public override void Update()
        {
            base.Update();

            if(keepSprinting )
            {
                return;//真，不想转换另一个状态
            }

            if ( Time.time < startTime+sprintData.SprintToRunTime ) 
            {
                return; //没有足够长的时间过渡到跑步状态
            }

            StopSprinting();
        }


        #endregion

        #region Main Methods
        private void StopSprinting()
        {
            if (stateMachine.ReusableData.MovementInput == Vector2.zero)
            {
                stateMachine.ChangeState(stateMachine.IdlingState);//无输入进入‘待机状态
                return;
            }

            stateMachine.ChangeState(stateMachine.RunningState);//否则进跑步入状态
        }
        #endregion

        #region Reusable Method
        protected override void AddInputActionsCallbacks()
        {
            base.AddInputActionsCallbacks();

            stateMachine.Player.Input.PlayerActions.Sprint.performed += OnsprintPerformed;
        }

        protected override void RemoveInputActionsCallbacks()
        {
            base.RemoveInputActionsCallbacks();

            stateMachine.Player.Input.PlayerActions.Sprint.performed -= OnsprintPerformed;
        }

        protected override void OnFall()
        {
            shouldResetSprintstate = false;//在下落状态下不重置疾跑状态

            base.OnFall();
        }
        #endregion

        #region Input Method
        protected override void OnMovementCanceled(InputAction.CallbackContext context)
        {
            stateMachine.ChangeState(stateMachine.HardStoppingState);

            base.OnMovementCanceled(context);
        }
        protected override void OnJumpStarted(InputAction.CallbackContext context)
        {
            shouldResetSprintstate = false;//跳跃时不重置疾跑状态

            base.OnJumpStarted(context);
          
        }
        private void OnsprintPerformed(InputAction.CallbackContext context)
        {
            keepSprinting=true;//baochi 

            stateMachine.ReusableData.ShouldSprint = true;
        }
        #endregion


    }

}
