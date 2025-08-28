using System.Collections;
using UnityEngine;
public class IdleHeroState : BaseHeroState
{
    float sleepTimer,xAxis,yAxis;
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_IDLE_HASH);
        sleepTimer = 0;
        player.rb2D.velocity = new Vector2(0f, player.rb2D.velocity.y);
    }
    public override void Update(heroController player)
    {
        xAxis = FloatingJoystick.singleton.Horizontal;
        yAxis = FloatingJoystick.singleton.Vertical;
        //Переход в ходьбу
        if (xAxis != 0f)
            player.TransitionToState(player.WalkState);
        //Гениальный таймер на сон
            sleepTimer += Time.deltaTime;
            if (sleepTimer >= player.IdleToSleep)
            player.TransitionToState(new SleepHeroState());
        //TODO:Сделать переход в присяд
        if (yAxis < player.SitBoundsY)
        player.TransitionToState(player.SitState);
        
    }
    public override void FixedUpdate(heroController player){
        if (player.CollideRaycast(Vector2.up))
        if (FloatingJoystick.singleton.Vertical >= 0.6f)
        player.TransitionToState(player.ClimbState);
    }
    public override void OnCollisionEnter2D(heroController player, Collision2D other){
    
    }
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
        // if (yAxis >=0.6f)
        // player.TransitionToState(player.ClimbState);
    }
}
