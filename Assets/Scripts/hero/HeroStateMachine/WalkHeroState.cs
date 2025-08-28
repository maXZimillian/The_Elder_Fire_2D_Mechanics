using UnityEngine;

public class WalkHeroState : BaseHeroState
{
    float xAxis,yAxis;
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_WALK_HASH);
    }

    public override void FixedUpdate(heroController player)
    {
        float currentPos = FloatingJoystick.singleton.Horizontal;
        if (currentPos == 0) return;
        player.rb2D.velocity =
            new Vector2(currentPos * player.Speed, player.rb2D.velocity.y);
        if (
            currentPos < 0 && !player.spriteRenderer.flipX ||
            currentPos > 0 && player.spriteRenderer.flipX
        ) player.spriteRenderer.flipX = !player.spriteRenderer.flipX;
        if (player.CollideRaycast(Vector2.up))
        if (FloatingJoystick.singleton.Vertical >= 0.6f)
        player.TransitionToState(player.ClimbState);
    }
    

    public override void Update(heroController player)
    {
        xAxis = FloatingJoystick.singleton.Horizontal;
        yAxis = FloatingJoystick.singleton.Vertical;
            
        //Возврат в Idle
        if (xAxis == 0f && yAxis==0f)
            player.TransitionToState(player.IdleState);

        //Переход на бег
        if (
            Mathf.Abs(xAxis) >=
            player.WalkBounds
        ) player.TransitionToState(new RunHeroState());

        //Присяд (Maybe need fix)
        if (yAxis < player.SitBoundsY)
            player.TransitionToState(player.SitState);
    }

    public override void OnCollisionEnter2D(heroController player,Collision2D other)
    {
    }

    public override void OnCollisionExit2D(heroController player, Collision2D other)
    {
        if (other != null) player.TransitionToState(new FallingHeroState());
    }
    public override void OnTriggerEnter2D(heroController player, Collider2D other)
    {

    }
    public override void OnTriggerExit2D(heroController player, Collider2D other)
    {

    }
    public override void OnTriggerStay2D(heroController player, Collider2D other)
    {
        // player.TransitionToState(player.ClimbState);
    }
}
