using UnityEngine;
using System.Collections.Generic;

public class UIPanelCloser : MonoBehaviour
{
    [Header("点击返回后要隐藏的面板")]
    public List<GameObject> panelsToHide;

    [Header("点击返回后要重新显示的按钮")]
    public List<GameObject> buttonsToShow;

    public void ClosePanels()
    {
        // 关闭要隐藏的面板
        foreach (GameObject panel in panelsToHide)
        {
            if (panel) panel.SetActive(false);
        }

        // 重新显示按钮
        foreach (GameObject button in buttonsToShow)
        {
            if (button) button.SetActive(true);
        }
    }
}
