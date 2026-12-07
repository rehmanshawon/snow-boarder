using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Manages per-stage competitive HUD (Stage name, Live Timer vs Par Time, Score, Flips, Controls hint),
/// R quick-restart, and the 3-Star Stage Complete modal across all 3 levels.
/// </summary>
public class CompetitiveGameManager : MonoBehaviour
{
    public static CompetitiveGameManager Instance { get; private set; }

    private static readonly string[] StageNames =
    {
        "Stage 1/3: Alpine Warmup",
        "Stage 2/3: Glacier Ridge",
        "Stage 3/3: Avalanche Summit"
    };

    private static readonly float[] StageParTimes = { 26f, 34f, 42f };

    private TextMeshProUGUI stageText;
    private TextMeshProUGUI timerText;
    private TextMeshProUGUI scoreText;
    private TextMeshProUGUI flipsText;
    private TextMeshProUGUI toastText;

    private GameObject resultModal;
    private TextMeshProUGUI resultTitleText;
    private TextMeshProUGUI starsText;
    private TextMeshProUGUI resultStatsText;
    private Button nextStageButton;

    private int score;
    private int flips;
    private float elapsedSeconds;
    private bool isRunning = true;
    private bool isFinished;
    private Coroutine toastCoroutine;

    public static void EnsureExists()
    {
        if (Instance == null)
        {
            CompetitiveGameManager existing = FindAnyObjectByType<CompetitiveGameManager>();
            if (existing != null)
            {
                Instance = existing;
                return;
            }

            GameObject obj = new GameObject("CompetitiveGameManager");
            obj.AddComponent<CompetitiveGameManager>();
        }
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        Time.timeScale = 1f;
        EnsureEventSystem();
        BuildHUD();
        RefreshHUD();
    }

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Update()
    {
        if (!isFinished && Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            return;
        }

        if (isRunning && !isFinished)
        {
            elapsedSeconds += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    public void AddScore(int points)
    {
        score += points;
        RefreshHUD();
    }

    public void AddFlipBonus(int points)
    {
        flips++;
        score += points;
        RefreshHUD();
    }

    public void NotifyCrash()
    {
        isRunning = false;
    }

    public void ShowBannerToast(string message)
    {
        if (toastText == null) return;
        if (toastCoroutine != null) StopCoroutine(toastCoroutine);
        toastCoroutine = StartCoroutine(ToastRoutine(message));
    }

    private IEnumerator ToastRoutine(string message)
    {
        toastText.text = message;
        toastText.gameObject.SetActive(true);
        yield return new WaitForSeconds(1.4f);
        if (toastText != null) toastText.gameObject.SetActive(false);
        toastCoroutine = null;
    }

    public void OnFinishLineCrossed(float delay)
    {
        if (isFinished) return;
        isFinished = true;
        isRunning = false;
        StartCoroutine(ShowFinishModalAfterDelay(delay));
    }

    private IEnumerator ShowFinishModalAfterDelay(float delay)
    {
        yield return new WaitForSecondsRealtime(delay);
        ShowStageCompleteModal();
    }

    private void ShowStageCompleteModal()
    {
        if (resultModal == null) return;

        int buildIdx = SceneManager.GetActiveScene().buildIndex;
        float parTime = GetParTime(buildIdx);
        bool beatPar = elapsedSeconds <= parTime;

        int stars = 1;
        if (beatPar || score >= 500) stars = 2;
        if (beatPar && score >= 1000) stars = 3;

        string starString = new string('★', stars) + new string('☆', 3 - stars);
        int totalScenes = Mathf.Max(1, SceneManager.sceneCountInBuildSettings);
        bool hasNextStage = buildIdx + 1 < totalScenes;

        resultTitleText.text = hasNextStage ? "STAGE COMPLETE!" : "MOUNTAIN CONQUERED!";
        starsText.text = starString;
        resultStatsText.text =
            $"Time: <b>{elapsedSeconds:0.0}s</b>  (Par: {parTime:0.0}s)\n" +
            $"Score: <b>{score}</b>   |   Flips: <b>{flips}</b>";

        if (nextStageButton != null)
        {
            nextStageButton.gameObject.SetActive(hasNextStage);
        }

        resultModal.SetActive(true);
        Time.timeScale = 0f;
    }

    private void LoadNextStage()
    {
        Time.timeScale = 1f;
        int next = SceneManager.GetActiveScene().buildIndex + 1;
        if (next >= SceneManager.sceneCountInBuildSettings) next = 0;
        SceneManager.LoadScene(next);
    }

    private void RetryStage()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    private void RestartTour()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(0);
    }

    private void RefreshHUD()
    {
        int idx = SceneManager.GetActiveScene().buildIndex;
        if (stageText != null) stageText.text = GetStageName(idx);
        if (scoreText != null) scoreText.text = $"Score: {score}";
        if (flipsText != null) flipsText.text = $"Flips: {flips}";
        UpdateTimerUI();
    }

    private void UpdateTimerUI()
    {
        if (timerText == null) return;
        float par = GetParTime(SceneManager.GetActiveScene().buildIndex);
        timerText.text = $"Time: {elapsedSeconds:0.0}s / Par {par:0.0}s";
    }

    private static string GetStageName(int index)
    {
        return index >= 0 && index < StageNames.Length
            ? StageNames[index]
            : $"Stage {index + 1}";
    }

    private static float GetParTime(int index)
    {
        return index >= 0 && index < StageParTimes.Length ? StageParTimes[index] : 30f;
    }

    private static void EnsureEventSystem()
    {
        if (FindAnyObjectByType<EventSystem>() != null) return;
        GameObject es = new GameObject("EventSystem");
        es.AddComponent<EventSystem>();
        es.AddComponent<StandaloneInputModule>();
    }

    private void BuildHUD()
    {
        Canvas canvas = FindAnyObjectByType<Canvas>();
        if (canvas == null)
        {
            GameObject canvasObj = new GameObject("SnowBoarderHUDCanvas");
            canvas = canvasObj.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 50;

            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            canvasObj.AddComponent<GraphicRaycaster>();
        }

        TMP_FontAsset font = GetFallbackFont();

        // Top Bar
        GameObject topBar = CreatePanel("TopHUDBar", canvas.transform, new Color(0.05f, 0.12f, 0.22f, 0.86f));
        RectTransform topRect = topBar.GetComponent<RectTransform>();
        topRect.anchorMin = new Vector2(0f, 1f);
        topRect.anchorMax = new Vector2(1f, 1f);
        topRect.pivot = new Vector2(0.5f, 1f);
        topRect.sizeDelta = new Vector2(0f, 74f);

        stageText = CreateTMP("StageText", topBar.transform, font, "Stage 1/3", 28, FontStyles.Bold, new Color(0.55f, 0.90f, 1f, 1f));
        SetAnchors(stageText.rectTransform, 0f, 0.5f, 0f, 0.5f, new Vector2(28f, 0f), new Vector2(500f, 46f));
        stageText.alignment = TextAlignmentOptions.MidlineLeft;

        timerText = CreateTMP("TimerText", topBar.transform, font, "Time: 0.0s", 26, FontStyles.Bold, Color.white);
        SetAnchors(timerText.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, Vector2.zero, new Vector2(400f, 46f));
        timerText.alignment = TextAlignmentOptions.Center;

        flipsText = CreateTMP("FlipsText", topBar.transform, font, "Flips: 0", 26, FontStyles.Bold, new Color(1f, 0.86f, 0.35f, 1f));
        SetAnchors(flipsText.rectTransform, 1f, 0.5f, 1f, 0.5f, new Vector2(-240f, 0f), new Vector2(180f, 46f));
        flipsText.alignment = TextAlignmentOptions.MidlineRight;

        scoreText = CreateTMP("ScoreText", topBar.transform, font, "Score: 0", 26, FontStyles.Bold, Color.white);
        SetAnchors(scoreText.rectTransform, 1f, 0.5f, 1f, 0.5f, new Vector2(-28f, 0f), new Vector2(200f, 46f));
        scoreText.alignment = TextAlignmentOptions.MidlineRight;

        // Bottom Controls Hint Bar
        GameObject hintBar = CreatePanel("ControlsHintBar", canvas.transform, new Color(0.05f, 0.12f, 0.22f, 0.72f));
        RectTransform hintRect = hintBar.GetComponent<RectTransform>();
        hintRect.anchorMin = new Vector2(0.5f, 0f);
        hintRect.anchorMax = new Vector2(0.5f, 0f);
        hintRect.pivot = new Vector2(0.5f, 0f);
        hintRect.anchoredPosition = new Vector2(0f, 14f);
        hintRect.sizeDelta = new Vector2(880f, 38f);

        TextMeshProUGUI hintTmp = CreateTMP("HintText", hintBar.transform, font,
            "Left/Right or A/D: Spin   |   Up/W/Space: Boost   |   R: Quick Restart",
            19, FontStyles.Normal, new Color(0.88f, 0.94f, 1f, 0.92f));
        StretchFull(hintTmp.rectTransform);
        hintTmp.alignment = TextAlignmentOptions.Center;

        // Toast
        toastText = CreateTMP("ToastText", canvas.transform, font, "", 32, FontStyles.Bold, new Color(0.3f, 0.95f, 1f, 1f));
        SetAnchors(toastText.rectTransform, 0.5f, 1f, 0.5f, 1f, new Vector2(0f, -105f), new Vector2(520f, 50f));
        toastText.alignment = TextAlignmentOptions.Center;
        toastText.gameObject.SetActive(false);

        // Stage Complete Modal
        resultModal = CreatePanel("StageCompleteModal", canvas.transform, new Color(0f, 0f, 0f, 0.72f));
        StretchFull(resultModal.GetComponent<RectTransform>());

        GameObject card = CreatePanel("ResultCard", resultModal.transform, new Color(0.07f, 0.15f, 0.26f, 0.97f));
        SetAnchors(card.GetComponent<RectTransform>(), 0.5f, 0.5f, 0.5f, 0.5f, Vector2.zero, new Vector2(600f, 410f));

        resultTitleText = CreateTMP("ResultTitle", card.transform, font, "STAGE COMPLETE!", 40, FontStyles.Bold, Color.white);
        SetAnchors(resultTitleText.rectTransform, 0.5f, 1f, 0.5f, 1f, new Vector2(0f, -34f), new Vector2(540f, 56f));
        resultTitleText.alignment = TextAlignmentOptions.Center;

        starsText = CreateTMP("StarsText", card.transform, font, "★★★", 54, FontStyles.Bold, new Color(1f, 0.84f, 0.22f, 1f));
        SetAnchors(starsText.rectTransform, 0.5f, 1f, 0.5f, 1f, new Vector2(0f, -102f), new Vector2(400f, 70f));
        starsText.alignment = TextAlignmentOptions.Center;

        resultStatsText = CreateTMP("ResultStats", card.transform, font, "", 28, FontStyles.Normal, new Color(0.92f, 0.96f, 1f, 1f));
        SetAnchors(resultStatsText.rectTransform, 0.5f, 0.5f, 0.5f, 0.5f, new Vector2(0f, -6f), new Vector2(520f, 100f));
        resultStatsText.alignment = TextAlignmentOptions.Center;

        nextStageButton = CreateButton("NextStageButton", card.transform, font, "Next Stage →",
            new Vector2(-120f, 36f), new Vector2(210f, 56f), new Color(0.14f, 0.65f, 0.42f, 1f), LoadNextStage);

        CreateButton("RetryButton", card.transform, font, "Retry",
            new Vector2(120f, 36f), new Vector2(170f, 56f), new Color(0.24f, 0.36f, 0.52f, 1f), RetryStage);

        CreateButton("RestartTourButton", card.transform, font, "Stage 1",
            new Vector2(0f, 104f), new Vector2(150f, 40f), new Color(0.18f, 0.24f, 0.34f, 1f), RestartTour);

        resultModal.SetActive(false);
    }

    private static GameObject CreatePanel(string name, Transform parent, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        obj.transform.SetParent(parent, false);
        obj.GetComponent<Image>().color = color;
        return obj;
    }

    private static TextMeshProUGUI CreateTMP(
        string name, Transform parent, TMP_FontAsset font, string text, float size, FontStyles style, Color color)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        obj.transform.SetParent(parent, false);
        TextMeshProUGUI tmp = obj.GetComponent<TextMeshProUGUI>();
        if (font != null) tmp.font = font;
        tmp.text = text;
        tmp.fontSize = size;
        tmp.fontStyle = style;
        tmp.color = color;
        return tmp;
    }

