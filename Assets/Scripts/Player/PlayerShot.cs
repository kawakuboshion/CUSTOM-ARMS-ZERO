using UnityEngine;
using Common;

namespace Player
{
    public class PlayerShot : MonoBehaviour
    {
        [SerializeField] private PlayerStatus playerStatus;

        public void Fire()
        {
            if (playerStatus == null) return;

            if (playerStatus.CanFire)
            {
                var fireData = playerStatus.GetCurrentBulletAndPattern();

                fireData.Item2?.Fire(fireData.Item1, HitTarget.Enemy, transform.position, transform.rotation);

                playerStatus.StartCoolTime();
            }
        }
    }
}