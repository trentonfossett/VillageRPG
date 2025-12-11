using UnityEngine;
using static Unity.Burst.Intrinsics.X86;

public class LocationToReach : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other) { 
        if (other.name == "Player") {
            GameObject.Find("GameManager").GetComponent<QuestSystem>().Notify(QuestSystem.possibleActions.enter_place_called, gameObject.name);
        } 
    }
}
