using UnityEngine;

public class Thunderbolt : MonoBehaviour
{
    public Animator animator;
    public float minDelay;
    public float maxDelay;
    public float speed;
    public bool stopWhileAttacking;

    public GameObject thunderboltObject;
    public Collider2D killCollider;
    public bool destroy;

    SpriteRenderer sr;
    Rigidbody2D rb;
    Transform player;
    SfxManager sfxManager;

    bool attacking;

    void Start(){
        attacking = false;
        player = GameObject.Find("PLAYER").transform;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();

        if (destroy == false) sfxManager = GameObject.Find("AUDIO").GetComponent<SfxManager>();

        float delay = Random.Range(minDelay, maxDelay);
        Invoke("Attack", delay);
        if (destroy == false) Invoke("ThunderboltSound", (delay - 0.5f));
    }

    void Update(){
        if ((attacking && stopWhileAttacking) || speed == 0) return;

        if (Vector2.Distance(player.position, transform.position) < 0.5f){
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = direction * speed;
        sr.flipX = rb.linearVelocity.x < 0;
    }

    void Attack(){
        attacking = true;
        rb.linearVelocity = Vector2.zero;
        thunderboltObject.SetActive(true);
        killCollider.enabled = true;

        Invoke("Delete", 0.5f);
    }

    void Delete(){
        if (destroy){
            CancelInvoke("Attack");
            animator.Play("delete");
            Destroy(gameObject, 0.5f);
            return;
        }
        
        thunderboltObject.SetActive(false);
        killCollider.enabled = false;
        attacking = false;

        float delay = Random.Range(minDelay, maxDelay);
        Invoke("Attack", delay);
        if (destroy == false) Invoke("ThunderboltSound", (delay - 0.5f));
    }

    void ThunderboltSound(){
        sfxManager.ApplySFX("thunderbolt");
    }
}
