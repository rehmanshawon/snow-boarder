using UnityEngine;
using UnityEngine.SceneManagement;

public class FinishLine : MonoBehaviour
{
    [SerializeField] float loadDelay = 0.9f;
    [SerializeField] ParticleSystem finishEffect;

    bool hasFinished = false;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player") && !hasFinished)
        {
            hasFinished = true;
            FindAnyObjectByType<PlayerControlller>()?.DisableControls();
            if (finishEffect != null) finishEffect.Play();
            AudioSource audio = GetComponent<AudioSource>();
            if (audio != null) audio.Play();

            if (CompetitiveGameManager.Instance != null)
            {
                CompetitiveGameManager.Instance.OnFinishLineCrossed(loadDelay);
            }
            else
            {
                Invoke(nameof(ReloadScene), loadDelay);
            }
        }
    }

    void ReloadScene()
    {
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0;
        SceneManager.LoadScene(next);
    }
}
