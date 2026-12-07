using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] float loadDelay = 0.5f;
    [SerializeField] ParticleSystem crashEffect;
    [SerializeField] AudioClip crashSFX;

    bool hasCrashed = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground") && !hasCrashed)
        {
            hasCrashed = true;
            FindAnyObjectByType<PlayerControlller>()?.DisableControls();
            GetComponent<TrickTracker>()?.ResetAirRotation();
            CompetitiveGameManager.Instance?.NotifyCrash();

            if (crashEffect != null) crashEffect.Play();
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null && crashSFX != null) audio.PlayOneShot(crashSFX);

            Invoke(nameof(ReloadScene), loadDelay);
        }
    }

    void ReloadScene()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
