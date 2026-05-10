using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    public Main main;
    public SfxManager sfxManager;

    void OnTriggerEnter2D(Collider2D col){
        if (col.CompareTag("KILL")){
            main.ApplyLose();

            sfxManager.ApplySFX("lose");
        }
    }
}
