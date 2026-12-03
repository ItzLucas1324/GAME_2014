using UnityEngine;

public class GeneratorOneScript : MonoBehaviour
{
    [SerializeField] GameObject exitDoor, explosion;
    [SerializeField] private int generatorHealth = 4;
    [SerializeField] string[] lightsaberImpactSounds;
    GameObject explosionInst;
    GameManager gameManager;
    Animator an;
    Canvas canvas;
    [System.NonSerialized] public bool generatorDestroyed = false;

    private void Start()
    {
        an = GetComponent<Animator>();
        canvas = GetComponentInChildren<Canvas>();
        gameManager = FindAnyObjectByType<GameManager>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (generatorDestroyed)
            return;

        if (collision.CompareTag("PlayerAttack"))
        {
            generatorHealth--;

            if (generatorHealth <= 0)
            {
                generatorDestroyed = true;
                gameManager.exitUnlocked = generatorDestroyed;

                canvas.enabled = false;
                explosionInst = Instantiate(explosion, transform.position, Quaternion.identity);
                Animator expAnimator = explosionInst.GetComponent<Animator>();
                float expLength = expAnimator.runtimeAnimatorController.animationClips[0].length;
                Destroy(explosionInst, expLength);
                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlaySound("explodemini");

                an.SetBool("IsDestroyed", generatorDestroyed);
            }
            else
            {
                int index = Random.Range(0, lightsaberImpactSounds.Length);
                if (SoundManager.Instance != null)
                    SoundManager.Instance.PlaySound(lightsaberImpactSounds[index], true);
            }
        }
    }

    public void OpenDoor()
    {
        BoxCollider2D doorCollider = exitDoor.GetComponent<BoxCollider2D>();
        doorCollider.enabled = false;
        FindAnyObjectByType<GameManager>().UnlockExit();
    }
}
