using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using System;
using System.IO;


public class DialogManager : MonoBehaviour
{
    private string s;
    public TextMeshProUGUI Dialog;
    private TextAsset ta;
    private int dialogCount = 0;
    private string[] parsedTa;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    // Dialog.text =

    string[] parseTextAsset(TextAsset ta)
    {
        return ta.ToString().Split('\n');
    }

    void Start()
    {
        //var dialogs = Resources.LoadAll("dialogs");
        Scene scene = SceneManager.GetActiveScene();
        Dialog.text = "Scene name: " + scene.name;
        //Debug.Log(Application.dataPath + "\\Resourcesdialogs/dialog");
        //Debug.Log(dialogs);
        //Debug.Log(Resources.Load("dialogs/dialog"));

        if (scene.name == "Dialog1_1")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog");
            Dialog.text = "--You enter your uncle's garage.--";
           // Debug.Log("Scene condition checked");
           // if(ta != null)
           // {
           //     Debug.Log(ta.text);
           // }
           // if (parsedTa != null)
           // {
           //     Debug.Log(parsedTa[0]);
           // }
        }
        else if (scene.name == "Dialog1_2")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog1_2");
            Dialog.text = "Oh, it looks like I made Harlanite!";
        }
        else if (scene.name == "Dialog1_3")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog1_3");
            Dialog.text = "--You successfully concoct Harlanite.--";
        }
        else if (scene.name == "Dialog2_1")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog2_1");
            Dialog.text = "--The garage door opens again.--";
        }
        else if (scene.name == "Dialog2_2")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog2_2");
            Dialog.text = "--You made some Decstone.--";
        }
        else if (scene.name == "Dialog3_1")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog3_1");
            Dialog.text = "--Yet again, the garage door opens.--";
        }
        else if (scene.name == "Dialog3_2")
        {
            ta = Resources.Load<TextAsset>("dialogs/dialog3_2");
            Dialog.text = "--You demonstrate the creation of Joylerian to Jack.--";
        }

    }

    // Update is called once per frame
    // "C:\Users\Joy\Documents\GitHub\Magic-Material-Mixing\MagicalMaterialMixing\Assets\Scripts\dialog"
    void Update()
    {
        Scene scene = SceneManager.GetActiveScene();
        //var parsedTa = parseTextAsset(ta);

        if (parsedTa == null && ta != null)
        {
            parsedTa = parseTextAsset(ta);
        }
        if(parsedTa != null)
        {
            if (parsedTa.Length == 0 && ta != null)
            {
                parsedTa = parseTextAsset(ta);
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            //Debug.Log("Click");
            
            if(parsedTa != null)
            {
                if ((dialogCount+1) < parsedTa.Length)
                {
                    Dialog.text = parsedTa[dialogCount];
                    dialogCount++;
                }
                else
                {
                    parsedTa = null;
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

}
