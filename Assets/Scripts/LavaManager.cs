using UnityEngine;

public class LavaManager : MonoBehaviour
{
    public GameObject lavaObject;

    SpriteRenderer sr;
    Rigidbody2D rb;

    TornadoManager[] tornados;
    bool deleted;


    void Start(){
        deleted = false;
        Invoke("Delete", 1f);

        rb = GetComponent<Rigidbody2D>();
        sr = GetComponentInChildren<SpriteRenderer>();


        tornados = FindObjectsByType<TornadoManager>(FindObjectsSortMode.None);
    }

    void FixedUpdate(){
        if (deleted == false) return;

        rb.linearVelocity = Vector2.zero;
        foreach (TornadoManager tornado in tornados) rb.linearVelocity += GetVelocityFromTornado(tornado);
    }

    Vector2 GetVelocityFromTornado(TornadoManager tornadoManager){
        float distance = Vector2.Distance(tornadoManager.transform.position, transform.position);
        if (distance < tornadoManager.range){
            Vector2 dir = (tornadoManager.transform.position - transform.position).normalized;
            float closePercentage = 1f - (distance/tornadoManager.range);
            return dir * (closePercentage * tornadoManager.strenght) * (rb.mass + 1);
        }
        return Vector2.zero;
    }

    void Delete(){
        Destroy(lavaObject);
        deleted = true;
    }
}
