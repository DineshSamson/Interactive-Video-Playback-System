using TMPro;
using UnityEngine;

public class WarningCard : MonoBehaviour
{
    public static WarningCard instance;

    public GameObject warningCard;
    public TMP_Text warningText;

    public SoundManager soundManager;

    private void Awake()
    {
        if (instance == null)
            instance = this;
    }

    private void Start()
    {
        CloseWarning();
    }

    public void ShowWarning(string message)
    {
        soundManager.WarningMenuSound();
        warningText.text = message;
        warningCard.SetActive(true);

        Invoke("CloseWarning", 5);
    }

    public void CloseWarning()
    {
        warningText.text = "";
        warningCard.SetActive(false);
    }
}
