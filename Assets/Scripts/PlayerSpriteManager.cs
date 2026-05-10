using UnityEngine;

public class PlayerSpriteManager : MonoBehaviour
{   
    public Sprite normalSprite_false;
    public Sprite normalSprite_true;
    public Sprite dashSprite;

    public Sprite normalShadowSprite;
    public Sprite dashShadowSprite;

    public SpriteRenderer sr;
    public SpriteRenderer sr_shadow;


    public void Refresh(bool isDashing, bool canDash){
        if (isDashing){
            sr_shadow.sprite = dashShadowSprite;
            sr.sprite = dashSprite;
            return;
        }

        sr_shadow.sprite = normalShadowSprite;
        if (canDash) sr.sprite = normalSprite_true;
        else sr.sprite = normalSprite_false;
    }

    public void SetFlipX(bool boolean){
        sr.flipX = boolean;
        sr_shadow.flipX = boolean;
    }
}
