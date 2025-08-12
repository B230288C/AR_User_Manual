using UnityEngine;

public class HowToUseUI : MonoBehaviour
{
    public GameObject howToUsePanel;

    public void TogglePanel()
    {
        // 切换面板的显示状态：如果当前是显示的就隐藏，反之显示
        howToUsePanel.SetActive(!howToUsePanel.activeSelf);
    }
}
