using UnityEngine;
using System.Collections.Generic;

public class UIPanelOpener : MonoBehaviour
{
    [Header("点击此按钮时要显示的面板")]
    public List<GameObject> panelsToShow;

    [Header("点击此按钮时要隐藏的按钮（例如主按钮、语言按钮等）")]
    public List<GameObject> buttonsToHide;

    public void OpenPanels()
    {
        // 打开要显示的面板
        foreach (GameObject panel in panelsToShow)
        {
            if (panel) panel.SetActive(true);
        }

        // 隐藏按钮
        foreach (GameObject button in buttonsToHide)
        {
            if (button) button.SetActive(false);
        }
    }
}
