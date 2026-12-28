using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ElementCombiner : MonoBehaviour
{
    public GameObject newElement;

    private Vector3 GetWorldMousePosition()
    {
        Vector3 worldMousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        worldMousePosition.z = -0.1f;
        return worldMousePosition;
    }


    IEnumerator waitSceneLoad(string scene)
    {
        yield return new WaitForSeconds(2);
        SceneManager.LoadScene(scene);
    }
    
    public void CombineElements(GameObject element1, GameObject element2)
    {
        if((element1.name == "Haroonium" && element2.name == "Declanite") || (element1.name == "Declanite" && element2.name == "Haroonium"))
        {
            Destroy(element1);
            Destroy(element2);
            Instantiate(newElement, GetWorldMousePosition(), transform.rotation);
            
            StartCoroutine(waitSceneLoad("Dialog1_2"));
            //SceneManager.LoadScene("Dialog1_3");
        } else
        {
            SceneManager.LoadScene("ExploreDeath");
        }

        
    }
}