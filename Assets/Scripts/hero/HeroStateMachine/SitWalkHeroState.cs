using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SitWalkHeroState : WalkHeroState
{
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_SITWALK_HASH);
    }
    public override void FixedUpdate(heroController player)
    {
        base.FixedUpdate(player);
        player.rb2D.velocity = new Vector2(player.rb2D.velocity.x*player.SitMultiplier,player.rb2D.velocity.y);
    }
    public override void Update(heroController player)
    {
        //Возвращение в присяд
        if (FloatingJoystick.singleton.Horizontal == 0f)
        player.TransitionToState(player.SitState);
        //Переход в Idle
        if (FloatingJoystick.singleton.Vertical > -player.SitBoundsY)
        {
            player.playerCollider.enabled = true;
            player.sitCollider.enabled = false;
        player.TransitionToState(player.IdleState);
        }
    }
}
