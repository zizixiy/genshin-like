using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GenshinlmpactMovementSystem
{
    public class PlayerGroundedState : PlayerMovementState
    {
        private SlopeData slopeData;

        public PlayerGroundedState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            slopeData = stateMachine.Player.ColliderUtility.SlopeData;
        }

        #region IState Methods
        public override void Enter()
        {
            base.Enter();

            StartAnimation(stateMachine.Player.AnimationData.GroundedParameterHash);

            UpdateShouldSprintState();

            UpdataCameraRecenteringState(stateMachine.ReusableData.MovementInput);
        }

        public override void Exit()
        {
            base.Exit();

            StopAnimation(stateMachine.Player.AnimationData.GroundedParameterHash);
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            Float();
        }
        #endregion

        #region Main Methods
        private void UpdateShouldSprintState()
        {
            if (!stateMachine.ReusableData.ShouldSprint)
            {
                return;
            }

            if (stateMachine.ReusableData.MovementInput != Vector2.zero)
            {
                return;//如果有输入，则保持疾跑状态
            }
            stateMachine.ReusableData.ShouldSprint = false;//没有输入则重置疾跑状态
        }

        private void Float()
        {
            Vector3 capsuleColliderCenterInWorldSpace= stateMachine.Player.ColliderUtility.CapsuleColliderData.Collider.bounds.center;

            Ray downwardsRayFromCapsuleCenter = new Ray(capsuleColliderCenterInWorldSpace, Vector3.down);

            if (Physics.Raycast(downwardsRayFromCapsuleCenter,out RaycastHit hit,slopeData.FloatRayDistance,stateMachine.Player.LayerData.GroundLayer,QueryTriggerInteraction.Ignore))
            {
                float groundAngle = Vector3.Angle(hit.normal,-downwardsRayFromCapsuleCenter.direction);

                float slopeSpeedModifier = SetSlopeSpeedModifierOnAngle(groundAngle);

                if(slopeSpeedModifier == 0)//确保角色不会漂浮在角度太高的地面上
                {
                    return;
                }

                float distanceToFloatingPoint = stateMachine.Player.ColliderUtility.CapsuleColliderData.ColliderCenterlnLocalSpace.y * stateMachine.Player.transform.localScale.y-hit.distance;
                
                if (distanceToFloatingPoint == 0)//如果相减数值不等于零，则开始胶囊浮动
                {
                    return;
                }
                float amountToLift = distanceToFloatingPoint*slopeData.StepReachForce-GetPlayerVerticalVelocity().y;

                Vector3 liftForce= new Vector3(0f,amountToLift,0f);

                stateMachine.Player.Rigidbody.AddForce(liftForce,ForceMode.VelocityChange);//添加垂直力

            }
        }

        private float SetSlopeSpeedModifierOnAngle(float angle)
        {//检测是否处在某个角度，正确时更新我们的坡度速度修改器
         //利用动画曲线的评估方法   
            float slopeSpeedModifier = movementData.SlopeSpeedAngles.Evaluate(angle);

            if(stateMachine.ReusableData.MovementOnSlopesSpeedModifier != slopeSpeedModifier)
            {
                stateMachine.ReusableData.MovementOnSlopesSpeedModifier = slopeSpeedModifier;//如果坡度速度修改器不等于当前坡度速度修改器，则更新

                UpdataCameraRecenteringState(stateMachine.ReusableData.MovementInput);
            }         

            return slopeSpeedModifier;
        }

        private bool IsThereGroundUnderneath()//检测方形区域内是否有地面
        {
            BoxCollider groundCheckCollider = stateMachine.Player.ColliderUtility.TriggerColliderData.GroundCheckCollider;

            Vector3 groundColliderCenterInWorldSpace =groundCheckCollider.bounds.center;

            Collider[] overlappedGroundColliders = Physics.OverlapBox(groundColliderCenterInWorldSpace, stateMachine.Player.ColliderUtility.TriggerColliderData.GroundCheckColliderExtents, groundCheckCollider.transform.rotation, stateMachine.Player.LayerData.GroundLayer, QueryTriggerInteraction.Ignore);
            
            return overlappedGroundColliders.Length > 0;
        }

        #endregion

        #region Reusable Methods

        protected override void AddInputActionsCallbacks()
        {
            base.AddInputActionsCallbacks();

            stateMachine.Player.Input.PlayerActions.Dash.started += OnDashStarted;

            stateMachine.Player.Input.PlayerActions.Jump.started += OnJumpStarted;
        }

        protected override void RemoveInputActionsCallbacks()
        {
            base.RemoveInputActionsCallbacks();

            stateMachine.Player.Input.PlayerActions.Dash.started -= OnDashStarted;

            stateMachine.Player.Input.PlayerActions.Jump.started -= OnJumpStarted;
        }

        protected virtual void OnMove()
        {
            if (stateMachine.ReusableData.ShouldSprint)
            {
                stateMachine.ChangeState(stateMachine.SprintingState);//进入步行

                return;
            }

            if (stateMachine .ReusableData.ShouldWalk)
            {
                stateMachine.ChangeState(stateMachine.WalkingState);//进入步行

                return;
            }

            stateMachine.ChangeState(stateMachine.RunningState);//！shouldWalk 跑
        }

        protected override void OnContactWithGroundExited(Collider collider)
        {
            base.OnContactWithGroundExited(collider);

            if(IsThereGroundUnderneath())
            {
                return;//如果近距离前方有地面则不执行下落逻辑
            }

            Vector3 capsuleColliderCenterInWorldSpace = stateMachine.Player.ColliderUtility.CapsuleColliderData.Collider.bounds.center;//胶囊，垂直距离较小的直接掉落即可

            Ray downwardsRayFromCapsuleBottom = new Ray(capsuleColliderCenterInWorldSpace - stateMachine.Player.ColliderUtility.CapsuleColliderData.ColliderVerticalExtents , Vector3.down);//从胶囊底部向下发射射线

            if (!Physics.Raycast(downwardsRayFromCapsuleBottom, out _,movementData.GroundToFallRayDistance,stateMachine.Player.LayerData.GroundLayer,QueryTriggerInteraction.Ignore)) //(out _)为空占位符号
            {
                OnFall();//离开地面则进入下落状态
            }

        }        

        protected virtual void OnFall()
        {
            stateMachine.ChangeState(stateMachine.FallingState);
        }

        #endregion

        #region Input Methods



        protected virtual void OnDashStarted(InputAction.CallbackContext context)
        {
            stateMachine.ChangeState(stateMachine.DashingState);
        }

        protected virtual void OnJumpStarted(InputAction.CallbackContext context)
        {
            stateMachine.ChangeState(stateMachine.JumpingState);
        }
        #endregion

    }
}
