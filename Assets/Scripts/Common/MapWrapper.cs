using Camera;
using UnityEngine;
using UnityEngine.Rendering;

namespace Common
{
    public class MapWrapper : MonoBehaviour
    {
        [SerializeField] private Vector2 max;
        [SerializeField] private Vector2 min;
        private CameraFollow cameraFollow;

        private void Start()
        {
            cameraFollow = UnityEngine.Camera.main.GetComponent<CameraFollow>();
        }

        void Update()
        {
            Vector3 pos = transform.position;
            if (pos.x >= max.x)
            {
                pos.x = min.x;
            }
            else if (pos.x <= min.x)
            {
                pos.x = max.x;
            }

            if (pos.y >= max.y)
            {
                pos.y = min.y;
            }
            else if (pos.y <= min.y)
            {
                pos.y = max.y;
            }

            transform.position = pos;
            cameraFollow.SetPosition(pos);
        }
    }

}
