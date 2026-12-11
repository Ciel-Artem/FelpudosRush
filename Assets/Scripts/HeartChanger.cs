
using UnityEngine;

public class HeartChanger : MonoBehaviour
{
    public GameManagerScript gameManager; 

    public GameObject brokenHearts;
    public GameObject normalHearts;

    public float victoryDelay = 3f;

    private bool changed = false;

    private void Start()
    {
        brokenHearts.SetActive(true);
        normalHearts.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && !changed)
        {
            brokenHearts.SetActive(false);
            normalHearts.SetActive(true);

            changed = true;

            Invoke(nameof(CallVictory), victoryDelay);

        }
    }

    private void CallVictory()
    {
        gameManager.GameWin();
        Time.timeScale = 0f;
    }

}
