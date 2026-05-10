using UnityEngine;

public class SfxManager : MonoBehaviour
{
    public AudioSource sfxSource;

    public AudioClip win;
    public AudioClip lose;
    public AudioClip notifDash;
    public AudioClip shop;
    public AudioClip dash;
    public AudioClip buttonUI;
    public AudioClip transition;
    public AudioClip timeTick;
    public AudioClip spawn;
    public AudioClip collision;
    public AudioClip focus;
    public AudioClip thunderbolt;

    public void ApplySFX(string sfxName){
        AudioClip audioClip = null;

        if (sfxName == "win") audioClip = win;
        else if (sfxName == "lose") audioClip = lose;
        else if (sfxName == "notifDash") audioClip = notifDash;
        else if (sfxName == "shop") audioClip = shop;
        else if (sfxName == "dash") audioClip = dash;
        else if (sfxName == "buttonUI") audioClip = buttonUI;
        else if (sfxName == "transition") audioClip = transition;
        else if (sfxName == "timeTick") audioClip = timeTick;
        else if (sfxName == "spawn") audioClip = spawn;
        else if (sfxName == "collision") audioClip = collision;
        else if (sfxName == "focus") audioClip = focus;
        else if (sfxName == "thunderbolt") audioClip = thunderbolt;

        if (audioClip != null) sfxSource.PlayOneShot(audioClip);
    }
}
