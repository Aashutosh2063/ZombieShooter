using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    public GameObject gameOverScreen;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name.Contains("Zombie"))
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player Died!");

        if (gameOverScreen != null)
        {
            gameOverScreen.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        
        Destroy(gameObject);
    }
}