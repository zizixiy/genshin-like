using UnityEngine;

namespace GenshinlmpactMovementSystem
{
    public class CapsuleColliderData 
    {
        public CapsuleCollider Collider { get; private set; }
        public Vector3 ColliderCenterlnLocalSpace { get; private set; }
        public Vector3 ColliderVerticalExtents { get;private set; }

        public void Initialize(GameObject gameObject)
        {
            if (Collider != null)
            {
                return;
            }
            
            Collider = gameObject.GetComponent<CapsuleCollider>();

            UpdateColliderData();

        }

        public void UpdateColliderData()
        {
            ColliderCenterlnLocalSpace = Collider.center;

            ColliderVerticalExtents = new Vector3(0f, Collider.bounds.extents.y, 0f);//bounds.extent返回碰撞体大小的一半
        }
    }
}
