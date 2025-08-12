using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SubtitleSyncManager : MonoBehaviour
{
    [System.Serializable]
    public class SubtitleLine
    {
        public float startTime;
        public float endTime;
        public string content;
    }

    public List<SubtitleLine> subtitles = new List<SubtitleLine>();
    public AudioSource audioSource;
    public TextMeshProUGUI subtitleText;
    public Slider progressSlider;
    public Button playPauseButton;
    public TextMeshProUGUI playPauseButtonText;

    private bool isDraggingSlider = false;

    void Start()
    {
        UpdateSubtitleDisplay();
        playPauseButton.onClick.AddListener(TogglePlayPause);
        progressSlider.onValueChanged.AddListener(OnSliderChanged);
    }

    void Update()
    {
        if (!audioSource.clip || isDraggingSlider) return;

        // ✅ 检查是否播放中
        if (audioSource.isPlaying)
        {
            // 更新进度条
            progressSlider.value = audioSource.time / audioSource.clip.length;

            // 刷新字幕
            UpdateSubtitleDisplay();
        }
        else if (audioSource.time >= audioSource.clip.length) // ✅ 播放完毕
        {
            progressSlider.value = 0;
            audioSource.time = 0;
            playPauseButtonText.text = "▶"; // 重设播放按钮图示
            UpdateSubtitleDisplay();
        }
    }


    void UpdateSubtitleDisplay()
    {
        string result = "";
        float currentTime = audioSource.time;

        foreach (var line in subtitles)
        {
            if (currentTime >= line.startTime && currentTime <= line.endTime)
                result += $"<color=white>{line.content}</color>";
            else
                result += $"<color=black>{line.content}</color>";
        }

        subtitleText.text = result;
    }

    public void SetAudioAndSubtitles(AudioClip clip, List<SubtitleLine> lines)
    {
        if (!clip || lines == null || lines.Count == 0)
        {
            Debug.LogWarning("缺少语音或字幕");
            return;
        }

        audioSource.Stop();
        audioSource.clip = clip;
        subtitles = lines;

        // 初始化显示
        subtitleText.text = "";
        progressSlider.value = 0;
        playPauseButtonText.text = "▶";
        audioSource.time = 0;

        subtitleText.fontSize = 9;
        UpdateSubtitleDisplay();

    }

    public void TogglePlayPause()
    {
        if (audioSource.isPlaying)
        {
            audioSource.Pause();
            playPauseButtonText.text = "▶";
        }
        else
        {
            if (audioSource.time >= audioSource.clip.length) // ✅ 播放完了，就从头开始
            {
                audioSource.time = 0;
            }

            audioSource.Play();
            playPauseButtonText.text = "⏸";
        }
    }


    public void OnSliderChanged(float value)
    {
        if (!audioSource.clip) return;

        isDraggingSlider = true;
        float newTime = value * audioSource.clip.length;
        audioSource.time = newTime;
        UpdateSubtitleDisplay();
        isDraggingSlider = false;
    }
}
