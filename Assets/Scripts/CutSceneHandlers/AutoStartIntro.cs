using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class AutoStartIntro : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private string nextSceneName = "MainWorld";

    private bool loaded;

    private void Start()
    {
        if (videoPlayer == null)
        {
            GoToGame();
            return;
        }

        videoPlayer.playOnAwake = true;
        videoPlayer.loopPointReached += OnVideoEnded;
        videoPlayer.Play();
    }

   

    private void OnVideoEnded(VideoPlayer vp)
    {
        GoToGame();
    }

    private void GoToGame()
    {
        if (loaded) return;
        loaded = true;
        SceneManager.LoadScene(nextSceneName);
    }
}