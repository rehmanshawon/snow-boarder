using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControlller : MonoBehaviour
{
    [SerializeField] float torqueAmount = 1f;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] float baseSpeed = 20f;

    Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector2D;
    bool canMove = true;
    float turboMultiplier = 1f;
    Coroutine turboCoroutine;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();

        if (GetComponent<TrickTracker>() == null)
        {
            gameObject.AddComponent<TrickTracker>();
        }

        CompetitiveGameManager.EnsureExists();
    }

    void Update()
    {
        if (canMove)
        {
            RotatePlayer();
            RespondToBoost();
        }
    }

    public void DisableControls()
    {
        canMove = false;
    }

    public void ApplyTurboBoost(float multiplier, float duration)
    {
        if (turboCoroutine != null)
        {
            StopCoroutine(turboCoroutine);
        }
        turboCoroutine = StartCoroutine(TurboBoostRoutine(multiplier, duration));
    }

    private IEnumerator TurboBoostRoutine(float multiplier, float duration)
    {
        turboMultiplier = Mathf.Max(1f, multiplier);
        yield return new WaitForSeconds(duration);
        turboMultiplier = 1f;
        turboCoroutine = null;
    }

    private void RotatePlayer()
    {
        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            rb2d.AddTorque(torqueAmount);
        }
        else if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            rb2d.AddTorque(-torqueAmount);
        }
    }

    void RespondToBoost()
    {
        if (surfaceEffector2D == null) return;

        bool boosting = Input.GetKey(KeyCode.UpArrow) ||
                        Input.GetKey(KeyCode.W) ||
                        Input.GetKey(KeyCode.Space);

        float targetSpeed = boosting ? boostSpeed : baseSpeed;
        surfaceEffector2D.speed = targetSpeed * turboMultiplier;
    }
}
