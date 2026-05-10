using UnityEngine;

public class WindManager : MonoBehaviour
{
    public float range;
    public float strength;

    public float duration;
    public float delayBeforeAttack;
    public float timeBeforeDelete;

    public Animator animator;

    Transform player;

    void Awake(){
        player = GameObject.Find("PLAYER").transform;
        Invoke("Attack", delayBeforeAttack);
        Invoke("Stop", delayBeforeAttack + duration);
        Invoke("Delete", delayBeforeAttack + duration + timeBeforeDelete);
        animator.Play("start");
    }

    void Attack(){
        player.GetComponent<PlayerMovement>().AddWind(this);
    }
    void Stop(){
        player.GetComponent<PlayerMovement>().RemoveWind(this);
        animator.Play("end");
    }

    void Delete(){
        Destroy(gameObject);
    }
}
