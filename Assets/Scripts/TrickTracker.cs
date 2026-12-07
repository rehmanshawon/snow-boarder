using System.Collections;
using TMPro;
using UnityEngine;

/// <summary>
/// Tracks cumulative airborne Z-rotation and awards +250 pts per full 360-degree flip
/// with a floating world-space TextMeshPro popup.
/// </summary>
public class TrickTracker : MonoBehaviour
{
    private const int PointsPerFlip = 250;

    private bool isGrounded = true;
    private float accumulatedAngle;
    private float lastAngleZ;
    private int groundContactCount;

    void Start()
    {
        lastAngleZ = transform.eulerAngles.z;
    }

    void Update()
    {
        float currentZ = transform.eulerAngles.z;

        if (!isGrounded)
        {
            float delta = Mathf.DeltaAngle(lastAngleZ, currentZ);
            accumulatedAngle += delta;

            while (Mathf.Abs(accumulatedAngle) >= 360f)
            {
                bool isBackflip = accumulatedAngle > 0f;
                accumulatedAngle -= Mathf.Sign(accumulatedAngle) * 360f;
                AwardFlip(isBackflip ? "360° BACKFLIP +250!" : "360° FRONTFLIP +250!");
            }
        }

        lastAngleZ = currentZ;
    }

    public void ResetAirRotation()
    {
        accumulatedAngle = 0f;
        lastAngleZ = transform.eulerAngles.z;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            groundContactCount++;
            isGrounded = true;
            accumulatedAngle = 0f;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            groundContactCount = Mathf.Max(0, groundContactCount - 1);
            if (groundContactCount == 0)
            {
                isGrounded = false;
                lastAngleZ = transform.eulerAngles.z;
                accumulatedAngle = 0f;
            }
        }
    }

    private void AwardFlip(string label)
    {
        CompetitiveGameManager.Instance?.AddFlipBonus(PointsPerFlip);
        SpawnFloatingPopup(label);
    }

    private void SpawnFloatingPopup(string text)
    {
        GameObject popupObj = new GameObject("TrickPopup");
        popupObj.transform.position = transform.position + new Vector3(0f, 1.6f, 0f);

        TextMeshPro tmp = popupObj.AddComponent<TextMeshPro>();
        tmp.text = text;
        tmp.fontSize = 6.5f;
        tmp.fontStyle = FontStyles.Bold;
        tmp.color = new Color(1f, 0.88f, 0.25f, 1f);
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.sortingOrder = 50;

        RectTransform rt = popupObj.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(8f, 2f);

        StartCoroutine(AnimatePopupRoutine(popupObj, tmp));
    }

    private static IEnumerator AnimatePopupRoutine(GameObject popupObj, TextMeshPro tmp)
    {
        const float duration = 0.9f;
        float elapsed = 0f;
        Vector3 startPos = popupObj.transform.position;
        Color baseColor = tmp.color;

        while (elapsed < duration && popupObj != null)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            popupObj.transform.position = startPos + new Vector3(0f, t * 2.2f, 0f);
            tmp.color = new Color(baseColor.r, baseColor.g, baseColor.b, 1f - t);
            yield return null;
        }

        if (popupObj != null)
        {
            Destroy(popupObj);
        }
    }
}
