using UnityEngine;
using Common;

namespace Effect
{
    public class PooledEffect : MonoBehaviour
    {
        [SerializeField] private PoolObjectType effectType = PoolObjectType.SmallExplosion;
        [SerializeField] private float lifeTime = 1.5f;

        private float timer;

        // プールから取り出されてアクティブになった瞬間にタイマーをリセット
        private void OnEnable()
        {
            timer = 0f;
        }

        private void Update()
        {
            timer += Time.deltaTime;
            if (timer >= lifeTime)
            {
                ReturnToPool();
            }
        }

        private void ReturnToPool()
        {
            if (ObjectPool.Instance != null)
            {
                ObjectPool.Instance.ReturnToPool(effectType, gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}
