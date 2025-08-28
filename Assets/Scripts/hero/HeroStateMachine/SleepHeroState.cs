using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SleepHeroState : BaseHeroState
{
    //TODO:Разобраться с переходом из Sleep в Longsleep
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_SLEEP_HASH);
    }
    public override void Update(heroController player)
    {
        if (Input.touches.Length > 0 || Input.anyKeyDown)
            player.TransitionToState(player.IdleState);
    }
    public override void FixedUpdate(heroController player) { }
    public override void OnCollisionEnter2D(heroController player, Collision2D other) { }
    public override void OnCollisionExit2D(heroController player, Collision2D other)
    {
        if (other != null)
            player.TransitionToState(new FallingHeroState());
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
