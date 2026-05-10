using UnityEngine;

public class TornadoManager : MonoBehaviour
{
    public float speed;
    public float range;
    public float strenght;

    SfxManager sfxManager;

    float unpredictableAmount;



    SpriteRenderer[] sr_array;
    Rigidbody2D rb;
    Transform player;


    void Start(){
        sr_array = GetComponentsInChildren<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.Find("PLAYER").transform;
        sfxManager = GameObject.Find("AUDIO").GetComponent<SfxManager>();

        RandomDirection();
        UpdateFlipX();
    }

    void UpdateFlipX(){
        foreach (SpriteRenderer sr in sr_array){
            sr.flipX = rb.linearVelocity.x < 0;
        }
    }

    void OnCollisionEnter2D(Collision2D col){
        if (col.gameObject.CompareTag("WALL")){
            sfxManager.ApplySFX("collision");
            RandomDirection();
            UpdateFlipX();
            return;
        }
        UpdateFlipX();
    }

    void RandomDirection(){
        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(-1f, 1f);
        Vector2 direction = new Vector2(randomX, randomY).normalized;
        rb.linearVelocity = direction * speed;
    }

    void PlayerDirection(){
        Vector3 direction = player.position - transform.position;
        rb.linearVelocity = direction.normalized * speed;
    }

    public void SetUnpredictableDelay(float delay){
        Invoke("PlayerDirection", delay);
    }
}
