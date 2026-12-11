using UnityEngine;

public class DerrotaTrigger : MonoBehaviour
{

    public GameManagerScript gameManager; 
  
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            gameManager.gameOver();
            Time.timeScale = 0f;
        }
    }
}
