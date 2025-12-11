using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
//using UnityEditor.Experimental.GraphView;
using UnityEngine.SceneManagement;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class ObjectToBeCollected : MonoBehaviour
{

    public GameObject baton, sword, apple, meat, gold, redDiamond, yellowDiamond, blueDiamond;
    public Item.ItemType type; 
    public Item item;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        item = new Item(type); GameObject g = new GameObject();
        switch (type)
        {
            case Item.ItemType.BATON: g = baton; break;
            case Item.ItemType.SWORD: g = sword; break;
            case Item.ItemType.APPLE: g = apple; break;
            case Item.ItemType.MEAT: g = meat; break;
            case Item.ItemType.GOLD: g = gold; break;
            case Item.ItemType.RED_DIAMOND: g = redDiamond; break;
            case Item.ItemType.YELLOW_DIAMOND: g = yellowDiamond; break;
            case Item.ItemType.BLUE_DIAMOND: g = blueDiamond; break;
            default:
                break;
        }

        GameObject g1 = Instantiate(g, transform.position, Quaternion.identity); 
        g1.transform.parent = transform;
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
