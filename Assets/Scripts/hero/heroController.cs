using System.Collections;
using UnityEngine;

[RequireComponent(typeof (Rigidbody2D))]
[RequireComponent(typeof (Animator))]
[RequireComponent(typeof (SpriteRenderer))]
[RequireComponent(typeof (CapsuleCollider2D))]
public class heroController : MonoBehaviour
{
    public BaseHeroState CurrentState
    {
        get
        {
            return currentState;
        }
    }

    [HideInInspector]
    public Animator animator;

    [HideInInspector]
    public Rigidbody2D rb2D;

    [HideInInspector]
    public SpriteRenderer spriteRenderer;

    [Header("Physics")]
    public float Speed = 3f;

    [Min(1f)]
    public float RunMultiplier = 2f;

    [Min(0.1f)]
    public float SitMultiplier = 0.7f;

    [Min(0.1f)]
    public float ClimbMultiplier = 2f;
    [Min(0.1f)]
    public float JumpForce = 1f;

    [Min(0.5f)]
    public float RollDistance = 1f;

    public float GroundCheckDistance = 1f;
    public float ClimableCheckDistance = 1f;

    public PhysicsMaterial2D slideMaterial;

    [HideInInspector]
    public CapsuleCollider2D playerCollider;
    [HideInInspector]
    public CapsuleCollider2D sitCollider;

    [Header("Joystick Settings")]
    [Range(0, 1)]
    public float WalkBounds = 0.5f;

    [Range(0, 1)]
    public float JumpBounds = 0.7f;

    [Range(-1, 0)]
    public float SitBoundsY = -0.3f;

    [Range(0, 1)]
    public float SitBoundsX = 0.5f;

    //States
    public readonly IdleHeroState IdleState = new IdleHeroState();

    public readonly WalkHeroState WalkState = new WalkHeroState();

    public readonly SitHeroState SitState = new SitHeroState();

    public readonly JumpHeroState JumpState = new JumpHeroState();

    public readonly RollHeroState RollState = new RollHeroState();
    public readonly ClimbHeroState ClimbState = new ClimbHeroState();

    [Header("Animation Transitions")]
    public float IdleToSleep = 4f;

    private BaseHeroState currentState;

    void Awake()
    {
        animator = GetComponent<Animator>();
        rb2D = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        playerCollider = GetComponent<CapsuleCollider2D>();
        sitCollider = gameObject.AddComponent<CapsuleCollider2D>();
        sitCollider.enabled = false;
        sitCollider.offset = new Vector2(-0.01f,-0.1f);
        sitCollider.size = new Vector2(0.21f,0.4f);
    }

    void Start()
    {
        TransitionToState(new FallingHeroState());
    }

    void Update()
    {
        currentState.Update(this);
    }

    void FixedUpdate()
    {
        currentState.FixedUpdate(this);
    }

    void OnCollisionEnter2D(Collision2D other)
    {
        currentState.OnCollisionEnter2D(this, other);
    }

    void OnCollisionExit2D(Collision2D other)
    {
        currentState.OnCollisionExit2D(this, other);
    }
    void OnTriggerStay2D(Collider2D other)
    {
     currentState.OnTriggerStay2D(this,other);   
    }
    void OnTriggerExit2D(Collider2D other)
    {
    currentState.OnTriggerExit2D(this,other);    
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        currentState.OnTriggerEnter2D(this,other);
    }

    public void TransitionToState(BaseHeroState state)
    {
        currentState = state;
        currentState.EnterState(this);
    }

    public IEnumerator
    TransitionToStateWithSeconds(BaseHeroState state, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        TransitionToState (state);
    }

    public IEnumerator AnimationTransition(int ANIM_HASH, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        animator.Play (ANIM_HASH);
    }

    public void Jump()
    {
        if (
            !(currentState is JumpHeroState) &&
            !(currentState is FallingHeroState)
        ) TransitionToState(JumpState);
    }

    public void Roll()
    {
        if (
            !(currentState is JumpHeroState) &&
            !(currentState is FallingHeroState) &&
            !(currentState is RollHeroState)
        ) TransitionToState(RollState);
    }
    public Collider2D CollideRaycast(Vector2 dir){
        RaycastHit2D hit = Physics2D.Raycast(transform.position,dir,ClimableCheckDistance,11);
        Debug.DrawRay(transform.position,Vector2.up,Color.red,1f);
        return Physics2D.Raycast(transform.position,dir,ClimableCheckDistance,11).collider;
    }
}
