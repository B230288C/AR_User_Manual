using UnityEngine;

public class ExitApp : MonoBehaviour
{
    public void QuitApplication()
    {
        Application.Quit();

        // 在 Editor 模式下用于测试（不会在 APK 生效）
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}