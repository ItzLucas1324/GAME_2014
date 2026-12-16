using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuScript : MonoBehaviour
{
    [SerializeField] GameObject howToPlayParent, instructionsPlayer, instructionsPlatform, healthPickup, forceMeterPickup, generator, exitDoor;
    [SerializeField] GameObject[] helpScreens;
    [SerializeField] Button previousButton, nextButton;
    [SerializeField] Slider masterSlider, musicSlider, sfxSlider;
    [SerializeField] Toggle hapticsToggle;
    Animator anDoor;
    private int currentHelpScreen = 0;

    void Start()
    {
        SoundManager.Instance.PlayMusic("Star Wars - The Force Unleashed");

        instructionsPlayer.SetActive(false);
        instructionsPlatform.SetActive(false);

        if (SoundManager.Instance == null)
        {
            Debug.LogError("SoundManager can not be found!");
        }

        anDoor = exitDoor.GetComponent<Animator>();

        hapticsToggle.SetIsOnWithoutNotify(HapticFeedback.Instance.isHapticsEnabled);
        hapticsToggle.onValueChanged.AddListener(HapticFeedback.Instance.SetHapticsEnabled);

        masterSlider.SetValueWithoutNotify(SoundManager.Instance.MasterVolume);
        sfxSlider.SetValueWithoutNotify(SoundManager.Instance.SfxVolume);
        musicSlider.SetValueWithoutNotify(SoundManager.Instance.MusicVolume);

        masterSlider.onValueChanged.AddListener(OnMasterChanged);
        sfxSlider.onValueChanged.AddListener(OnSfxChanged);
        musicSlider.onValueChanged.AddListener(OnMusicChanged);
    }

    public void OpenLevelOne()
    {
        SceneManager.LoadScene("Level1");
    }

    public void OpenLevelTwo()
    {
        SceneManager.LoadScene("Level2");
    }

    public void OpenLevelThree()
    {
        SceneManager.LoadScene("Level3");
    }

    public void CloseHowToPlay()
    {
        howToPlayParent.SetActive(false);
        instructionsPlayer.SetActive(false);
        instructionsPlatform.SetActive(false);
        healthPickup.SetActive(false);
        forceMeterPickup.SetActive(false);
    }

    public void HowToPlayButtonPressed()
    {
        currentHelpScreen = 0;
        ShowCurrentScreen();
        instructionsPlayer.SetActive(true);
        instructionsPlatform.SetActive(true);
    }

    public void NextButtonPressed()
    {
        if (currentHelpScreen < helpScreens.Length - 1)
        {
            currentHelpScreen++;
            ShowCurrentScreen();
        }
    }

    public void PreviousButtonPressed()
    {
        if (currentHelpScreen > 0)
        {
            currentHelpScreen--;
            ShowCurrentScreen();
        }
    }

    private void ShowCurrentScreen()
    {
        for (int i = 0; i < helpScreens.Length; i++)
        {
            helpScreens[i].SetActive(i == currentHelpScreen);
        }

        previousButton.interactable = currentHelpScreen > 0;
        nextButton.interactable = currentHelpScreen < helpScreens.Length - 1;

        bool isSecondLastScreen = currentHelpScreen == helpScreens.Length - 2;
        bool isLastScreen = currentHelpScreen == helpScreens.Length - 1;

        instructionsPlayer.SetActive(!isSecondLastScreen && !isLastScreen);
        instructionsPlatform.SetActive(!isSecondLastScreen && !isLastScreen);

        healthPickup.SetActive(isSecondLastScreen);
        forceMeterPickup.SetActive(isSecondLastScreen);

        generator.SetActive(isLastScreen);
        exitDoor.SetActive(isLastScreen);
        if (isLastScreen)
        {
            anDoor.Play("DoorDemoLoop");
        }
    }

    public void RunHapticFeedback()
    {
        if (HapticFeedback.Instance != null)
        {
            HapticFeedback.Instance.PlayHapticFeedback();
        }
    }

    public void OnMasterChanged(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetVolumeMaster(value);
        }
    }

    public void OnSfxChanged(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetVolumeSFX(value);
        }
    }

    public void OnMusicChanged(float value)
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetVolumeMusic(value);
        }
    }
}
