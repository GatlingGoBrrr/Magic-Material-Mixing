using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.IO;
using UnityEditor;


public class DialogManager : MonoBehaviour
{
    public TextMeshProUGUI Dialog;
    public TextMeshProUGUI Speaker;
    public Sprite character1; 
    public Sprite character2;
    public TextAsset dialogScript;
    private int dialogCount = 0;
    private string[] parsedDialog;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //parse dialog script and run first command to get the scene set up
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

        //TODO set up start module <?> to run first command 
    }

    // Update is called once per frame
    void Update()
    {
        //Scene scene = SceneManager.GetActiveScene();
        //var parsedTa = parseTextAsset(ta);

        // if (parsedDialog == null && dialogScript != null)
        // {
        //     parsedDialog = parseTextAsset(dialogScript);
        // }
        // if(parsedDialog != null)
        // {0
        //     if (parsedDialog.Length == 0 && dialogScript != null)
        //     {
        //         parsedDialog = parseTextAsset(dialogScript);
        //     }
        // }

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
        //Separate command and args in order to be analyzed separately
        string[] parsedLine = line[1..].Split(' ');
        string command = parsedLine[0];
        string[] arg = parsedLine[1..];

        //List of commands
        //TODO  fill in command list
        if(command == "summonSprite")
        {
            //TODO summon sprites left and/or right
            Debug.Log("Command: " + command + " Arg1: " + arg[0] + " Arg2: " + arg[1]);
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

