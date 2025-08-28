using UnityEngine;
using System.Collections;
public class FallingHeroState : WalkHeroState
{
    //Допилить
    float yOnEnter;
    bool isTransitionExecuted = false;
    public override void EnterState(heroController player)
    {
        player.animator.Play(HeroAnimations.ANIM_FALL1_HASH);
        yOnEnter = player.transform.position.y;
        player.playerCollider.sharedMaterial = player.slideMaterial;
    }
    public override void Update(heroController player)
    {

    }
    public override void FixedUpdate(heroController player)
    {
        base.FixedUpdate(player);
        Animate(player);
        RaycastHit2D hit = Physics2D.Raycast(player.transform.position, Vector2.down, player.GroundCheckDistance);
        if (hit.collider)
        {
            HowGrounded(player);
        }
    }
    void HowGrounded(heroController player)
    {
        player.playerCollider.sharedMaterial = null;
        float yPlayer = Mathf.Abs(yOnEnter - player.transform.position.y);
        if (yPlayer < 2f)
        {
            player.TransitionToState(player.IdleState);
        }
        else if (yPlayer < 3f)
        {
            player.animator.Play(HeroAnimations.ANIM_FALLED_HASH);
            if (!isTransitionExecuted)
            {
                isTransitionExecuted = true;
                player.StartCoroutine(player.TransitionToStateWithSeconds(player.IdleState,
                player.animator.GetCurrentAnimatorStateInfo(0).length));
            }
        }
        else if (yPlayer < 4f)
        {
            player.animator.Play(HeroAnimations.ANIM_DAMAGEDFALLED_HASH);
            if (!isTransitionExecuted)
            {
                float DamagedFalledDuration = player.animator.GetCurrentAnimatorStateInfo(0).length;
                float GetUpDuration = player.animator.GetNextAnimatorClipInfo(0)[0].clip.length;
                isTransitionExecuted = true;
                player.StartCoroutine(
                    player.AnimationTransition(HeroAnimations.ANIM_GETUP_HASH,
                    DamagedFalledDuration)
                );
                
            }
        }
        else if (yPlayer > 4f)
        {
            player.animator.Play(HeroAnimations.ANIM_FALLEDIDLE_HASH);
            if (!isTransitionExecuted)
            {
                isTransitionExecuted = true;
                player.StartCoroutine(player.TransitionToStateWithSeconds(player.IdleState,
                player.animator.GetCurrentAnimatorStateInfo(0).length));
            }
        }
    }
    public override void OnCollisionEnter2D(heroController player, Collision2D other)
    {

    }
    private void Animate(heroController player)
    {
        int currentAnimHash = player.animator.GetCurrentAnimatorStateInfo(0).shortNameHash;
        if (currentAnimHash == HeroAnimations.ANIM_FALL1_HASH)
            player.animator.Play(HeroAnimations.ANIM_FALL2_HASH);
        else if (currentAnimHash == HeroAnimations.ANIM_FALL2_HASH)
            player.animator.Play(HeroAnimations.ANIM_FALL3_HASH);
    }
}
