using System;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class PlayerRotationData
    {
        [field:SerializeField] public Vector3 TargetRotationReachTime { get; private set; }
    }
}
