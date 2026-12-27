#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.IO;

public static class ProjectBootstrap
{
    [MenuItem("Kerem Game/Create Playable City Scene")]
    public static void CreateScene()
    {
        Directory.CreateDirectory("Assets/Scenes");
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

        RenderSettings.ambientLight = new Color(.55f, .58f, .64f);
        RenderSettings.fog = true;
        RenderSettings.fogColor = new Color(.58f, .68f, .75f);
        RenderSettings.fogDensity = .006f;

        var sun = new GameObject("Sun").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.transform.rotation = Quaternion.Euler(50, -30, 0);

        var ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "City Ground";
        ground.transform.localScale = new Vector3(12, 1, 12);
        ground.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(.20f,.28f,.23f));

        for (int x=-5; x<=5; x++)
        for (int z=-5; z<=5; z++)
        {
            if (Mathf.Abs(x)%2==0 && Mathf.Abs(z)%2==0) continue;
            float h = Random.Range(5f, 22f);
            var b = GameObject.CreatePrimitive(PrimitiveType.Cube);
            b.name = "City Building";
            b.transform.position = new Vector3(x*18, h/2, z*18);
            b.transform.localScale = new Vector3(Random.Range(7f,12f), h, Random.Range(7f,12f));
            b.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(Random.Range(.25f,.55f), Random.Range(.28f,.52f), Random.Range(.32f,.58f)));
        }

        var player = GameObject.CreatePrimitive(PrimitiveType.Capsule);
        player.name = "Player";
        player.transform.position = new Vector3(0,1,0);
        player.AddComponent<CharacterController>();
        player.AddComponent<ThirdPersonPlayer>();

        var cameraObj = new GameObject("Main Camera");
        cameraObj.tag = "MainCamera";
        var cam = cameraObj.AddComponent<Camera>();
        cam.fieldOfView = 65;
        cameraObj.AddComponent<AudioListener>();
        var follow = cameraObj.AddComponent<FollowCamera>();
        follow.target = player.transform;
        follow.offset = new Vector3(0, 4, -7);

        var car = GameObject.CreatePrimitive(PrimitiveType.Cube);
        car.name = "Driveable Car";
        car.transform.position = new Vector3(5, .7f, 5);
        car.transform.localScale = new Vector3(2, 1, 4);
        car.GetComponent<Renderer>().sharedMaterial = MakeMat(new Color(.05f,.25f,.8f));
        car.AddComponent<Rigidbody>().isKinematic = true;
        car.AddComponent<VehicleSeat>();

        var canvasObj = new GameObject("Mobile UI");
        var canvas = canvasObj.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvasObj.AddComponent<CanvasScaler>().uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvasObj.AddComponent<GraphicRaycaster>();

        var labelObj = new GameObject("Instructions");
        labelObj.transform.SetParent(canvasObj.transform, false);
        var text = labelObj.AddComponent<Text>();
        text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
        text.fontSize = 26;
        text.color = Color.white;
        text.alignment = TextAnchor.UpperLeft;
        text.text = "KEREM CITY\nSol: hareket  |  Sag: kamera\nArac dugmesi: bin / in";
        var rt = text.rectTransform;
        rt.anchorMin = new Vector2(0,1); rt.anchorMax = new Vector2(0,1);
        rt.pivot = new Vector2(0,1); rt.anchoredPosition = new Vector2(24,-24);
        rt.sizeDelta = new Vector2(650,150);

        EditorSceneManager.SaveScene(scene, "Assets/Scenes/Main.unity");
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene("Assets/Scenes/Main.unity", true) };
        AssetDatabase.SaveAssets();
        Debug.Log("KEREM CITY sahnesi oluşturuldu.");
    }

    static Material MakeMat(Color color)
    {
        var shader = Shader.Find("Standard");
        if (shader == null) shader = Shader.Find("Universal Render Pipeline/Lit");
        var m = new Material(shader);
        m.color = color;
        return m;
    }
}

public class KeremBuildSceneHook : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;
    public void OnPreprocessBuild(UnityEditor.Build.Reporting.BuildReport report)
    {
        if (!File.Exists("Assets/Scenes/Main.unity"))
            ProjectBootstrap.CreateScene();
    }
}
#endif
