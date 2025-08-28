using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RunHeroState : WalkHeroState
{
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_RUN_HASH);
    }
    public override void FixedUpdate(heroController player)
    {
        base.FixedUpdate(player);
        player.rb2D.velocity = new Vector2(player.rb2D.velocity.x*player.RunMultiplier,player.rb2D.velocity.y);
    }
    public override void Update(heroController player)
    {
        if (Mathf.Abs(FloatingJoystick.singleton.Horizontal) < player.WalkBounds)
            player.TransitionToState(player.WalkState);
    }
}
