using UnityEngine;
using UnityEngine.XR;

public class Bat : MonoBehaviour
{
    public BasePlayer player;
    public ParticleSystem bonk;
    public string enemyTag = "Enemy";


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (player.isHit &&  collision.CompareTag(enemyTag)) //&& player.isHit
        {
            player.isHit = false;
            bonk.Play();
            GameManager.Instance.AddScore();
            // Try to get the Rigidbody2D on the enemy
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                collision.gameObject.SetActive(false);
                // Set its gravity scale
                rb.gravityScale = 2f;
                Debug.Log($"Enemy gravity set to {rb.gravityScale}");
            }
           /* Collider2D enemyCollider = collision.GetComponent<Collider2D>();
            if (enemyCollider != null)
            {
             //   enemyCollider.enabled = false;
                Debug.Log("Enemy collider has been deactivated.");
            }*/
           
        }
    }
}
