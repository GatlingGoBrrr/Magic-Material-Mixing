using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.IO;
using UnityEditor;
using System.Collections.Generic;


public class DialogManager : MonoBehaviour
{
    public TextMeshProUGUI Dialog;
    public TextMeshProUGUI Speaker;
    public List<GameObject> characters;
    public Transform canvas;
    public TextAsset dialogScript;
    private int dialogCount = 0;
    private string[] parsedDialog;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //parse dialog script and run first commands to get the scene set up
        parsedDialog = parseTextAsset(dialogScript);

        foreach (string line in parsedDialog[dialogCount..])
        {
            if(line[0] == '!')
            {
                runCommand(line);
            }
            else
            {
                readLine(line);
                break;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        //iterates through dialogue script line as either command or dialog when mouse is clicked to progress through dialog
        if (Input.GetMouseButtonDown(0))
        {

            string line = parsedDialog[dialogCount];

            if(line[0] == '!')
            {
                foreach (string dialogLine in parsedDialog[dialogCount..])
                {
                    if(dialogLine[0] == '!')
                    {
                        runCommand(dialogLine);
                    }
                    else
                    {
                        readLine(dialogLine);
                        break;
                    }
                }
            }
            else
            {
                readLine(line);
            }
        }
    }

    //split dialog script by line so it can be iterated one by one
    string[] parseTextAsset(TextAsset ta)
    {
        return ta.ToString().Split('\n');
    }

    //executes given command to further progress dialog
    void runCommand (string line)
    {
        //Separate command and args and trim in order to be analyzed separately
        string[] parsedLine = line[1..].Split(' ');
        string command = parsedLine[0];
        string[] arg = parsedLine[1..];
        for(int i = 0; i < arg.Length; i++)
        {
            arg[i] = arg[i].Trim();
        }

        //List of commands
        //TODO  fill in command list
        if(command == "summonSprite")
        {
            //instantiate character and set anchor according to left or right to correctly position character on screen
            Debug.Log("Command: " + command + " Arg1: " + arg[0] + " Arg2: " + arg[1]);
            GameObject character = characters.Find(character => character.name == arg[0]);
            character = Instantiate<GameObject>(character, parent: canvas);
            character.SetActive(true);
            character.transform.SetSiblingIndex(1);
            RectTransform characterRectTransform = character.GetComponent<RectTransform>();

            if(arg[1] == "right")
            {
                characterRectTransform.anchorMin = new Vector2(1f, 0f);
                characterRectTransform.anchorMax = new Vector2(1f, 0f);
                characterRectTransform.pivot = new Vector2(1f, 0f);
                characterRectTransform.anchoredPosition = new Vector2(-100f, 100f);   
            }
            if(arg[1] == "left")
            {
                characterRectTransform.anchorMin = new Vector2(0f, 0f);
                characterRectTransform.anchorMax = new Vector2(0f, 0f);
                characterRectTransform.pivot = new Vector2(0f, 0f);
                characterRectTransform.anchoredPosition = new Vector2(100f, 100f);    
            }
        }

        if(command == "deleteSprite")
        {
            Destroy(canvas.Find(arg[0] + "(Clone)").gameObject);
        }

        if(command == "speak")
        {
            //TODO highlight characters
            Debug.Log("Command: " + command + " Arg1: " + arg[0]);
            Speaker.text = arg[0];
        }

        if(command == "loadScene")
        {
            //Debug.Log("Command: " + command + " Arg1: " + arg[0]);
            SceneManager.LoadScene(arg[0]);
        }

        dialogCount++;
    }

    //displays dialogue line
    void readLine(string line)
    {
        Dialog.text = line;
        dialogCount++;
    }
}

