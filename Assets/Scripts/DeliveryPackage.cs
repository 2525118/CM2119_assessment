using UnityEngine;

public class DeliveryPackage : MonoBehaviour
{
    private DeliveryManager deliveryManager;
    void Start()
    {
        deliveryManager = FindFirstObjectByType<DeliveryManager>();
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.CompareTag("Player"))
        {
           Debug.Log("Delivery package  collected!"); 
           deliveryManager.CollectPackage();
           gameObject.SetActive(false);
        }
    }
}
