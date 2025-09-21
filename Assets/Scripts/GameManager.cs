using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public GameObject menu;
    public bool isPaused;

   public bool unpauseBegning;


    private void Awake()
    {
        unpauseBegning = false;

        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
        Time.timeScale = 0f;

        if (instance == null)
        {
            instance = this;
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape) && menu.gameObject.activeSelf == false && unpauseBegning && Teleport.inMap == false)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
            isPaused = true;

            Time.timeScale = 0f;
            menu.SetActive(true);
        }
        else if(Input.GetKeyDown(KeyCode.Escape) && menu.gameObject.activeSelf == true)
        {
            CloseMenu();
        }
    }

    public void CloseMenu()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        isPaused = false;

        Time.timeScale = 1f;
        menu.SetActive(false);
    }

    public void Quit()
    {
        Application.Quit();
    }

    public void UnpauseBegining()
    {
        Debug.Log("Chamado");
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        Time.timeScale = 1f;

        unpauseBegning = true;
    }
}