    private static Button CreateButton(
        string name, Transform parent, TMP_FontAsset font, string label,
        Vector2 anchoredBottomOffset, Vector2 size, Color bgColor, UnityEngine.Events.UnityAction onClick)
    {
        GameObject obj = new GameObject(name, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        obj.transform.SetParent(parent, false);
        RectTransform rt = obj.GetComponent<RectTransform>();
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = anchoredBottomOffset;
        rt.sizeDelta = size;
        obj.GetComponent<Image>().color = bgColor;

        Button btn = obj.GetComponent<Button>();
        btn.onClick.AddListener(onClick);

        TextMeshProUGUI tmp = CreateTMP("Label", obj.transform, font, label, 22, FontStyles.Bold, Color.white);
        StretchFull(tmp.rectTransform);
        tmp.alignment = TextAlignmentOptions.Center;
        return btn;
    }

    private static void SetAnchors(RectTransform rt, float minX, float minY, float maxX, float maxY, Vector2 pos, Vector2 size)
    {
        rt.anchorMin = new Vector2(minX, minY);
        rt.anchorMax = new Vector2(maxX, maxY);
        rt.pivot = new Vector2(minX, minY);
        rt.anchoredPosition = pos;
        rt.sizeDelta = size;
    }

    private static void StretchFull(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    private static TMP_FontAsset GetFallbackFont()
    {
        if (TMP_Settings.defaultFontAsset != null) return TMP_Settings.defaultFontAsset;
        Font builtin = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        if (builtin == null) builtin = Font.CreateDynamicFontFromOSFont("Arial", 32);
        return builtin != null ? TMP_FontAsset.CreateFontAsset(builtin) : null;
    }
}
