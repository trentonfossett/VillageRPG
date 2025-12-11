using System;
using System.Reflection.Emit;
using System.Xml.Linq;
using Unity.Burst.Intrinsics;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.UIElements;
using static UnityEngine.Rendering.DebugUI;

public class ManageXP : MonoBehaviour
{
    float initialPower, initialAccuracy, initialCommunication, initialXP; 
    float currentPower, currentAccuracy, currentCommunication, currentXP;
    float previousPower, previousAccuracy, previousCommunication, previousXP; 
    GameObject powerSlider, accuracySlider, communicationSlider, initialXPTextUI, gameManager; 
    float deltaPower, deltaAccuracy, deltaCommunication, deltaXP;


    void Start()
    {
        gameManager = GameObject.Find("GameManager");

        initialPower = gameManager.GetComponent<GameManager>().player.power;
        initialAccuracy = gameManager.GetComponent<GameManager>().player.accuracy;
        initialCommunication = gameManager.GetComponent<GameManager>().player.communication;
        initialXP = gameManager.GetComponent<GameManager>().player.XP;

        currentPower = initialPower;
        currentAccuracy = initialAccuracy; 
        currentCommunication = initialCommunication;
        powerSlider = GameObject.Find("powerSlider");
        accuracySlider = GameObject.Find("accuracySlider");
        communicationSlider = GameObject.Find("communicationSlider");
        initialXPTextUI = GameObject.Find("xpGained");
        initialXPTextUI.GetComponent<Text>().text = "" + initialXP;
        powerSlider.GetComponent<UnityEngine.UI.Slider>().minValue = initialPower;
        powerSlider.GetComponent<UnityEngine.UI.Slider>().maxValue = initialPower + initialXP; 
        accuracySlider.GetComponent<UnityEngine.UI.Slider>().minValue = initialAccuracy;
        accuracySlider.GetComponent<UnityEngine.UI.Slider>().maxValue = initialAccuracy + initialXP;
        communicationSlider.GetComponent<UnityEngine.UI.Slider>().minValue = initialCommunication;
        communicationSlider.GetComponent<UnityEngine.UI.Slider>().maxValue = initialCommunication + initialXP;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            gameManager.GetComponent<GameManager>().player.power = (int)currentPower;
            gameManager.GetComponent<GameManager>().player.accuracy = (int)currentAccuracy;
            gameManager.GetComponent<GameManager>().player.communication = (int)currentCommunication;
            gameManager.GetComponent<GameManager>().player.XP = (int)currentXP;
            gameManager.GetComponent<GameManager>().IncreaseStage(1); 
            gameManager.GetComponent<GameManager>().LoadNewScene();
        }
        
    }

    void saveCurrentValues() { 
        previousPower = currentPower;
        previousAccuracy = currentAccuracy;
        previousCommunication = currentCommunication;
    }

    void getNewValues() { 
        currentPower = powerSlider.GetComponent<UnityEngine.UI.Slider>().value; 
        currentAccuracy = accuracySlider.GetComponent<UnityEngine.UI.Slider>().value;
        currentCommunication = communicationSlider.GetComponent<UnityEngine.UI.Slider>().value;
    }


    void calculateDeltas()
    {
        deltaPower = currentPower - initialPower;
        deltaAccuracy = currentAccuracy - initialAccuracy;
        deltaCommunication = currentCommunication - initialCommunication; 
        deltaXP = deltaAccuracy + deltaPower + deltaCommunication; 
        GameObject.Find("xpGained").GetComponent<Text>().text = "" + (int)(initialXP - deltaXP);
    }


    public void SetXP() { 
        string currentXPAsText = initialXPTextUI.GetComponent<Text>().text;
        currentXP =  Int32.Parse(currentXPAsText);
        saveCurrentValues(); getNewValues();     
        if (currentXP == 0)     { 
            if (currentPower > previousPower) 
                currentPower = previousPower;         
            if (currentAccuracy > previousAccuracy)
                currentAccuracy = previousAccuracy; 
            if (currentCommunication > previousCommunication)
                currentCommunication = previousCommunication;     
            powerSlider.GetComponent<UnityEngine.UI.Slider>().value = currentPower;   
            accuracySlider.GetComponent<UnityEngine.UI.Slider>().value = currentAccuracy;  
            communicationSlider.GetComponent<UnityEngine.UI.Slider>().value = currentCommunication; 
        }
        calculateDeltas();
        GameObject.Find("powerLabel").GetComponent<Text>().text = "Power(" + (int)currentPower + ")";
        GameObject.Find("accuracyLabel").GetComponent<Text>().text = "Accuracy(" + (int)currentAccuracy + ")";
        GameObject.Find("communicationLabel").GetComponent<Text>().text = "Communication(" + (int)currentCommunication + ")";
    }

    
}
