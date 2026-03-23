using System;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class PlayerGroundedData
    {
        [field: SerializeField][field: Range(0f, 25f)] public float BaseSpeed { get; private set; } = 5f;
        [field: SerializeField][field: Range(0f, 5f)] public float GroundToFallRayDistance { get; private set; } = 1f;

        [field: SerializeField] public List<PlayerCameraRecenteringData> SidewaysCameraRecenteringData { get; private set; }//侧向相机重心数据
        [field: SerializeField] public List<PlayerCameraRecenteringData> BackwaysCameraRecenteringData { get; private set; }//后向相机重心数据

        [field: SerializeField] public AnimationCurve SlopeSpeedAngles { get; private set; }//利用动画曲线通过检查器为不同的角度范围添加不同的速度,即上坡减速
        [field: SerializeField] public PlayerRotationData BaseRotationData { get; private set; }
        [field: SerializeField] public PlayerWalkData WalkData { get; private set; }
        [field: SerializeField] public PlayerIdleData IdleData { get; private set; }
        [field: SerializeField] public PlayerRunData RunData { get; private set; }
        [field: SerializeField] public PlayerSprintData SprintData { get; private set; }
        [field: SerializeField] public PlayerDashData DashData { get; private set; }
        [field: SerializeField] public PlayerStopData StopData { get; private set; }
        [field: SerializeField] public PlayerRollData RollData { get; private set; }
    }
}
