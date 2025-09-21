using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Video;

public class Videos : MonoBehaviour, IHitable
{
    public PieceSO pieceSO;
    public VideoPlayer player;

    private string pieceName;
    private string pieceText;
    private string pieceAuthor;

    public bool silent;

    void Awake()
    {
        SetUpPiece();
        player = GetComponent<VideoPlayer>();

        //Select the correct audio source automaticly making the audio play
        player.SetTargetAudioSource(0, FindObjectOfType<AudioManager>().transform.GetChild(1).GetComponent<AudioSource>());
    }

    void SetUpPiece()
    {
        pieceName = pieceSO.pieceSOTema;
        pieceAuthor = pieceSO.pieceSODetalhes;
        pieceText = pieceSO.pieceSOBairro;
    }

    public void Hit()
    {
        //CanvasGallery.Instance.SetUpCanvas(pieceName, pieceAuthor, pieceText);
        //CanvasGallery.Instance.ShowUI();

        player.Play();
        AudioManager.instance.FadeOutMusic();
    }

    public void NoHit(bool isHitting)
    {
        if(isHitting)
        {
            player.Pause();

            if (silent)
                return;

            AudioManager.instance.FadeInMusic();
            //CanvasGallery.Instance.HideUI();
        }
    }
}
