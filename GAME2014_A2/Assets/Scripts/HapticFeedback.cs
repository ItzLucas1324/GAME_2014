using UnityEngine;
using Solo.MOST_IN_ONE;

public class HapticFeedback : MonoBehaviour
{
    public bool isHapticsEnabled { get; private set; } = true;
    public static HapticFeedback Instance;

    private void Awake()
    {
        if (Instance != null)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        isHapticsEnabled = PlayerPrefs.GetInt("Haptics", 1) == 1;
    }

    public void SetHapticsEnabled(bool enabled)
    {
        isHapticsEnabled = enabled;

        if (enabled)
        {
            PlayerPrefs.SetInt("Haptics", 1);
        }
        else
        {
            PlayerPrefs.SetInt("Haptics", 0);
        }

        Debug.Log("Haptic Feedback set to " + isHapticsEnabled);

        PlayerPrefs.Save();
    }

    public void PlayHapticFeedback()
    {
        if (!isHapticsEnabled) return;

        Debug.Log("Playing haptic feedback");

        MOST_HapticFeedback.Generate(MOST_HapticFeedback.HapticTypes.LightImpact);
    }
}
