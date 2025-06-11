using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.Video;

public class VideoPlayerManager : MonoBehaviour
{
    public VideoPlayer videoPlayer;
    public InteractionScreenController interactionScreenController;
    public FadeController fadeController;
    private string videoPath = "";

    public bool isSwitchingFromeVideo = false;

    private Coroutine videoEndRoutine = null;
    private void Start()
    {
        if (Display.displays.Length > 1)
        {
            Display.displays[1].Activate();
        }        
    }

    public void CheckVideoAvailablity(int VideoIndex)
    {
        videoPath = "";
        string fineName = interactionScreenController.videoFilesName[VideoIndex];
        string fullPath = Path.Combine(Application.streamingAssetsPath, fineName);

        if (!File.Exists(fullPath))
        {
            //Debug.LogWarning("Video file not found: " + fullPath);
            WarningCard.instance.ShowWarning("Video file not found");
            return;
        }
        else
        {
            fadeController.FadeIn(ShowVideo);
            videoPath = fineName;
        }
    }

    public void ShowVideo()
    {
        if (videoPath != "")
        {
            videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, videoPath);

            videoPlayer.isLooping = false;
            videoPlayer.Prepare();

            videoPlayer.prepareCompleted += (vp) => vp.Play();
            isSwitchingFromeVideo =true;

            fadeController.FadeOut();

            //videoPlayer.loopPointReached += OnVideoEnd;

            if (videoEndRoutine != null)
            {
                StopCoroutine(videoEndRoutine);
                videoEndRoutine = null;
            }
                
            videoEndRoutine =  StartCoroutine(OnVideoEnd());
        }
    }

    IEnumerator OnVideoEnd()
    {

        while (!videoPlayer.isPlaying)
            yield return null;

        while (videoPlayer.length <= 0)
            yield return null;

        double waitTime = videoPlayer.length - 1.0;

        while (videoPlayer.time < waitTime)
            yield return null;

        fadeController.FadeIn(PlayIdelVideo);
    }

    public void PlayIdelVideo()
    {
        string fullPath = Path.Combine(Application.streamingAssetsPath, interactionScreenController.IdleName);

        if (!File.Exists(fullPath))
        {
           // Debug.LogWarning("Video file not found: " + fullPath);
            WarningCard.instance.ShowWarning("Video file not found");
            return;
        }

        videoPlayer.url = System.IO.Path.Combine(Application.streamingAssetsPath, interactionScreenController.IdleName);

        videoPlayer.isLooping = true;
        videoPlayer.Prepare();

        videoPlayer.prepareCompleted += (vp) => vp.Play();

        if(isSwitchingFromeVideo)
        {
            isSwitchingFromeVideo = false;
            fadeController.FadeOut();
        }
            
    }









}
