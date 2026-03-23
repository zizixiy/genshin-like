using System;
using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    [Serializable]
    public class DefaultColliderData //需要高度中心半径
    {
        [field:SerializeField]public float Height { get; private set; } = 1.8f;//高度由网格渲染器bound.size获知
        [field:SerializeField]public float CenterY { get; private set; } = 0.9f;//高度的一半
        [field:SerializeField]public float Radius { get; private set; } = 0.2f;//之前定义的半径
    }
}
