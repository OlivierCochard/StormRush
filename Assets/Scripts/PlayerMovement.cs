using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public PlayerSpriteManager playerSpriteManager;
    public Animator playerAnimator;
    public GameObject playerHitBox;

    public Camera cam;
    public Transform center;

    public float movementSpeedBase = 12f;
    public float movementSpeed = 12f;
    public float acceleration = 25f;
    public float deceleration = 15f;
    public float directionPreservationFactor = 0.8f;

    public KeyCode topKey;
    public KeyCode rightKey;
    public KeyCode botKey;
    public KeyCode leftKey;

    public float dashForce = 12f;
    public float dashDelay = 4f;
    public float dashDuration = 2f;

    public KeyCode dashKey_1;
    public KeyCode dashKey_2;

    public SfxManager sfxManager;

    bool canDash;
    bool isDashing;
    bool dashSecurity;
    bool end;

    List<WindManager> winds = new List<WindManager>();
    TornadoManager[] tornados = new TornadoManager[0];
    Vector2 currentVelocity = Vector2.zero;
    Rigidbody2D rb;

    Vector2Int direction;

    public bool IsDashing(){ return isDashing; }

    public void GetTornadoArray(){ tornados = FindObjectsByType<TornadoManager>(FindObjectsSortMode.None); }

    public void RemoveWind(WindManager windManager){ winds.Remove(windManager); }
    public void AddWind(WindManager windManager){ winds.Add(windManager); }

    void Awake(){
        rb = GetComponent<Rigidbody2D>();
    }
    void Start(){
        end = false;
        canDash = false;
        playerSpriteManager.Refresh(isDashing, canDash);
    }
    void Update(){
        if (end) return;

        direction = GetDirection();
        playerSpriteManager.SetFlipX(((Vector2)cam.ScreenToWorldPoint(Input.mousePosition)).x < ((Vector2)center.position).x);

        if (direction == Vector2Int.zero) playerAnimator.SetTrigger("idle");
        else playerAnimator.SetTrigger("run");

        if (Input.GetKeyDown(dashKey_1) || Input.GetKeyDown(dashKey_2)){
            if (canDash){
                Dash();
                return;
            }
        }
    }
    void FixedUpdate(){
        if (isDashing || end) return;

        Vector2 targetVelocity = ((Vector2)direction).normalized * movementSpeed;

        //TORNADOS
        foreach (TornadoManager tornadoManager in tornados) targetVelocity += GetVelocityFromTornado(tornadoManager);
        foreach (WindManager windManager in winds) targetVelocity += GetVelocityFromWind(windManager);

        ApplyVelocity(targetVelocity);
    }

    public void SetEnd(bool end){
        this.end = end;
        if (rb != null) rb.linearVelocity = Vector2.zero;
        
    }

    

    Vector2 GetVelocityFromTornado(TornadoManager tornadoManager){
        if (tornadoManager == null) return Vector2.zero;

        float distance = Vector2.Distance(tornadoManager.transform.position, transform.position);
        if (distance < tornadoManager.range){
            Vector2 dir = (tornadoManager.transform.position - transform.position).normalized;
            float closePercentage = 1f - (distance / tornadoManager.range);
            return dir * (closePercentage * tornadoManager.strenght) * (rb.mass + 1);
        }

        return Vector2.zero;
    }
    Vector2 GetVelocityFromWind(WindManager windManager){
        if (windManager == null) return Vector2.zero;

        float distance = Vector2.Distance(windManager.transform.position, transform.position);
        if (distance < windManager.range){
            Vector2 dir = (transform.position - windManager.transform.position).normalized;
            float closePercentage = 1f - (distance / windManager.range);
            return dir * (closePercentage * windManager.strength) * (rb.mass + 1);
        }

        return Vector2.zero;
    }

    void ApplyVelocity(Vector2 targetVelocity){
        float lerpFactor = (targetVelocity.magnitude > 0) ? acceleration : deceleration;
        
        if (targetVelocity.magnitude > 0 && currentVelocity.magnitude > 0){
            float dot = Vector2.Dot(currentVelocity.normalized, targetVelocity.normalized);
            if (dot < 0) currentVelocity *= directionPreservationFactor;
        }

        currentVelocity = Vector2.Lerp(currentVelocity, targetVelocity, lerpFactor * Time.deltaTime);

        if (currentVelocity.magnitude < 0.05f && targetVelocity.magnitude == 0) currentVelocity = Vector2.zero;
            
        rb.linearVelocity = currentVelocity;
    }

    void Dash(){
        sfxManager.ApplySFX("dash");

        canDash = false;
        isDashing = true;
        playerSpriteManager.Refresh(isDashing, canDash);

        rb.linearVelocity = Vector2.zero;
        Vector2 dir = ((Vector2)cam.ScreenToWorldPoint(Input.mousePosition) - (Vector2)center.position).normalized;
        rb.AddForce(dir * dashForce, ForceMode2D.Impulse);

        CancelInvoke("CanDashTrue");
        Invoke("CanDashTrue", dashDelay);
        CancelInvoke("IsDashingFalse");
        Invoke("IsDashingFalse", dashDuration);

        playerHitBox.SetActive(false);
    }
    void CanDashTrue(){
        sfxManager.ApplySFX("dashNotif");

        canDash = true;
        playerSpriteManager.Refresh(isDashing, canDash);
    }
    void IsDashingFalse(){
        isDashing = false;
        rb.linearVelocity = Vector2.zero;
        playerSpriteManager.Refresh(isDashing, canDash);

        playerHitBox.SetActive(true);
    }

    public void SetCanDash(bool boolean){
        if (boolean) CanDashTrue();
        else {
            CancelInvoke("CanDashTrue");
            canDash = false;
            playerSpriteManager.Refresh(isDashing, canDash);
        }
    }

    Vector2Int GetDirection(){
        Vector2Int res = Vector2Int.zero;
        if (Input.GetKey(topKey)) res += Vector2Int.up;
        if (Input.GetKey(rightKey)) res += Vector2Int.right;
        if (Input.GetKey(botKey)) res += Vector2Int.down;
        if (Input.GetKey(leftKey)) res += Vector2Int.left;
        return res;
    }
}
