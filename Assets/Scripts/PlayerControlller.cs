using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerControlller : MonoBehaviour
{
    [SerializeField] float torqueAmount = 10f;
    [SerializeField] float boostSpeed = 30f;
    [SerializeField] float baseSpeed = 20f;

    Rigidbody2D rb2d;
    SurfaceEffector2D surfaceEffector2D;
    bool canMove = true;
    float turboMultiplier = 1f;
    float spinInput;
    float defaultAngularDamping;
    Coroutine turboCoroutine;

    void Start()
    {
        rb2d = GetComponent<Rigidbody2D>();
        defaultAngularDamping = rb2d != null ? rb2d.angularDamping : 15f;
        surfaceEffector2D = FindAnyObjectByType<SurfaceEffector2D>();

        if (GetComponent<TrickTracker>() == null)
        {
            gameObject.AddComponent<TrickTracker>();
        }

        CompetitiveGameManager.EnsureExists();
    }

    void Update()
    {
        if (!canMove)
        {
            spinInput = 0f;
            return;
        }

        ReadSpinInput();
        RespondToBoost();
    }

    void FixedUpdate()
    {
        if (!canMove || rb2d == null) return;

        if (Mathf.Abs(spinInput) > 0.01f)
        {
            rb2d.angularDamping = 2f;
            rb2d.AddTorque(spinInput * torqueAmount * 3f);
        }
        else
        {
            rb2d.angularDamping = defaultAngularDamping;
        }
    }

    public void DisableControls()
    {
        canMove = false;
        spinInput = 0f;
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

    private void ReadSpinInput()
    {
        bool left = Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A);
        bool right = Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D);

        if (left && !right) spinInput = 1f;
        else if (right && !left) spinInput = -1f;
        else spinInput = 0f;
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
