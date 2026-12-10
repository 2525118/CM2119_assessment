using UnityEngine;

public class StartMenu :MonoBehaviour
{
    void Start()
    {
        Time.timeScale = 0f;
    }
    public void BeginGame()
    {
        Time.timeScale = 1f;
        gameObject.SetActive(false);
    }
}
