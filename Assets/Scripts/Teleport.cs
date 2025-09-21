using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Teleport : MonoBehaviour
{
    public Vector3 teleportPosition;
    public GameObject player;
    public GameObject playerOrientation;
    public GameObject mapa;

    public static bool inMap;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.M) && mapa.activeSelf == false && !GameManager.instance.isPaused && GameManager.instance.unpauseBegning)
        {
            mapa.SetActive(true);

            Time.timeScale = 0f;

            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;

            inMap = true;
        }
        else if (Input.GetKeyDown(KeyCode.M) && mapa.activeSelf == true)
        {
            mapa.SetActive(false);

            Time.timeScale = 1f;

            Cursor.visible = false;
            Cursor.lockState = CursorLockMode.Locked;

            inMap = false;
        }
    }

    public void TeleportTo(Vector3 newPosition, float newRotationY, string musicToPlay)
    {
        Rigidbody rb = player.GetComponent<Rigidbody>();

        // zera velocidades antes do teleporte
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        // move o player com física (melhor que só transform.position)
        rb.MovePosition(newPosition);

        // aplica rotação
        Vector3 newRotation = playerOrientation.transform.eulerAngles;
        playerOrientation.GetComponent<PlayerCamera>().yCameraRotation = newRotationY;
        newRotation.y = newRotationY;
        playerOrientation.transform.eulerAngles = newRotation;

        // volta o jogo ao normal
        Time.timeScale = 1f;

        if (musicToPlay != "")
        {
            AudioManager.instance.ChangeMusic(musicToPlay);
        }
        else
        {
            AudioManager.instance.StopMusic();
        }

        // fecha o mapa corretamente
        mapa.SetActive(false);

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;

        inMap = false;
    }

    public void Sala1()
    {
        TeleportTo(new Vector3(0f, 10.8674927f, -31.3500004f), 0, "Gwyra Mi");
    }

    public void Sala2()
    {
        TeleportTo(new Vector3(-31.3500004f, 10.8674927f, 0f), 90, "Passarinhos");
    }

    public void Sala3()
    {
        TeleportTo(new Vector3(0f, 10.8674927f, 31.3500004f), 180, "Quanta");
    }

    public void Sala4()
    {
        TeleportTo(new Vector3(31.3500004f, 10.8674927f, 0f), -90, "Coracao Civil");
    }

     public void Mezanino()
    {
        TeleportTo(new Vector3(1.6f, 23.2f, 1.9f), 90, "");
    }
}
