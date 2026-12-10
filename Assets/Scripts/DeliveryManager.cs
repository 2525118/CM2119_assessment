using UnityEngine;
using TMPro;

public class DeliveryManager  : MonoBehaviour
{
    public GameObject deliveryPackage;
    public TMP_Text scoreText;
    public GameObject winText;
    public GameObject deliveryCompletePanel;
    public TMP_Text finalScoreText;
    public Transform deliveryStation;
    public  int score = 0;
    private bool hasPackage  = false;
    private void Start()
    {
        deliveryCompletePanel.SetActive(false);
        UpdateScoreDisplay();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player") && hasPackage)
        {
            score += 10;
            Debug.Log("Package Delivered! Score: " + score);
            hasPackage = false;
                UpdateScoreDisplay();
                if(score >= 50)
            {
                deliveryCompletePanel.SetActive(true);
            
                Time.timeScale = 0f;
                return;
            }
            SpawnPackage();
            
        
        }
    }
    public void CollectPackage()
    {
        hasPackage = true;
    }
    private void SpawnPackage()
    {
        for (int attempt=0; attempt < 20; attempt++)
        {
            Vector2 randomPosition = new Vector2( 
                Random.Range(-6f,6f),
         Random.Range(-2f,4f)
          );
          if(Vector2.Distance(randomPosition, transform.position) < 2f)
          continue;
         GameObject player = GameObject.FindGameObjectWithTag("Player");
         if(player  != null && Vector2.Distance(randomPosition, player.transform.position) < 2f)
         continue;

          if(deliveryStation != null && Vector2.Distance(randomPosition, deliveryStation.position)< 2f)
          continue;

          Collider2D[] nearbyObjects = Physics2D.OverlapCircleAll(randomPosition, 1f);
          bool blocked = false;
          foreach(Collider2D nearby in nearbyObjects)
            {
                if(nearby.GetComponent<AsteroidMovement>() != null)
                {
                    blocked= true;
                    break;
                }
            }
            if(!blocked)
            {
                deliveryPackage.transform.position = randomPosition;
                deliveryPackage.SetActive(true);
                Debug.Log("New package spawned!");
                return;
            }
        }
       Debug.LogWarning("No safe package position found. using fallback position");

        deliveryPackage.transform.position = new Vector3(0, 3, 0f);

        deliveryPackage.SetActive(true);
       
    }
    private void UpdateScoreDisplay()
    {
        scoreText.text = "Score: " + score;
    }
}
