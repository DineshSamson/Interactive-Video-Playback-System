using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
//using UnityEngine.Windows;

public class InteractionScreenController : MonoBehaviour
{
    public GameObject mainScreen;
    public GameObject optionScreen;

    public GameObject[] optionsButtons;
    public VideoPlayerManager playerManager;

    //Supported extensions by unity video player
    private string[] supportedExtensions = new[] { ".mp4", ".mov", ".avi", ".webm", ".m4v", ".asf", ".dv", ".mpg", ".mpeg", ".ogv", ".vp8", "wmv"};

    private void Start()
    {
        for (int i = 0; i < optionsButtons.Length; i++)
        {
            LeanTween.scale(optionsButtons[i].gameObject, new Vector2(0, 0), 0f);
            optionsButtons[i].SetActive(false);
        }

        ShowMainScreen();
        SetupOptionButtons();     
    }

    private void EnableOptionButtons()
    {
        foreach(var option in optionsButtons) 
        {
            LeanTween.scale(option, new Vector3(1,1,1), 0.2f);
        }
    }

    public void ShowMainScreen()
    {
        mainScreen.SetActive(true);
    }

    public void HideMainScreen() 
    {
        mainScreen.SetActive(false);
    }

    public void ShowOptionScreen()
    {
        string[] videoFiles = Directory.GetFiles(Application.streamingAssetsPath).Where(file => supportedExtensions.Contains(Path.GetExtension(file).ToLower())).ToArray();
        if (videoFiles.Length > 0)
        {

            EnableOptionButtons();
            HideMainScreen();
        }
        else
        {
            WarningCard.instance.ShowWarning("No video file found");
            return;
        }
    }

    public void HideOptionScreen()
    {
        optionScreen.SetActive(false);
    }

    //[SerializeField]
    public List<string> videoFilesName = new List<string>();
    public string IdleName;

    private void SetupOptionButtons()
    {
        string[] videoFiles = Directory.GetFiles(Application.streamingAssetsPath).Where(file => supportedExtensions.Contains(Path.GetExtension(file).ToLower())).ToArray();

        if(videoFiles.Length == 0)
        {
            //Debug.Log("No video file found");
            WarningCard.instance.ShowWarning("No video file found");
            return;
        }

        foreach (string videoFile in videoFiles) 
        {
            string name = Path.GetFileNameWithoutExtension(videoFile);
            if (name != "Idle")
            {
                videoFilesName.Add(Path.GetFileName(videoFile));
            }
            else if (name == "Idle")
            {
                IdleName = Path.GetFileName(videoFile);

                playerManager.PlayIdelVideo();
            }
        }

        for(int i=0; i < optionsButtons.Length; i++)
        {
            if(i > videoFiles.Length -2) 
            {
                return;
            }

            int k = i;
            optionsButtons[k].SetActive(true);

            int dotIndex = videoFilesName[i].IndexOf('.');

            string result = dotIndex >= 0 ? videoFilesName[i].Substring(0, dotIndex) : videoFilesName[i];

            optionsButtons[k].transform.GetChild(0).GetComponent<TMP_Text>().text = result;
        }
    }

    public void ButtonSelection(int index)
    {
        for(int i=0; i < optionsButtons.Length; i++) 
        {
            optionsButtons[i].GetComponent<Image>().color = new Color32(255, 255, 255, 255);
            if (i == index)
            {
                optionsButtons[i].GetComponent<Image>().color = new Color32(7, 63, 253, 255);
            }
        }
    }

    bool IsSupportedFormat(string videoFile)
    {
        string extension = Path.GetExtension(videoFile).ToLower();
        return extension == ".mp4" || extension ==  ".webm" || extension == ".mov";
    }
}
