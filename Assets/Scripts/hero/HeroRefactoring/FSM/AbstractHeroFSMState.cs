using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ExecutionState { NONE, ACTIVE, COMPLETED, TERMINATED }
public enum HeroStateType { IDLE, WALK, SLEEP, }
public abstract class AbstractHeroFSMState : ScriptableObject
{
    protected bool _needFacing;
    protected FloatingJoystick _heroJoystick;
    protected Vector2 _input => new Vector2(_heroJoystick.Horizontal, _heroJoystick.Vertical);
    protected Rigidbody2D _heroRb;
    protected Animator _heroAnimator;
    protected CapsuleCollider2D _heroCollider;
    protected HeroStateMachine _fsm;
    protected SpriteRenderer _renderer;
    public ExecutionState ExecutionState { get; protected set; }
    public HeroStateType HeroStateType { get; protected set; }
    public bool EnteredState { get; protected set; }
    public virtual void OnEnable()
    {
        ExecutionState = ExecutionState.NONE;
        _needFacing = true;
    }
    public virtual bool EnterState()
    {
        bool successRb = true, successAnimator = true, successCollider = true,
        successJoystick = true, successRenderer = true, successFsm = true;
        ExecutionState = ExecutionState.ACTIVE;
        successRb = _heroRb != null;
        successAnimator = _heroAnimator != null;
        successCollider = _heroCollider != null;
        successJoystick = _heroJoystick != null;
        successRenderer = _renderer != null;
        successFsm = _fsm != null;
        return successRb && successAnimator && successCollider && successJoystick && successRenderer && successFsm;
    }
    public abstract void UpdateState();
    public virtual void FixedUpdateState() { 
        ChangeFacing();
    }
    public virtual bool ExitState()
    {
        ExecutionState = ExecutionState.COMPLETED;
        return true;
    }
    protected void ChangeFacing()
    {
        if (_needFacing){
            if (_input.x < 0f && !_renderer.flipX || _input.x > 0f && _renderer.flipX)
            {
                _renderer.flipX = !_renderer.flipX;
            }
        }
    }
    public virtual void SetRigidbody(Rigidbody2D rb) => _heroRb = rb ?? _heroRb;
    public virtual void SetExecutingFSM(HeroStateMachine fsm) => _fsm = fsm ?? _fsm;
    public virtual void SetAnimator(Animator animator) => _heroAnimator = animator ?? _heroAnimator;
    public virtual void SetCollider(CapsuleCollider2D collider) => _heroCollider = collider ?? _heroCollider;
    public virtual void SetJoystick(FloatingJoystick joystick) => _heroJoystick = joystick ?? _heroJoystick;
    public virtual void SetRenderer(SpriteRenderer renderer) => _renderer = renderer ?? _renderer;
    // public virtual void SetExecutingHero(Hero hero)=>
}
