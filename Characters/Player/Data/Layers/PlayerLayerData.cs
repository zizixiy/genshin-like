using System;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class PlayerLayerData 
    {
        [field: SerializeField] public LayerMask GroundLayer { get; private set; }

        public bool ContainsLayer(LayerMask layerMask,int layer)//layer用十进制，layer mask用计算机数字，15跳跃状态2讲解
        {
            return (1 << layer & layerMask) != 0;
        }

        public bool IsGroundLayer(int layer)//是否是地面层
        {
            return ContainsLayer(GroundLayer,layer);
        }
    }
}
