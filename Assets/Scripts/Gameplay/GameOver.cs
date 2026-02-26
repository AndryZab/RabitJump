using UnityEngine;

public class GameOver : MonoBehaviour
{
    [SerializeField] private GameObject panelGameOver;
    private bool isDead = false;
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player") && !isDead)
        {
            panelGameOver.SetActive(true);
            Time.timeScale = 0f;
            isDead = true;
            EventManager.EventRabbitPlayerDead();
        }
    }
  
}
