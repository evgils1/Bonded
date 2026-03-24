using UnityEngine;

public class PlayerItemCollector : MonoBehaviour
{
    private InventoryController inventoryController;
    public AudioSource soundEffect;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        inventoryController = FindObjectOfType<InventoryController>();
    }

    // Update is called once per frame
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Collider triggered");
        if (other.CompareTag("Item"))
        {
            ItemConverter item = other.GetComponent<ItemConverter>();
            Debug.Log($"Item triggered: {item.name}");
            if (item != null)
            {
                //Add to inventory
                bool itemAdded = inventoryController.AddItem(item.itemUIPrefab);

                if (itemAdded)
                {
                    soundEffect.Play();
                    Destroy(other.gameObject);
                }
            }
        }
    }
}
