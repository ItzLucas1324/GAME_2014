using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] GameObject gameUI, gameOverParent, levelCompleteParent, pauseMenuUI, fadeEffect;
    [SerializeField] Transform victoryPoint, exitDoor;
    [SerializeField] Collider2D enemyZone;
    [SerializeField] TMP_Text scoreText, loseScoreText;
    [SerializeField] float victoryTriggerDistance = 0.5f, victoryPauseTime, victoryAnimTime = 1.5f;
    PlayerController player;
    GeneratorOneScript generator;
    WinSequence winSequence;
    [System.NonSerialized] public bool exitUnlocked = false;
    private bool victoryStarted = false, isPaused = false;
    Scene currentScene;

    void Start()
    {
        fadeEffect.SetActive(false);
        player = FindAnyObjectByType<PlayerController>();
        generator = FindAnyObjectByType<GeneratorOneScript>();
        winSequence = FindAnyObjectByType<WinSequence>();
        currentScene = SceneManager.GetActiveScene();
        PlayMusic();
    }

    void Update()
    {
        if (exitUnlocked && !victoryStarted && !player.isDead)
        {
            float distance = Mathf.Abs(player.transform.position.x - victoryPoint.position.x);

            if (distance <= victoryTriggerDistance && !EnemiesRemaining())
            {
                generator.OpenDoor();
                victoryStarted = true;
                StartCoroutine(VictorySequence());
            }
        }

        EnemiesRemaining();
    }

    private void PlayMusic()
    {
        if (SoundManager.Instance != null)
        {
            switch (currentScene.name)
            {
                case "Level1":
                    SoundManager.Instance.PlayMusic("Star Wars Ingamebattle01");
                    break;
                case "Level2":
                    SoundManager.Instance.PlayMusic("Star Wars Elevbattle01");
                    break;
                case "Level3":
                    SoundManager.Instance.PlayMusic("Star Wars Bridgebattle01");
                    break;
            }
        }
    }

    public void UnlockExit()
    {
        exitUnlocked = true;
    }

    private IEnumerator VictorySequence()
    {
        player.LockControls();
        yield return new WaitForSeconds(victoryPauseTime);

        exitDoor.GetComponent<Animator>().Play("ExitDoorOpen");
        if (SoundManager.Instance != null)
            SoundManager.Instance.PlaySound("blast-door");

        yield return new WaitForSeconds(0.6f);
        player.PlayerVictory();
        yield return new WaitForSeconds(victoryAnimTime);

        float direct = Mathf.Sign(exitDoor.position.x - player.transform.position.x);
        player.AutoRun(direct);

        while ((exitDoor.position.x - player.transform.position.x) * direct > 0)
        {
            yield return null;
        }

        player.gameObject.SetActive(false);
        yield return new WaitForSeconds(0.5f);
        LevelComplete();
    }

    public bool EnemiesRemaining()
    {
        List<Collider2D> results = new List<Collider2D>();
        ContactFilter2D filter = new ContactFilter2D();
        filter.useTriggers = false;

        enemyZone.Overlap(filter, results);

        foreach (Collider2D col in results)
        {
            if (col.CompareTag("Enemy"))
            {
                return true;
            }
        }

        return false; 
    }

    private void LevelComplete()
    {
        fadeEffect.SetActive(true);

        if (SoundManager.Instance != null)
            SoundManager.Instance.PlayMusic("Star Wars the Clone Wars", false);

        gameUI.SetActive(false);
        scoreText.text = "Final Score: " + player.score;
        levelCompleteParent.SetActive(true);
        StartCoroutine(winSequence.EndSequence());
    }

    public void PauseGame()
    {
        isPaused = !isPaused;

        Time.timeScale = 1;

        if (isPaused)
        {
            Time.timeScale = 0;

            if (SoundManager.Instance != null)
                SoundManager.Instance.PlaySound("r2_pause");
        }

        gameUI.SetActive(!isPaused);
        pauseMenuUI.SetActive(isPaused);
    }

    public void GameOver()
    {
        gameUI.SetActive(false);
        loseScoreText.text = "Final Score: " + player.score;
        gameOverParent.SetActive(true);
    }

    public void RestartLevel()
    {
        SceneManager.LoadScene(currentScene.name);
    }

    public void LoadNextLevel()
    {
        SceneManager.LoadScene(currentScene.buildIndex + 1);
    }

    public void BackToMainMenu()
    {
        if (Time.timeScale == 0)
            Time.timeScale = 1;
        
        SceneManager.LoadScene("MainMenuScene");
    }

    public void RunHapticFeedback()
    {
        if (HapticFeedback.Instance != null)
        {
            HapticFeedback.Instance.PlayHapticFeedback();
        }
    }
}
