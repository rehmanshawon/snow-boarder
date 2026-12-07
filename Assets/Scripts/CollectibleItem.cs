using UnityEngine;

/// <summary>
/// Gold Snowflake / Coin collectible placed along jump arcs (+100 pts).
/// Generates a procedural star/diamond sprite if none is assigned.
/// </summary>
[RequireComponent(typeof(Collider2D))]
public class CollectibleItem : MonoBehaviour
{
    [SerializeField] private int points = 100;

    private static Sprite cachedDiamondSprite;
    private Vector3 startPos;
    private bool collected;

    void Awake()
    {
        startPos = transform.position;

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) sr = gameObject.AddComponent<SpriteRenderer>();
        if (sr.sprite == null) sr.sprite = GetOrCreateDiamondSprite();
        sr.color = new Color(1f, 0.84f, 0.18f, 1f);
        sr.sortingOrder = 15;
    }

    void Update()
    {
        if (collected) return;
        float bob = Mathf.Sin(Time.time * 4f + startPos.x) * 0.18f;
        transform.position = startPos + new Vector3(0f, bob, 0f);
        transform.Rotate(0f, 0f, 90f * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (collected || !other.CompareTag("Player")) return;

        collected = true;
        CompetitiveGameManager.Instance?.AddScore(points);
        Destroy(gameObject);
    }

    private static Sprite GetOrCreateDiamondSprite()
    {
        if (cachedDiamondSprite != null) return cachedDiamondSprite;

        const int size = 32;
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Bilinear;
        float half = (size - 1) * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = Mathf.Abs(x - half) / half;
                float dy = Mathf.Abs(y - half) / half;
                float dist = dx + dy;
                Color c = dist <= 0.92f ? Color.white : Color.clear;
                tex.SetPixel(x, y, c);
            }
        }

        tex.Apply();
        cachedDiamondSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
        return cachedDiamondSprite;
    }
}
