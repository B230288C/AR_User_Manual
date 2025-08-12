using UnityEngine;

public class AudioPlayerManager : MonoBehaviour
{
    public AudioSource audioSource;

    public void PlayAudio(AudioClip clip)
    {
        if (clip == null) return;

        audioSource.Stop();
        audioSource.clip = clip;
        audioSource.Play();
    }

    public void StopAudio()
    {
        audioSource.Stop();
    }

    public bool IsPlaying()
    {
        return audioSource.isPlaying;
    }
}
