using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SlideShow : MonoBehaviour
{
    public Sprite[] sprites;
    public Image image;
    private int currentIndex = 0;
    public GameObject backButton;

    void Start()
    {
        currentIndex = 0;
        image.sprite = sprites[currentIndex];
    }
    public void Next()
    {
        if(currentIndex <= sprites.Length)
        {
            currentIndex++;
        }


        if (backButton.activeSelf == false)
        {
            backButton.SetActive(true);
        }

        if (currentIndex >= sprites.Length)
        {
            GameManager.instance.UnpauseBegining();
            gameObject.SetActive(false);
        }

        image.sprite = sprites[currentIndex];
    }
    
    public void Back()
    {
        currentIndex--;

        if (currentIndex <= 0)
        {
            backButton.SetActive(false);
            currentIndex = 0;
        }

        image.sprite = sprites[currentIndex];
    }
}
