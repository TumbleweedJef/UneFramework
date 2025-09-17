using UnityEngine;

public interface IAudioMgr : IMgr
{
    void PlayBackgroundMusic(AudioClip clip);

    void PlayDialogue(AudioClip clip);

    void PlaySoundEffect(AudioClip clip);
}

