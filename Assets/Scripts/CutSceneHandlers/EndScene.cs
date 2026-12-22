using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(Collider))]
public class EndScene : MonoBehaviour
{
    [Header("Ending Cutscene Playlist (Plays in Order)")]
    [Tooltip("Add as many ending videos as needed. They will play one by one.")]
    public List<VideoClip> endingVideos = new List<VideoClip>();

    [Header("Timing")]
    [Tooltip("Optional delay in seconds after the last video before closing the game.")]
    public float quitDelaySeconds = 0.5f;

    private bool hasTriggered = false;
    private int currentIndex = 0;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player") || other.name.Contains("Player"))
        {
            StartEndingSequence();
        }
    }

    public void StartEndingSequence()
    {
        if (hasTriggered) return;
        hasTriggered = true;
        currentIndex = 0;
        PlayNextVideo();
    }

    private void PlayNextVideo()
    {
        while (currentIndex < endingVideos.Count && endingVideos[currentIndex] == null)
        {
            currentIndex++;
        }

        if (currentIndex >= endingVideos.Count || CutsceneManager.Instance == null)
        {
            StartCoroutine(QuitAfterDelay());
            return;
        }

        VideoClip clipToPlay = endingVideos[currentIndex];
        currentIndex++;

        CutsceneManager.Instance.PlayCutscene(clipToPlay, () =>
        {
            // Wait 1 unscaled frame so CutsceneManager finishes its cleanup before starting the next clip
            StartCoroutine(PlayNextAfterFrame());
        });
    }

    private IEnumerator PlayNextAfterFrame()
    {
        yield return null;
        PlayNextVideo();
    }

    private IEnumerator QuitAfterDelay()
    {
        yield return new WaitForSecondsRealtime(quitDelaySeconds);
        Debug.Log("[EndingSequenceTrigger] Ending sequence complete. Quitting application...");

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}