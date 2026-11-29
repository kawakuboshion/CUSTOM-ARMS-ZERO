using UnityEngine;

public class CircleBoundary : MonoBehaviour
{

    [Header("円形マップ制限の設定")]
    [SerializeField] private float mapRadius = 40f; // 中心(0,0)からの飛行限界半径

    private void FixedUpdate()
    {
        ApplyCircleBoundary();
    }

    private void ApplyCircleBoundary()
    {
        Vector2 centerToPlayer = transform.position;
        float currentDistance = centerToPlayer.magnitude;

        // 限界半径を超えていたら強制クランプ
        if (currentDistance > mapRadius)
        {
            Vector2 clampedPosition = centerToPlayer.normalized * mapRadius;
            transform.position = new Vector3(clampedPosition.x, clampedPosition.y, transform.position.z);
        }
    }
}
