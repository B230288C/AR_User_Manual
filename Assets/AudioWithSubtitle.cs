using UnityEngine;
using System.Collections.Generic;

public class AudioWithSubtitle : MonoBehaviour
{
    public LocalizedSubtitleData subtitleData;
    public SubtitleSyncManager subtitleManager;

    public void PlayThisSection()
    {
        if (!subtitleData || !subtitleManager)
        {
            Debug.LogWarning("缺少字幕数据或管理器");
            return;
        }

        AppLanguage lang = LanguageManager.Instance.currentLanguage;

        AudioClip clip = subtitleData.GetClip(lang);
        List<LocalizedSubtitleData.SubtitleLine> lines = subtitleData.GetSubtitles(lang);

        if (clip == null || lines == null || lines.Count == 0)
        {
            Debug.LogWarning("没有找到当前语言的音频或字幕！");
            return;
        }

        // 类型转换为 SubtitleSyncManager 的 SubtitleLine 类型
        var convertedLines = new List<SubtitleSyncManager.SubtitleLine>();
        foreach (var line in lines)
        {
            convertedLines.Add(new SubtitleSyncManager.SubtitleLine
            {
                startTime = line.startTime,
                endTime = line.endTime,
                content = line.content
            });
        }
        subtitleManager.SetAudioAndSubtitles(clip, convertedLines);
        subtitleManager.TogglePlayPause();
    }
}
