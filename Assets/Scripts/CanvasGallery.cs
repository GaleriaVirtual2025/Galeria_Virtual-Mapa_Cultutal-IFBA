using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CanvasGallery : MonoBehaviour
{
    public static CanvasGallery Instance;

    public GameObject objectUI;

    [SerializeField] private TextMeshProUGUI pieceTema;
    [SerializeField] private TextMeshProUGUI pieceDetalhes;
    [SerializeField] private TextMeshProUGUI PieceBairro;

    public void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            return;
        }
        Destroy(gameObject);
    }

    public void SetUpCanvas(string name, string author, string text)
    {
        pieceTema.text = name;
        pieceDetalhes.text = author;
        PieceBairro.text = text;
    }

    public void ShowUI()
    {
        objectUI.SetActive(true);
    }

    public void HideUI()
    {
        objectUI.SetActive(false);
    }

}
