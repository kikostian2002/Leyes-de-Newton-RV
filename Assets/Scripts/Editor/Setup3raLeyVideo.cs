using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine.Video;
using UnityEngine.SceneManagement;

public class Setup3raLeyVideo : EditorWindow
{
    [MenuItem("Newton/Video 3ra Ley")]
    public static void Ejecutar()
    {
        RenderTexture rt = AssetDatabase.LoadAssetAtPath<RenderTexture>("Assets/VideoTexture3raLey.renderTexture");
        if (rt == null)
        {
            rt = new RenderTexture(1280, 720, 0);
            rt.name = "VideoTexture3raLey";
            AssetDatabase.CreateAsset(rt, "Assets/VideoTexture3raLey.renderTexture");
            AssetDatabase.SaveAssets();
        }

        GameObject vpGO = GameObject.Find("VideoPlayer3raLey");
        if (vpGO == null) vpGO = new GameObject("VideoPlayer3raLey");

        VideoPlayer vp = vpGO.GetComponent<VideoPlayer>();
        if (vp == null) vp = vpGO.AddComponent<VideoPlayer>();

        VideoClip clip = AssetDatabase.LoadAssetAtPath<VideoClip>("Assets/Videos/3raLey.mp4");
        if (clip != null) vp.clip = clip;
        else Debug.LogWarning("No se encontro Assets/Videos/3raLey.mp4");

        vp.renderMode = VideoRenderMode.RenderTexture;
        vp.targetTexture = rt;
        vp.playOnAwake = true;
        vp.isLooping = true;
        vp.audioOutputMode = VideoAudioOutputMode.Direct;

        EditorUtility.SetDirty(vpGO);
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Video 3ra Ley configurado OK. RenderTexture: VideoTexture3raLey");
    }
}
