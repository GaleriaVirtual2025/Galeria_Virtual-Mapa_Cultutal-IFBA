using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ChangeMusicTrigger : MonoBehaviour
{
    public string musicToPlay;
    public string otherMusicToPlay;
    public bool fadeOutMusic;

    private void OnTriggerEnter(Collider other)
    {
        if ( otherMusicToPlay == "Null" && AudioManager.instance.audioSourceMusic.clip.name == musicToPlay)
        {
            if ( fadeOutMusic && AudioManager.instance.audioSourceMusic.clip != null )
            {
                AudioManager.instance.FadeOutMusic();
            }
            else
            {
                return;
            }
        }
        else if (musicToPlay != null)
        {
            if (AudioManager.instance.audioSourceMusic.clip.name != musicToPlay)
            {
                AudioManager.instance.ChangeMusic(musicToPlay);
            }
            else if (AudioManager.instance.audioSourceMusic.clip.name == musicToPlay)
            {
                AudioManager.instance.ChangeMusic(otherMusicToPlay);
            }
        }
    }
}
