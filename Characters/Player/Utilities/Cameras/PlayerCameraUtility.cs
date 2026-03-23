using Cinemachine;
using System;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class PlayerCameraUtility 
    {
        [field: SerializeField] public CinemachineVirtualCamera VirtualCamera { get; private set; }//获取对相机的引用
        [field: SerializeField] public float DefaultHorizontalWaitTime { get; private set; } = 0f;
        [field: SerializeField] public float DefaultHorizontalRecenterWaitTime { get; private set; } = 4f;

        private CinemachinePOV cinemachinePOV;

        public void Initialize()
        {
                cinemachinePOV = VirtualCamera.GetCinemachineComponent<CinemachinePOV>();//获取CinemachinePOV组件        
        }

        public void EnableRecentering(float waitTime = -1, float recenteringTime = -1f, float baseMovementSpeed = 1f, float movementSpeed = 1f )//启用(或禁用）重心调整
        {
            cinemachinePOV.m_HorizontalRecentering.m_enabled = true;

            cinemachinePOV.m_HorizontalRecentering.CancelRecentering();

            if(waitTime == -1f)
            {
                waitTime = DefaultHorizontalWaitTime;
            }

            if (recenteringTime == -1f)
            {
                recenteringTime = DefaultHorizontalRecenterWaitTime;
            }   

            recenteringTime *= baseMovementSpeed / movementSpeed;//移动速度越快，重新居中时间越短

            cinemachinePOV.m_HorizontalRecentering.m_WaitTime = waitTime;
            cinemachinePOV.m_HorizontalRecentering.m_RecenteringTime = recenteringTime;
        }

        public void DisableRecentering()
        {
            cinemachinePOV.m_HorizontalRecentering.m_enabled = false;
        }

    }
}
