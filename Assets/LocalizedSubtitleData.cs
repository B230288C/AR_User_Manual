using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(menuName = "ARSubtitle/Localized Subtitle Data")]
public class LocalizedSubtitleData : ScriptableObject
{
    [System.Serializable]
    public class SubtitleLine
    {
        public float startTime;
        public float endTime;
        public string content;
    }

    [System.Serializable]
    public class SubtitleGroup
    {
        public AppLanguage language;
        public AudioClip audioClip;
        public List<SubtitleLine> subtitles;
    }

    public List<SubtitleGroup> localizedSubtitles;

    public AudioClip GetClip(AppLanguage lang)
    {
        foreach (var group in localizedSubtitles)
        {
            if (group.language == lang)
                return group.audioClip;
        }
        return null;
    }

    public List<SubtitleLine> GetSubtitles(AppLanguage lang)
    {
        foreach (var group in localizedSubtitles)
        {
            if (group.language == lang)
                return group.subtitles;
        }
        return null;
    }
}
