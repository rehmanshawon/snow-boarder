using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;

/// <summary>
/// Generates Levels 2 and 3 from Level1's working physics/camera/player setup,
/// populates Gold Collectibles and Turbo Speed Gates along jump arcs,
/// and registers [Level1, Level2, Level3] in EditorBuildSettings.
/// </summary>
public static class SnowBoarderLevelBuilder
{
    private const string Level1Path = "Assets/Scenes/Level1.unity";
    private const string Level2Path = "Assets/Scenes/Level2.unity";
    private const string Level3Path = "Assets/Scenes/Level3.unity";

    [MenuItem("Tools/SnowBoarder/Generate All 3 Levels")]
    public static void GenerateAllLevels()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            return;
        }

        // 1. Populate Collectibles & SpeedGates in Level 1
        Scene level1 = EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);
        PopulateItemsAlongExistingSpline(level1, gateStep: 2);
        EditorSceneManager.SaveScene(level1, Level1Path);

        // 2. Clone Level 1 -> Level 2 (Glacier Ridge)
        AssetDatabase.CopyAsset(Level1Path, Level2Path);
        AssetDatabase.Refresh();
        Scene level2 = EditorSceneManager.OpenScene(Level2Path, OpenSceneMode.Single);
        BuildProceduralCourse(
            level2,
            courseLength: 260f,
            dropHeight: 42f,
            hillAmplitude: 7.5f,
            hillFrequency: 0.065f,
            tint: new Color(0.82f, 0.93f, 1f, 1f),
            skyColor: new Color(0.11f, 0.24f, 0.42f, 1f),
            gateCount: 2);
        EditorSceneManager.SaveScene(level2, Level2Path);

        // 3. Clone Level 1 -> Level 3 (Avalanche Summit)
        AssetDatabase.CopyAsset(Level1Path, Level3Path);
        AssetDatabase.Refresh();
        Scene level3 = EditorSceneManager.OpenScene(Level3Path, OpenSceneMode.Single);
        BuildProceduralCourse(
            level3,
            courseLength: 340f,
            dropHeight: 62f,
            hillAmplitude: 10.5f,
            hillFrequency: 0.075f,
            tint: new Color(0.90f, 0.85f, 1f, 1f),
            skyColor: new Color(0.16f, 0.12f, 0.30f, 1f),
            gateCount: 3);
        EditorSceneManager.SaveScene(level3, Level3Path);

        // 4. Register all 3 levels in EditorBuildSettings
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(Level1Path, true),
            new EditorBuildSettingsScene(Level2Path, true),
            new EditorBuildSettingsScene(Level3Path, true)
        };

        EditorSceneManager.OpenScene(Level1Path, OpenSceneMode.Single);
        AssetDatabase.SaveAssets();
        Debug.Log("[SnowBoarderLevelBuilder] Generated Level 1, Level 2, and Level 3 and updated Build Settings.");
    }

    private static void PopulateItemsAlongExistingSpline(Scene scene, int gateStep)
    {
        ClearGeneratedItems();

        SpriteShapeController ssc = Object.FindAnyObjectByType<SpriteShapeController>();
        if (ssc == null) return;

        GameObject root = new GameObject("GeneratedCourseItems");
        Spline spline = ssc.spline;
        int count = spline.GetPointCount();

        // Find surface points (skipping the deep bottom-closing points of the closed sprite shape)
        List<Vector3> surfacePoints = new List<Vector3>();
        for (int i = 0; i < count; i++)
        {
            Vector3 worldPt = ssc.transform.TransformPoint(spline.GetPosition(i));
            if (worldPt.y > -80f)
            {
                surfacePoints.Add(worldPt);
            }
        }

        int gatesPlaced = 0;
        for (int i = 2; i < surfacePoints.Count - 2; i += 2)
        {
            Vector3 pt = surfacePoints[i];
            if (i % (gateStep * 4) == 0 && gatesPlaced < 2)
            {
                CreateSpeedGate(root.transform, pt + new Vector3(0f, 2.2f, 0f));
                gatesPlaced++;
            }
            else
            {
                CreateCollectible(root.transform, pt + new Vector3(0f, 2.4f, 0f));
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static void BuildProceduralCourse(
        Scene scene,
        float courseLength,
        float dropHeight,
        float hillAmplitude,
        float hillFrequency,
        Color tint,
        Color skyColor,
        int gateCount)
    {
        ClearGeneratedItems();

        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.backgroundColor = skyColor;
        }

        SpriteShapeController ssc = Object.FindAnyObjectByType<SpriteShapeController>();
        if (ssc == null) return;

        ssc.transform.position = Vector3.zero;
        ssc.transform.rotation = Quaternion.identity;
        ssc.transform.localScale = Vector3.one;

        SpriteShapeRenderer ssr = ssc.GetComponent<SpriteShapeRenderer>();
        if (ssr != null)
        {
            ssr.color = tint;
        }

        Spline spline = ssc.spline;
        spline.Clear();

        const int steps = 28;
        float stepX = courseLength / steps;
        List<Vector3> surfacePoints = new List<Vector3>();

        for (int i = 0; i <= steps; i++)
        {
            float x = i * stepX;
            float t = (float)i / steps;

            // Smooth downhill slope + sinusoidal jump ramps + flat start & finish zones
            float baseDrop = -t * dropHeight;
            float envelope = Mathf.Sin(t * Mathf.PI); // 0 at start and end for clean flat pads
            float waves = Mathf.Sin(x * hillFrequency) * hillAmplitude * envelope;
            float y = baseDrop + waves;

            Vector3 pt = new Vector3(x, y, 0f);
            surfacePoints.Add(pt);
            spline.InsertPointAt(i, pt);
            spline.SetTangentMode(i, ShapeTangentMode.Continuous);
            spline.SetLeftTangent(i, new Vector3(-stepX * 0.35f, 0f, 0f));
            spline.SetRightTangent(i, new Vector3(stepX * 0.35f, 0f, 0f));
        }

        // Close the bottom of the SpriteShape cleanly far below the course
        float bottomY = -dropHeight - 60f;
        spline.InsertPointAt(steps + 1, new Vector3(courseLength, bottomY, 0f));
        spline.SetTangentMode(steps + 1, ShapeTangentMode.Linear);
        spline.InsertPointAt(steps + 2, new Vector3(0f, bottomY, 0f));
        spline.SetTangentMode(steps + 2, ShapeTangentMode.Linear);

        ssc.BakeCollider();

        // Position Player at start pad
        PlayerControlller player = Object.FindAnyObjectByType<PlayerControlller>();
        if (player != null)
        {
            player.transform.position = surfacePoints[0] + new Vector3(4f, 2.2f, 0f);
            player.transform.rotation = Quaternion.identity;
        }

        // Position Finish Line near end pad
        FinishLine finish = Object.FindAnyObjectByType<FinishLine>();
        if (finish != null)
        {
            Vector3 finishPt = surfacePoints[surfacePoints.Count - 2];
            finish.transform.position = finishPt + new Vector3(0f, 1.5f, 0f);
        }

        // Place Collectibles & Speed Gates along the course
        GameObject root = new GameObject("GeneratedCourseItems");
        int gatesPlaced = 0;
        for (int i = 3; i < surfacePoints.Count - 3; i += 2)
        {
            Vector3 pt = surfacePoints[i];
            if (gatesPlaced < gateCount && i % 6 == 3)
            {
                CreateSpeedGate(root.transform, pt + new Vector3(0f, 2.0f, 0f));
                gatesPlaced++;
            }
            else
            {
                CreateCollectible(root.transform, pt + new Vector3(0f, 2.8f, 0f));
            }
        }

        EditorSceneManager.MarkSceneDirty(scene);
    }

    private static void ClearGeneratedItems()
    {
        GameObject existing = GameObject.Find("GeneratedCourseItems");
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
        }
    }

    private static void CreateCollectible(Transform parent, Vector3 pos)
    {
        GameObject obj = new GameObject("GoldCoin");
        obj.transform.SetParent(parent);
        obj.transform.position = pos;
        CircleCollider2D col = obj.AddComponent<CircleCollider2D>();
        col.isTrigger = true;
        col.radius = 0.65f;
        obj.AddComponent<CollectibleItem>();
    }

    private static void CreateSpeedGate(Transform parent, Vector3 pos)
    {
        GameObject obj = new GameObject("SpeedGate");
        obj.transform.SetParent(parent);
        obj.transform.position = pos;
        BoxCollider2D col = obj.AddComponent<BoxCollider2D>();
        col.isTrigger = true;
        col.size = new Vector2(1.4f, 3.2f);
        obj.AddComponent<SpeedGate>();
    }
}
