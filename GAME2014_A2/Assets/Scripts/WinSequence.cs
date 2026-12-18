using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class WinSequence : MonoBehaviour
{
    [SerializeField] Image starBackground;
    [SerializeField] TMP_Text levelCompleteText, scoreText;
    [SerializeField] Button[] victoryMenuButtons;
    [SerializeField] private float starBGfade = 5.0f, textFadeRate = 5.0f, textExposedDuration = 2.0f;

    void Start()
    {
        SetAlphaToZero(starBackground);
        SetAlphaToZero(levelCompleteText);
        SetAlphaToZero(scoreText);

        foreach (Button button in victoryMenuButtons)
        {
            CanvasGroup group = button.GetComponent<CanvasGroup>();
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;
        }
    }

    public IEnumerator EndSequence()
    {
        yield return new WaitForSeconds(1.5f);

        StartCoroutine(FadeAlphaToOne(starBackground, starBGfade));

        yield return new WaitForSeconds(2.5f);

        yield return StartCoroutine(FadeText(levelCompleteText, textFadeRate, textExposedDuration));
        yield return StartCoroutine(FadeText(scoreText, textFadeRate, textExposedDuration));

        foreach (Button button in victoryMenuButtons)
        {
            CanvasGroup group = button.GetComponent<CanvasGroup>();
            StartCoroutine(FadeInGroup(group, textFadeRate));
        }

    }

    private void SetAlphaToZero(Graphic graphic)
    {
        Color color = graphic.color;
        color.a = 0f;
        graphic.color = color;
    }

    private IEnumerator FadeAlphaToOne(Graphic graphic, float fadeRate)
    {
        Color color = graphic.color;

        while (color.a < 1.0f)
        {
            color.a = Mathf.MoveTowards(color.a, 1.0f, Time.deltaTime / fadeRate);
            graphic.color = color;
            yield return null;
        }
    }

    private IEnumerator FadeText(Graphic graphic, float fadeRate, float duration)
    {
        Color color = graphic.color;

        while (color.a < 1.0f)
        {
            color.a = Mathf.MoveTowards(color.a, 1.0f, Time.deltaTime / fadeRate);
            graphic.color = color;
            yield return null;
        }

        yield return new WaitForSeconds(duration);

        while (color.a > 0f)
        {
            color.a = Mathf.MoveTowards(color.a, 0f, Time.deltaTime / fadeRate);
            graphic.color = color;
            yield return null;
        }
    }

    // For buttons
    private IEnumerator FadeInGroup(CanvasGroup group, float fadeTime)
    {
        while (group.alpha < 1f)
        {
            group.alpha = Mathf.MoveTowards(group.alpha, 1f, Time.deltaTime / fadeTime);
            yield return null;
        }

        group.interactable = true;
        group.blocksRaycasts = true;
    }
}
