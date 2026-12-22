using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class DroneCaptureCutsceneHandler : MonoBehaviour
{
    public static DroneCaptureCutsceneHandler Instance { get; private set; }

    [Header("Battery / Capture Settings")]
    public int maxBattery = 3;
    private int currentBattery;

    [Header("Capture Cutscene Videos")]
    [Tooltip("Plays on 1st and 2nd capture (when battery drops to 2 or 1).")]
    public VideoClip captureWarningClip;

    [Tooltip("Plays on 3rd capture (when battery reaches 0).")]
    public VideoClip captureGameOverClip;

    [Header("Post-Capture Behavior")]
    [Tooltip("Optional checkpoint transform to move AR-IE back to after capture 1 & 2.")]
    public Transform respawnCheckpoint;
    public bool reloadSceneOnThirdCapture = true;

    [Header("Optional Prompts")]
    [TextArea] public string warningPrompt = "WARNING: Corpo-Drone drained 1 battery cell! Avoid detection.";

    private bool isHandlingCapture = false;
    private readonly List<AudioSource> pausedAudioSources = new List<AudioSource>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        currentBattery = maxBattery;
    }

    /// <summary>
    /// Call this from your Corpo-Drone detection script whenever the drone catches AR-IE.
    /// </summary>
    public void OnDroneCapture(GameObject playerObj = null, Action onAfterCutscene = null)
    {
        if (isHandlingCapture) return;
        isHandlingCapture = true;

        currentBattery = Mathf.Max(0, currentBattery - 1);

        bool isFinalCapture = (currentBattery <= 0);
        VideoClip clipToPlay = isFinalCapture ? captureGameOverClip : captureWarningClip;

        if (CutsceneManager.Instance != null && clipToPlay != null)
        {
            PauseAllBackgroundAudio();

            CutsceneManager.Instance.PlayCutscene(clipToPlay, () =>
            {
                ResumeBackgroundAudio();
                HandlePostCapture(playerObj, isFinalCapture, onAfterCutscene);
            });
        }
        else
        {
            HandlePostCapture(playerObj, isFinalCapture, onAfterCutscene);
        }
    }

    private void PauseAllBackgroundAudio()
    {
        pausedAudioSources.Clear();

        AudioSource[] allSources = FindObjectsByType<AudioSource>(FindObjectsSortMode.None);
        foreach (AudioSource src in allSources)
        {
            if (src != null && src.isPlaying)
            {
                // Skip AudioSource if it belongs to CutsceneManager
                if (CutsceneManager.Instance != null && src.transform.IsChildOf(CutsceneManager.Instance.transform))
                    continue;

                src.Pause();
                pausedAudioSources.Add(src);
            }
        }
    }

    private void ResumeBackgroundAudio()
    {
        foreach (AudioSource src in pausedAudioSources)
        {
            if (src != null)
                src.UnPause();
        }
        pausedAudioSources.Clear();
    }

    private void HandlePostCapture(GameObject playerObj, bool isFinalCapture, Action onAfterCutscene)
    {
        if (isFinalCapture)
        {
            if (reloadSceneOnThirdCapture)
            {
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
                return;
            }
        }
        else
        {
            // Teleport player back to checkpoint if assigned (handles CharacterController safely)
            if (playerObj != null && respawnCheckpoint != null)
            {
                CharacterController cc = playerObj.GetComponent<CharacterController>();
                if (cc != null) cc.enabled = false;
                playerObj.transform.SetPositionAndRotation(respawnCheckpoint.position, respawnCheckpoint.rotation);
                if (cc != null) cc.enabled = true;
            }

            if (playerObj != null && !string.IsNullOrWhiteSpace(warningPrompt))
            {
                ARIEPlayerController player = playerObj.GetComponent<ARIEPlayerController>();
                if (player != null)
                    player.ShowPrompt(warningPrompt);
            }
        }

        isHandlingCapture = false;
        onAfterCutscene?.Invoke();
    }

    public int GetRemainingBattery() => currentBattery;
}