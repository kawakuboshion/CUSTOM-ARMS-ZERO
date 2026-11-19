using Bullet;
using Common;
using UnityEngine;

namespace Ability
{
    [CreateAssetMenu(fileName = "DroneSwarm", menuName = "ScriptableObject/Ability/Ultimate/DroneSwarm")]
    public class DroneSwarm : AbilityData
    {
        [Header("支援ドローン設定")]
        [Tooltip("SupportDroneをアタッチしたドローンプレハブ")]
        [SerializeField] private GameObject dronePrefab;
        [SerializeField] private BulletBase droneBulletPrefab;
        [SerializeField] private float duration = 8.0f;
        [SerializeField] private float fireInterval = 0.25f;

        // 自機の左右に配置するオフセット座標
        private readonly Vector3[] spawnOffsets = new Vector3[]
        {
            new Vector3(-1.5f, 0f, 0f),
            new Vector3(1.5f, 0f, 0f)
        };

        public override void Execute(GameObject user)
        {
            if (dronePrefab == null || droneBulletPrefab == null) return;

            SoundManager.Instance.PlaySE("DroneSwarm");

            foreach (var offset in spawnOffsets)
            {
                // プレイヤーのローカル座標の左右に追従する子オブジェクトとして生成
                Vector3 worldPos = user.transform.TransformPoint(offset);
                GameObject droneObj = Instantiate(dronePrefab, worldPos, user.transform.rotation, user.transform);

                if (droneObj.TryGetComponent<SupportDrone>(out var drone))
                {
                    drone.Initialize(user.GetComponent<IStatus>(), droneBulletPrefab, fireInterval, duration);
                }
            }
        }
    }
}
