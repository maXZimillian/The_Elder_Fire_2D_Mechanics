using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JumpHeroState : WalkHeroState
{
    //TODO: Перепилить весь класс
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_JUMP1_HASH);
        player.rb2D.velocity = new Vector2(player.rb2D.velocity.x,player.JumpForce);
    }

    public override void FixedUpdate(heroController player)
    {
        base.FixedUpdate(player);
        if (Mathf.Approximately(Mathf.Round(player.rb2D.velocity.y), 0f))
        player.TransitionToState(new FallingHeroState());
        Animate(player);
    }

    public override void Update(heroController player){}
    public override void OnCollisionEnter2D(heroController player, Collision2D other){
        if (other!=null)
        player.TransitionToState(player.IdleState);
    }
    private void Animate(heroController player){
        int currentAnimHash = player.animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
        if (currentAnimHash == HeroAnimations.ANIM_JUMP1_HASH)
        player.animator.Play(HeroAnimations.ANIM_JUMP2_HASH);
        else if (currentAnimHash == HeroAnimations.ANIM_JUMP2_HASH)
        player.animator.Play(HeroAnimations.ANIM_JUMP3_HASH);
        else if (currentAnimHash == HeroAnimations.ANIM_JUMP3_HASH)
        player.animator.Play(HeroAnimations.ANIM_JUMP4_HASH);
        else if (currentAnimHash == HeroAnimations.ANIM_JUMP5_HASH)
        player.animator.Play(HeroAnimations.ANIM_JUMP1_HASH);      
    } 
}
