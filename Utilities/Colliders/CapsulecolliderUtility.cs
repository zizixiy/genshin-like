using System;
using UnityEngine;


namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class CapsuleColliderUtility
    {
        public CapsuleColliderData CapsuleColliderData{ get; private set ; }
        [field: SerializeField] public DefaultColliderData DefaultColliderData { get; private set ; }
        [field: SerializeField] public SlopeData SlopeData { get; private set ; }

        public void Initialize (GameObject gameObject)
        {
            if (CapsuleColliderData != null)//初始化后不再调用自己
            {
                return;
            }
            CapsuleColliderData=new CapsuleColliderData();

            CapsuleColliderData.Initialize (gameObject);

            OnInitialize();
        }

        protected virtual void OnInitialize()
        {

        }

        public void CalculateCapsuleColliderDimensions()//每当更新inspector的值，都会调用此方法
        {
            SetCapsuleColliderRadius(DefaultColliderData.Radius);

            SetCapsuleColliderHeight(DefaultColliderData.Height *(1f-SlopeData.StepHeightPercentage));

            RecalculateCapsuleColliderCenter();

            float halfColliderHeight = CapsuleColliderData.Collider.height / 2f;

            if (halfColliderHeight < CapsuleColliderData.Collider.radius)
            {
                SetCapsuleColliderRadius(halfColliderHeight);
            }

            CapsuleColliderData.UpdateColliderData();
        }

        public void RecalculateCapsuleColliderCenter()
        {
            float colliderHeightDifference = DefaultColliderData.Height - CapsuleColliderData.Collider.height;

            Vector3 newColliderCenter = new Vector3(0f, DefaultColliderData.CenterY + (colliderHeightDifference / 2f), 0f);
        
            CapsuleColliderData.Collider.center = newColliderCenter;
        }

        public void SetCapsuleColliderRadius(float radius)
        {
            CapsuleColliderData.Collider.radius = radius;
        }

        public void SetCapsuleColliderHeight(float height)
        {
            CapsuleColliderData.Collider.height = height;
        }
    }
}
