//using Mono.Cecil.Cil;
using System;
using Unity.VisualScripting;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
//using static UnityEditor.Progress;
using static UnityEngine.ParticleSystem;
using static UnityEngine.UIElements.UxmlAttributeDescription;
using UnityEngine.SceneManagement;

public class ControlPlayer : MonoBehaviour
{
    GameObject weapon;
    bool weaponIsActive = false;
    public bool shopIsDisplayed;
    GameObject healthUI, skillsUI, shopUI; 
    [Header("Health Settings")][Tooltip("Health value between 0 and 100.")] 
    public int health = 50;
    GameObject objectToPickup; 
    bool itemToPickupNearBy = false;
    GameObject userMessage;
    bool isTalking = false;
    float speed, rotationAroundY;
    Animator anim;
    CharacterController controller;
    AnimatorStateInfo info;

    private void Start()
    {
        weapon = GameObject.Find("playerWeapon").gameObject; weapon.SetActive(false);
        shopUI = GameObject.Find("shopUI");
        shopUI.SetActive(false);
        GameObject.Find("healthBar").GetComponent<ManageBar>().SetValue(health);
        userMessage = GameObject.Find("userMessage");
        userMessage.SetActive(false);
        
        anim = GetComponent<Animator>();
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        if (!shopIsDisplayed)
        {
            if (Input.GetKeyDown(KeyCode.P))
            {
                weaponIsActive = !weaponIsActive;
                if (weaponIsActive)
                    anim.SetTrigger("useWeapon");
                else
                    anim.SetTrigger("putWeaponBack");

            }
            if (info.IsName("UseWeapon"))
            {
                if (info.normalizedTime % 1.0 >= .50)
                {
                    weapon.SetActive(true);
                }
            }

            //if (Input.GetKeyDown(KeyCode.B)) 
            // GameObject.Find("shopSystem").GetComponent<ShopSystem>().Init();

            if (isTalking)
            {
                return;
            }

            if (itemToPickupNearBy)
            {

                if (Input.GetKeyDown(KeyCode.Y))
                {

                    PickUpObject1();
                }

                if (Input.GetKeyDown(KeyCode.N))
                {
                    GameObject.Find("userMessageText").GetComponent<Text>().text = "";
                    userMessage.SetActive(false);
                }
            }

            info = anim.GetCurrentAnimatorStateInfo(0);



            speed = Input.GetAxis("Vertical");
            rotationAroundY = Input.GetAxis("Horizontal");

            anim.SetFloat("speed", speed);

            gameObject.transform.Rotate(0, rotationAroundY, 0);

            if (speed > 0)
            {
                controller.Move(transform.forward * speed * 5.0f * Time.deltaTime);
            }

            if (info.IsName("PutWeaponBack"))
            {
                
                if (info.normalizedTime % 1.0 >= .80)
                {
                    weapon.SetActive(false);
                    
                }
                else
                    weapon.SetActive(true);
                    
            }

            if (Input.GetButtonDown("Fire1"))
            {
                if (weaponIsActive)
                    anim.SetTrigger("attackWithWeapon");
            }

        }
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.gameObject.name == "Diana" && !isTalking)
        {
            hit.collider.gameObject.GetComponent<DialogSystem>().startDialogue();
            isTalking = true;
            anim.SetFloat("speed", 0);
            hit.collider.isTrigger = true;
            hit.collider.gameObject.GetComponent<BoxCollider>().size = new Vector3(2, 1, 2);

        }
    }

    public void EndTalking()
    {
        isTalking = false;
    }

    private void OnTriggerEnter(Collider other) { 
        if (other.tag == "itemToBeCollected") { objectToPickup = other.gameObject;
            itemToPickupNearBy = true;
             //PickUpObject1();
            PickUpObject2();
        }
        if (other.gameObject.name == "shop") { 
            shopIsDisplayed = true; anim.SetFloat("speed", 0);
            displayShopUI();
            GameObject.Find("shopSystem").GetComponent<ShopSystem>().Init(); 
        }
    }

    void PickUpObject1() { 
        if (GetComponent<InventorySystem>().UpdateItem(objectToPickup.GetComponent<ObjectToBeCollected>().type, 1)) {
            Destroy(objectToPickup); 
            itemToPickupNearBy = false;
            GameObject.Find("userMessageText").GetComponent<Text>().text = ""; 
            userMessage.SetActive(false);
            GameObject.Find("GameManager").GetComponent<QuestSystem>().Notify(QuestSystem.possibleActions.acquire_a, objectToPickup.GetComponent<ObjectToBeCollected>().item.name);
        }
        else { 
            string message = "You can't pickup this item as you have reached your max for this item"; 
            GameObject.Find("userMessageText").GetComponent<Text>().text = message;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        itemToPickupNearBy = false;
        if (userMessage.activeSelf) { 
            GameObject.Find("userMessageText").GetComponent<Text>().text = "";
            userMessage.SetActive(false); 
        }
    }

    void PickUpObject2()
    {
        string article = objectToPickup.GetComponent<ObjectToBeCollected>().item.article;
        string message = "You just found " + article + "" + objectToPickup.GetComponent<ObjectToBeCollected>().item.name + "\n Collect?(y/n)";
        userMessage.SetActive(true); 
        GameObject.Find("userMessageText").GetComponent<Text>().text = message;
    }

    public void IncreaseHealth(int amount)
    {
        health += amount;
        if (health > 100) 
            health = 100; 
        print("Health:" + health);

        GameObject.Find("healthBar").GetComponent<ManageBar>().SetValue(health);

    }

    public void displayShopUI()
    {
        shopUI.SetActive(true);
    }

    public void DecreaseHealth(int amount) { 
        health -= amount;
        if (health <= 0) { 
            health = 50; 
            SceneManager.LoadScene(SceneManager.GetActiveScene().name); 
        }
        GameObject.Find("healthBar").GetComponent<ManageBar>().SetValue(health);
    }
}
