using System.Xml;
using Unity.VisualScripting;
//using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UI;

public class DialogSystem : MonoBehaviour
{
    GameObject dialogueBox, dialoguePanel;
    bool dialogueIsActive = false;
    string nameOfCharacter; 
    Dialog[] dialogues; 
    int nbDialogues;
    int currentDialogueIndex = 0;
    bool waitingForUserInput = false;

    private void Start()
    {
        dialogueBox = GameObject.Find("dialogueBox"); 
        dialoguePanel = GameObject.Find("dialoguePanel");
        GameObject.Find("dialogueImage").GetComponent<RawImage>().texture = Resources.Load<Texture2D>(gameObject.name) as Texture2D; 
        dialoguePanel.SetActive(false);

        //startDialogue();
        nameOfCharacter = gameObject.name;
        nbDialogues = calculateNbDialogues();

        dialogues = new Dialog[nbDialogues];

        loadDialogue(); 
        nbDialogues = calculateNbDialogues(); 
        /*for (int i = 0; i < nbDialogues; i++)
        {
            print("Message: " + dialogues[i].message);
            print("- Answer A: " + dialogues[i].response[0]);
            print("- Answer B: " + dialogues[i].response[1]);
        } */

        }

    public void loadDialogue() {

        TextAsset textAsset = (TextAsset)Resources.Load("dialogues"); 
        XmlDocument doc = new XmlDocument();
        doc.LoadXml(textAsset.text); 
        int dialogueIndex = 0;

        foreach (XmlNode character in doc.SelectNodes("dialogues/character")) { 
            if (character.Attributes.GetNamedItem("name").Value == nameOfCharacter) { 
                dialogueIndex = 0;
                foreach (XmlNode dialogueFromXML in doc.SelectNodes("dialogues/character/dialogue"))
                {
                    dialogues[dialogueIndex] = new Dialog();
                    dialogues[dialogueIndex].message = dialogueFromXML.Attributes.GetNamedItem("content").Value;
                    int choiceIndex = 0;
                    dialogues[dialogueIndex].response = new string[2];
                    dialogues[dialogueIndex].targetForResponse = new int[2];
                    foreach (XmlNode choice in dialogueFromXML)
                    {
                        dialogues[dialogueIndex].response[choiceIndex] = choice.Attributes.GetNamedItem("content").Value; 
                        dialogues[dialogueIndex].targetForResponse[choiceIndex] = int.Parse(choice.Attributes.GetNamedItem("target").Value);
                        choiceIndex++;
                    }
                    dialogueIndex++;
                }
            } 
        }
    }

    public int calculateNbDialogues()
    {
        TextAsset textAsset = (TextAsset)Resources.Load("dialogues");
        XmlDocument doc = new XmlDocument(); doc.LoadXml(textAsset.text);
        doc.LoadXml(textAsset.text); int dialogueIndex = 0; foreach (XmlNode character in doc.SelectNodes("dialogues/character"))
        {
            if (character.Attributes.GetNamedItem("name").Value == nameOfCharacter)
            {
                foreach (XmlNode dialogueFromXML in doc.SelectNodes("dialogues/character/dialogue"))
                {
                    dialogueIndex++;
                }
            }
        }
        return dialogueIndex;
    }

    private void Update()
    {
        if(dialogueIsActive)
        {
            if(!waitingForUserInput)
            {
                dialoguePanel.SetActive(true);
                if (currentDialogueIndex != -1)
                {
                    displayDialogue2();
                }
                else { 
                    dialogueIsActive = false;
                    dialoguePanel.SetActive(false);
                    waitingForUserInput = false;
                    GameObject.Find("Player").GetComponent<ControlPlayer>().EndTalking();
                    currentDialogueIndex = 0;
                    GameObject.Find("GameManager").GetComponent<QuestSystem>().Notify(QuestSystem.possibleActions.talk_to, nameOfCharacter);
                }
                waitingForUserInput = true;
            }
            else
            {
                if (Input.GetKeyDown(KeyCode.A))
                {
                    currentDialogueIndex = dialogues[currentDialogueIndex].targetForResponse[0];
                    waitingForUserInput = false;
                }
                else if (Input.GetKeyDown(KeyCode.B))
                {
                    currentDialogueIndex = dialogues[currentDialogueIndex].targetForResponse[1]; waitingForUserInput = false;
                    waitingForUserInput = false;
                }
            }
        }
    }

    public void displayDialogue1()
    {
        print(dialogues[currentDialogueIndex].message);
        print("[A]> " + dialogues[currentDialogueIndex].response[0]); 
        print("[B]> " + dialogues[currentDialogueIndex].response[1]);
    }

    public void startDialogue() { 
        waitingForUserInput = false; 
        dialogueIsActive = true; 
    }

    public void displayDialogue2()
    {
        string textToDisplay = "[" + gameObject.name + "] " + " " + dialogues[currentDialogueIndex].message + "\n[A]> " + dialogues[currentDialogueIndex].response[0] + "\n[B]> " + dialogues[currentDialogueIndex].response[1];
        GameObject.Find("dialogueBox").GetComponent<Text>().text = textToDisplay;
    }


}
