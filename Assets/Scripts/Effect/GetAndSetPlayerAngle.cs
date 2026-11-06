using UnityEngine;
using UnityEngine.VFX;

public class GetAndSetPlayerAngle : MonoBehaviour
{
    [SerializeField] private VisualEffect visualEffect;
    GameObject player;

    void Start()
    {
        if (visualEffect != null)
        {
            player = FindObjectsByType<Player.SetPlayerSprite>(FindObjectsSortMode.None)[0].gameObject;
        }
        else
        {
            Debug.LogWarning("VisualEffect is not assigned in GetAndSetPlayerSprite.");
        }
    }

    void Update()
    {
        if (player != null && visualEffect != null)
        {
            float playerAngle = player.transform.eulerAngles.z;
            visualEffect.SetFloat("Angle", playerAngle);
        }
    }
}
