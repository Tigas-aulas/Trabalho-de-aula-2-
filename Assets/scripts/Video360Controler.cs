using UnityEngine;
using UnityEngine.Video;
public class Video360Controller : MonoBehaviour
{
    [SerializeField] private VideoPlayer videoPlayer;
    public void PlayVideo() => videoPlayer.Play();
    public void PauseVideo() => videoPlayer.Pause();
    public void RestartVideo()
    {
        if (videoPlayer.canSetTime) videoPlayer.time = 0;
        videoPlayer.Play();
    }
}