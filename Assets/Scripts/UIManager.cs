using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    public GameObject watch1;
    public GameObject watch2;
    public GameObject watch3;

    public GameObject watchwindow;
    public GameObject watchwindow2;
    public GameObject watchwindow3;

    public Button watch1B;
    public Button watch2B;
    public Button watch3B;

    private void Awake() 
    {
        
        watch1B?.onClick.AddListener(() =>
        {
            ActivateScreen(watch1, watchwindow);
        });

        watch2B?.onClick.AddListener(() =>
        {
            ActivateScreen(watch2, watchwindow2);
        });

        watch3B?.onClick.AddListener(() =>
        {
            ActivateScreen(watch3, watchwindow3);
        });
    }

    private void ActivateScreen(GameObject watchToActivate, GameObject watchWindow)
    {
     
        GameObject[] allWatches = new GameObject[] { watch1, watch2, watch3 };
        GameObject[] allWatchWindows = new GameObject[] { watchwindow, watchwindow2, watchwindow3 };

        foreach (GameObject go in allWatches)
        {
            go?.SetActive(false);
        }

        foreach (GameObject go in allWatchWindows)
        {
            go?.SetActive(false);
        }

        watchToActivate?.SetActive(true);
        watchWindow?.SetActive(true);
    }
}