using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Piece : MonoBehaviour, IHitable
{
    public PieceSO pieceSO;

    private string pieceName;
    private string pieceText;
    private string pieceAuthor;

    void Awake()
    {
        if(pieceSO != null )
            SetUpPiece();
    }

    void SetUpPiece()
    {
        pieceName = pieceSO.pieceSOTema;
        pieceAuthor = pieceSO.pieceSODetalhes;
        pieceText = pieceSO.pieceSOBairro;
    }

    public void Hit()
    {
        CanvasGallery.Instance.SetUpCanvas(pieceName, pieceAuthor, pieceText);
        CanvasGallery.Instance.ShowUI();
    }

    public void NoHit(bool isHitting)
    {
        if (isHitting)
        {
            CanvasGallery.Instance.HideUI();
        }
    }
}
