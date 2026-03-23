using UnityEngine;
using UnityEngine.InputSystem;

namespace GenshinlmpactMovementSystem
{
    public class PlayerJumpingState : PlayerAirborneState
    {
        private PlayerJumpData jumpData;
        private bool shouldKeepRotating;
        private bool canStartFalling;

        public PlayerJumpingState(PlayerMovementStateMachine playerMovementStateMachine) : base(playerMovementStateMachine)
        {
            jumpData = airborneData.JumpData;

        }

        #region Istate Methods
        public override void Enter()
        {
            base.Enter();

            stateMachine.ReusableData.RotationData = jumpData.RotationData;//设置跳跃状态下的旋转数据

            stateMachine.ReusableData.MovementSpeedModifier = 0;//设置速度调节器为0，跳跃状态下不允许移动

            stateMachine.ReusableData.MovementDecelerationForce = jumpData.DecelerationForce;//跳跃状态下的减速力

            shouldKeepRotating = stateMachine.ReusableData.MovementInput != Vector2.zero;//如果有输入，则允许跳跃时旋转


            Jump();
        }

        public override void Exit()
        {
            base.Exit();

            SetBaseRotationData();

            canStartFalling = false;
        }

        public override void Update()
        {
            base.Update();

            if (!canStartFalling && IsMovingUp(0f))
            {
                canStartFalling = true; //如果在跳跃状态下开始向上移动，则允许开始下落
            }

            if(!canStartFalling || GetPlayerVerticalVelocity().y > 0f) //依据垂直速度实现跳跃到下落状态
            {
                return;
            }

            stateMachine.ChangeState(stateMachine.FallingState);//切换到下落状态
        }

        public override void PhysicsUpdate()
        {
            base.PhysicsUpdate();

            if (shouldKeepRotating) 
            {
                RotateTowardsTargetRotation();//在跳跃状态下旋转角色
            }

            if(IsMovingUp())
            {
                DecelerateVertically();//在跳跃状态下垂直减速
            }
        }

        #endregion

        #region Reusable Methods

        protected override void ResetSprintState()
        {
            
        }

        #endregion

        #region Main Methods
        private void Jump()
        {
            Vector3 jumpForce = stateMachine.ReusableData.CurrentJumpForce;//添加临时变量，跳跃力需要根据倾斜角度和跳跃方向进行修改

            Vector3 jumpDirection= stateMachine.Player.transform.forward;//似乎是获取角色面朝方向向量

            if(shouldKeepRotating)
            {
                UpdateTargetRotation(GetMovementInputDirection());

                jumpDirection = GetTargetRotationDirection(stateMachine.ReusableData.CurrentTargetRotation.y);
                //这是将一定角度的四元数转换成向量方向的方法
            }

            jumpForce.x *= jumpDirection.x;
            jumpForce.z *= jumpDirection.z;

            Vector3 capsuleColliderCenterInWorldSpace = stateMachine.Player.ColliderUtility.CapsuleColliderData.Collider.bounds.center;//获取胶囊碰撞器中心在世界空间中的位置

            Ray downwardsRayFromCapsuleCenter = new Ray(capsuleColliderCenterInWorldSpace, Vector3.down);//创建射线

            if (Physics.Raycast(downwardsRayFromCapsuleCenter, out RaycastHit hit, jumpData.JumpToGroundRayDistance,stateMachine.Player.LayerData.GroundLayer,QueryTriggerInteraction.Ignore)) //投射射线
            {
                float groundAngle = Vector3.Angle(hit.normal,-downwardsRayFromCapsuleCenter.direction);//用动画曲线检查角度并设置对应的力

                if (IsMovingUp())
                {
                    float forceModifier = jumpData.JumpForceModifierOnSlopeUpwards.Evaluate(groundAngle);

                    jumpForce.x *= forceModifier;
                    jumpForce.z *= forceModifier;   
                }

                if (IsMovingDown())
                {
                    float forceModifier = jumpData.JumpForceModifierOnSlopeDownwards.Evaluate(groundAngle);

                    jumpForce.y *= forceModifier;//仅需要垂直轴的力
                }


            }

            ResetVelocity();//重置速度

            stateMachine.Player.Rigidbody.AddForce(jumpForce,ForceMode.VelocityChange);
        }

        #endregion

        #region Input Methods
        protected override void OnMovementCanceled(InputAction.CallbackContext context)
        {           
        }

        #endregion
    }
}
