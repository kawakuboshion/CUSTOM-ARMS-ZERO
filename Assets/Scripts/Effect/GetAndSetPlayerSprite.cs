using UnityEngine;
using UnityEngine.VFX;

public class GetAndSetPlayerSprite : MonoBehaviour
{
    [SerializeField] private VisualEffect visualEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(visualEffect != null)
        {
            Sprite playerSprite = FindObjectsByType<Player.SetPlayerSprite>(FindObjectsSortMode.None)[0].GetComponent<SpriteRenderer>().sprite;
            Texture playerTexture = playerSprite.texture;
            visualEffect.SetTexture("MainTexture", playerTexture);
        }
        else
        {
            Debug.LogWarning("VisualEffect is not assigned in GetAndSetPlayerSprite.");
        }
    }
}
