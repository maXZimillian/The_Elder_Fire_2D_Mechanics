using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RollHeroState : BaseHeroState
{
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_ROLL_HASH);
        float direction = player.spriteRenderer.flipX ? -1 : 1;
        player.rb2D.velocity = new Vector2(direction * player.RollDistance,player.rb2D.velocity.y);
    }

    public override void FixedUpdate(heroController player)
    {
        if (Mathf.Approximately(player.rb2D.velocity.x,0f))
        player.TransitionToState(player.IdleState);
    }
    public override void OnCollisionEnter2D(heroController player, Collision2D other){ }

    public override void OnCollisionExit2D(heroController player, Collision2D other)
    {
        player.TransitionToState(new FallingHeroState());
    }

    public override void Update(heroController player)
    {
        
    }
    public override void OnTriggerEnter2D(heroController player, Collider2D other)
    {

    }
    public override void OnTriggerExit2D(heroController player, Collider2D other)
    {
        
    }
    public override void OnTriggerStay2D(heroController player, Collider2D other)
    {
        
    }

    
}
