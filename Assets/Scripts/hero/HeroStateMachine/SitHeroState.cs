using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SitHeroState : BaseHeroState
{
    
    public override void EnterState(heroController player)
    {
        player.sitCollider.enabled = true;
        player.playerCollider.enabled = false;
        player.animator.Play(HeroAnimations.ANIM_SITIDLE_HASH);
    }
    public override void Update(heroController player)
    {
        //Переход в ходьбу сидя
        if (FloatingJoystick.singleton.Vertical < player.SitBoundsY && 
        Mathf.Abs(FloatingJoystick.singleton.Horizontal) > player.SitBoundsX)
        player.TransitionToState(new SitWalkHeroState());
        //Переход в Idle
        if (FloatingJoystick.singleton.Vertical > player.SitBoundsY){
            player.sitCollider.enabled = false;
            player.playerCollider.enabled = true;
            player.TransitionToState(player.IdleState);
        }
    }
    public override void FixedUpdate(heroController player){}
    public override void OnCollisionEnter2D(heroController player, Collision2D other){}
    public override void OnCollisionExit2D(heroController player, Collision2D other)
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
