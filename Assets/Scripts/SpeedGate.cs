using UnityEngine;

/// <summary>
/// Turbo Boost Gate (+150 pts) that temporarily boosts SurfaceEffector2D speed by +35% for 2.0s.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class SpeedGate : MonoBehaviour
{
    [SerializeField] private int bonusPoints = 150;
    [SerializeField] private float speedMultiplier = 1.35f;
    [SerializeField] private float boostDuration = 2.0f;

    private static Sprite cachedGateSprite;
    private bool triggered;

    void Awake()
    {
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        if (sr.sprite == null) sr.sprite = GetOrCreateGateSprite();
        sr.color = new Color(0.18f, 0.92f, 1f, 0.85f);
        sr.sortingOrder = 12;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (triggered || !other.CompareTag("Player")) return;

        triggered = true;
        PlayerControlller player = other.GetComponent<PlayerControlller>();
        if (player == null) player = FindAnyObjectByType<PlayerControlller>();
        player?.ApplyTurboBoost(speedMultiplier, boostDuration);

        CompetitiveGameManager.Instance?.AddScore(bonusPoints);
        CompetitiveGameManager.Instance?.ShowBannerToast("TURBO BOOST +150!");

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null) sr.color = new Color(0.4f, 1f, 0.6f, 0.4f);
    }

    private static Sprite GetOrCreateGateSprite()
    {
        if (cachedGateSprite != null) return cachedGateSprite;

        const int w = 24;
        const int h = 64;
        Texture2D tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
        for (int y = 0; y < h; y++)
        {
            for (int x = 0; x < w; x++)
            {
                bool border = x < 4 || x >= w - 4 || y < 4 || y >= h - 4;
                tex.SetPixel(x, y, border ? Color.white : new Color(1f, 1f, 1f, 0.28f));
            }
        }
        tex.Apply();
        cachedGateSprite = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(0.5f, 0.5f), 24f);
        return cachedGateSprite;
    }
}
