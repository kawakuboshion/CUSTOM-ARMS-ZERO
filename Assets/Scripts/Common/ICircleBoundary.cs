using Systems;
using UnityEngine;

namespace Common
{
    // 円形マップ制限のための共通インターフェース
    public interface ICircleBoundary
    {
        public void ApplyCircleBoundary()
        {
            Transform transform = (this as MonoBehaviour).transform;
            Vector2 centerToObject = transform.position;
            float currentDistance = centerToObject.magnitude;
            // 限界半径を超えていたら、円のフチに強制固定する
            if (currentDistance > GameManager.MapRadius)
            {
                Vector2 clampedPosition = centerToObject.normalized * GameManager.MapRadius;
                transform.position = new Vector3(clampedPosition.x, clampedPosition.y, transform.position.z);
            }
        }
    }
}
