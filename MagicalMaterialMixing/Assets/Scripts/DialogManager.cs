using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.IO;
using UnityEditor;


public class DialogManager : MonoBehaviour
{
    private string s;
    public TextMeshProUGUI Dialog;
    public Sprite character1; 
    public Sprite character2;
    public TextAsset dialogScript;
    private int dialogCount = 0;
    private string[] parsedDialog;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //parse dialog script and run first command
        parsedDialog = parseTextAsset(dialogScript);

        //TODO run first command 
    }

    // Update is called once per frame
    void Update()
    {
        Scene scene = SceneManager.GetActiveScene();
        //var parsedTa = parseTextAsset(ta);

        if (parsedDialog == null && dialogScript != null)
        {
            parsedDialog = parseTextAsset(dialogScript);
        }
        if(parsedDialog != null)
        {
            if (parsedDialog.Length == 0 && dialogScript != null)
            {
                parsedDialog = parseTextAsset(dialogScript);
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            //Debug.Log("Click");
            
            if(parsedDialog != null)
            {
                if ((dialogCount+1) < parsedDialog.Length)
                {
                    Dialog.text = parsedDialog[dialogCount];
                    dialogCount++;
                }
                else
                {
                    parsedDialog = null;
                    if (scene.name == "Dialog1_1")
                    {
                        SceneManager.LoadScene("ExploreScene");
                    }
                    else if (scene.name == "Dialog1_2")
                    {
                        SceneManager.LoadScene("TestScene");
                    }

                }
            }
            
        }
    }

    //split dialog script by line
    string[] parseTextAsset(TextAsset ta)
    {
        return ta.ToString().Split('\n');
    }

    void runCommand (string line)
    {
        //Separate command and args
        string[] parsedLine = line[1..].Split(' ');
        string command = parsedLine[0];
        string[] arg = parsedLine[1..];

        //List of commands
        //TODO  fill list of commands
        if(command == "summonSprite")
        {
            
        }

        if(command == "speak")
        {
            
        }

        if(command == "loadScene")
        {
            
        }
    }

}
