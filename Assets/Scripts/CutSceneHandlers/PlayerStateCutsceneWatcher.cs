using UnityEngine;
using UnityEngine.Video;

public class PlayerStateCutsceneWatcher : MonoBehaviour
{
    [Header("Player Reference")]
    [Tooltip("Drag Player_ARIE here (auto-finds if left empty).")]
    public ARIEPlayerController playerController;

    [Header("Cutscene Clips")]
    [Tooltip("Plays once when isDoorPowered becomes true.")]
    public VideoClip doorPoweredCutscene;

    [Tooltip("Plays once when hasSoilScanner becomes true.")]
    public VideoClip soilScannerCutscene;

    [Header("Optional Prompts After Cutscene")]
    [TextArea] public string doorPoweredPrompt;
    [TextArea] public string soilScannerPrompt;

    private bool wasDoorPowered = false;
    private bool wasSoilScannerOwned = false;

    private void Start()
    {
        if (playerController == null)
            playerController = GetComponent<ARIEPlayerController>();

        if (playerController == null)
            playerController = FindFirstObjectByType<ARIEPlayerController>();

        if (playerController != null)
        {
            // Sync initial state so it only fires when toggled from false -> true
            wasDoorPowered = playerController.isDoorPowered;
            wasSoilScannerOwned = playerController.hasSoilScanner;
        }
        else
        {
            Debug.LogError("[PlayerStateCutsceneWatcher] ARIEPlayerController not found!");
        }
    }

    private void Update()
    {
        if (playerController == null || CutsceneManager.Instance == null)
            return;

        // 1. Trigger once when isDoorPowered flips from false -> true
        if (!wasDoorPowered && playerController.isDoorPowered)
        {
            wasDoorPowered = true;
            PlayStateCutscene(doorPoweredCutscene, doorPoweredPrompt);
        }

        // 2. Trigger once when hasSoilScanner flips from false -> true
        if (!wasSoilScannerOwned && playerController.hasSoilScanner)
        {
            wasSoilScannerOwned = true;
            PlayStateCutscene(soilScannerCutscene, soilScannerPrompt);
        }
    }

    private void PlayStateCutscene(VideoClip clip, string postPrompt)
    {
        if (clip == null) return;

        CutsceneManager.Instance.PlayCutscene(clip, () =>
        {
            if (!string.IsNullOrWhiteSpace(postPrompt) && playerController != null)
                playerController.ShowPrompt(postPrompt);
        });
    }
}