using UnityEngine;
using TMPro;
using System.Collections;
using UnityEngine.UI;
public class PlayerHealth : MonoBehaviour
{
    public int health  = 3;
    public GameObject gameOverText;
    public GameObject restartButton;
    public TMP_Text healthText;
    public Image[] lifeIcons;

    private Vector3 startingPosition;
    private Collider2D playerCollider;
    private SpriteRenderer playerSprite;
     private PlayerMovement playerMovement;
    private bool isRespawning = false;
    private Rigidbody2D playerRb;
    void Start()
    {
        startingPosition =transform.position;
        playerCollider = GetComponent<Collider2D>();
        playerSprite = GetComponent<SpriteRenderer>();
        playerMovement = GetComponent<PlayerMovement>();
        playerRb = GetComponent<Rigidbody2D>();
        restartButton.SetActive(false);
        gameOverText.SetActive(false);
        UpdateHealthDisplay();
    }
    public  void  TakeDamage()
    {
        if(health<= 0 || isRespawning)
        {
           
        return;    
        }
        health--;
        Debug.Log("TAKE DAMAGE CALLED!");
        Debug.Log("Player Health: " + health);
        UpdateHealthDisplay();
        if(health <= 0 )
        {
            health = 0;
            UpdateHealthDisplay();

            Debug.Log("GAME OVER!");
            gameOverText.SetActive(true);
            restartButton.SetActive(true);
            playerMovement.enabled = false;
        }
        else
        {
            StartCoroutine(RespawnPlayer());
           
        }
    }
    private IEnumerator RespawnPlayer()
    {
        playerRb.simulated = false;
        isRespawning=true;
        playerMovement.enabled = false;
      // Avoid collision during respawn
        playerCollider.enabled = false;
        // Return spaceship to start point
        transform.position = startingPosition;
        Debug.Log("Player respawned!");
       float elapsedTime = 0f;
       while(elapsedTime < 1.5f)
        {
            playerSprite.enabled = false;
            yield return new WaitForSeconds(0.15f);
            playerSprite.enabled = true;
            yield return new WaitForSeconds(0.15f);
            elapsedTime += 0.3f;
        }
        playerSprite.enabled =  true;
                yield return new WaitForSeconds(2f);
                playerRb.simulated  = true;
        playerCollider.enabled = true;
        playerMovement.enabled = true;
        isRespawning =  false;
        Debug.Log("Respawn protection ended.");
    }
        private void UpdateHealthDisplay()
    {
        healthText.text = "Health: "  + health;
        for(int i =0; i< lifeIcons.Length; i++)
        {
            lifeIcons[i].enabled= i< health;
        }
    }
    }

