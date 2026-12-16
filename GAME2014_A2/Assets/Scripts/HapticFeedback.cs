using UnityEngine;
using Solo.MOST_IN_ONE;

public class HapticFeedback : MonoBehaviour
{
    private bool isHapticsEnabled = true;
    public static HapticFeedback Instance;
    private int savedHapticsInt;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        Initialize();
    }

    private void Initialize()
    {
        savedHapticsInt = PlayerPrefs.GetInt("Haptics");

        LoadHapticFeedback();
    }

    public void LoadHapticFeedback()
    {
        if (savedHapticsInt == 1)
        {
            isHapticsEnabled = true;
        }
        else
        {
            isHapticsEnabled = false;
        }
    }

    public void SaveHapticFeedback()
    {
        isHapticsEnabled = !isHapticsEnabled;

        if (isHapticsEnabled)
        {
            PlayerPrefs.SetInt("Haptics", 1);
        }
        else
        {
            PlayerPrefs.SetInt("Haptics", 0);
        }

        PlayerPrefs.Save();
    }

    public void PlayHapticFeedback()
    {
        if (!isHapticsEnabled) return;

        MOST_HapticFeedback.Generate(MOST_HapticFeedback.HapticTypes.LightImpact);
    }
}
