using UnityEngine;

public class ManageShopItems : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void IncreaseQuantity() {
        print("Just Clicked"); 
        transform.parent.GetComponent<ShopItem>().IncreaseQuantity();
    }
    public void DecreaseQuantity() { 
        transform.parent.GetComponent<ShopItem>().DecreaseQuantity();
    }
}
