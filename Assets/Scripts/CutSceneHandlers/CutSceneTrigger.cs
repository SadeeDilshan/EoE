using UnityEngine;
using UnityEngine.Video;

[RequireComponent(typeof(Collider))]
public class CutSceneTrigger : MonoBehaviour
{
    [Header("Cutscene Settings")]
    public VideoClip cutsceneClip;
    public bool disableAfterPlay = true;

    [Header("Optional Prompt After Video")]
    [TextArea] public string postCutscenePrompt;

    private bool hasTriggered = false;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasTriggered) return;

        if (other.CompareTag("Player") || other.name.Contains("Player"))
        {
            hasTriggered = true;

            if (CutsceneManager.Instance != null && cutsceneClip != null)
            {
                CutsceneManager.Instance.PlayCutscene(cutsceneClip, () =>
                {
                    if (!string.IsNullOrWhiteSpace(postCutscenePrompt))
                    {
                        ARIEPlayerController player = other.GetComponent<ARIEPlayerController>();
                        if (player != null)
                            player.ShowPrompt(postCutscenePrompt);
                    }

                    if (disableAfterPlay)
                        gameObject.SetActive(false);
                    else
                        hasTriggered = false;
                });
            }
            else if (disableAfterPlay)
            {
                gameObject.SetActive(false);
            }
        }
    }
}