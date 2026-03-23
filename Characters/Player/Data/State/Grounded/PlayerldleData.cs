using System;
using System.Collections.Generic;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class PlayerIdleData
    {
        [field: SerializeField] public List<PlayerCameraRecenteringData> BackwaysCameraRecenteringData { get; private set; }
    }
}
