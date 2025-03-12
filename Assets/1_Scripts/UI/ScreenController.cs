using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ScreenController : MonoBehaviour
{
    [SerializeField] private Screen first;
    private Screen[] screens;
    private Stack<GameObject> history = new Stack<GameObject>();
    [Header("Audio")]
    [SerializeField] private AudioClip clickClip;
    private void Awake()
    {
        Application.targetFrameRate = 60;
        Time.timeScale = 1;
        screens = FindObjectsOfType<Screen>(true);
        HideAll();

        if (screens.Length > 0 && first != null) Show(first.name);
    }

    public void Show(string screen)
    {
        GameObject screenToShow = null;
        foreach (var s in screens)
        {
            if (s != null && s.name == screen)
            {
                screenToShow = s.gameObject;
                break;
            }
        }

        if (screenToShow == null) return;
        

        if (history.Count > 0 && history.Peek() != screenToShow) history.Peek().SetActive(false);
        screenToShow.SetActive(true);
        if (history.Count == 0 || history.Peek() != screenToShow) history.Push(screenToShow);
        if(clickClip != null) AudioManager.PlayAudio(clickClip);

    }

    public bool isActive(string name)
    {
        foreach (var s in screens)
        {
            if (s.gameObject.activeSelf && s.name.Equals(name)) return true;
        }
        return false;
    }

    public void ShowOverlay(string screen)
    {
        GameObject screenToShow = null;
        foreach (var s in screens)
        {
            if (s != null && s.name == screen)
            {
                screenToShow = s.gameObject;
                break;
            }
        }

        if (screenToShow == null) return;

        screenToShow.SetActive(true);
        history.Push(screenToShow);

    }

    public void Back()
    {
        if (history.Count <= 1) return;
        
        var currentScreen = history.Pop();
        currentScreen.SetActive(false);

        var previousScreen = history.Peek();
        previousScreen.SetActive(true);
    }

    public void HideAll()
    {
        foreach (var screen in screens)
        {
            if (screen != null) screen.gameObject.SetActive(false);   
        }
        history.Clear();
    }

    public void LoadScene(string name)
    {
        SceneManager.LoadScene(name);
    }
}
