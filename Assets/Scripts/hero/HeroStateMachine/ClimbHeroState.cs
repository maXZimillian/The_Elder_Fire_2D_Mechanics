using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClimbHeroState : BaseHeroState
{
    float defaultRbGravity;
    public override void EnterState(heroController player)
    {
        defaultRbGravity = player.rb2D.gravityScale;
        player.rb2D.gravityScale = 0;
        player.animator.Play(HeroAnimations.ANIM_CLIMBUP_HASH);
    }
    public override void FixedUpdate(heroController player)
    {
        float yAxis = FloatingJoystick.singleton.Vertical;
        player.rb2D.velocity = new Vector2(0f,yAxis * player.Speed);
        // if (!player.CollideRaycast(Vector2.up))
        // player.TransitionToState(player.IdleState);

    }

    public override void OnCollisionEnter2D(heroController player, Collision2D other)
    {
        
    }

    public override void OnCollisionExit2D(heroController player, Collision2D other)
    {
        
    }

    public override void OnTriggerEnter2D(heroController player, Collider2D other)
    {
        
    }
    public override void OnTriggerStay2D(heroController player, Collider2D other)
    {
        // if (other.gameObject.layer == 12)
        // player.TransitionToState(player.IdleState);
    }
    public override void OnTriggerExit2D(heroController player, Collider2D other)
    {
        // player.rb2D.gravityScale = defaultRbGravity;
        // player.TransitionToState(new FallingHeroState());
    }

    public override void Update(heroController player)
    {
        
    }
}
