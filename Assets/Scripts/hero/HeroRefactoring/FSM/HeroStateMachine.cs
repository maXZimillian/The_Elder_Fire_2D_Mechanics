using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroStateMachine : MonoBehaviour
{
    AbstractHeroFSMState _currentState;
    [SerializeField]
    public List<AbstractHeroFSMState> _validStates;
    Dictionary<HeroStateType, AbstractHeroFSMState> _fsmStates;
    void Awake()
    {
        _currentState = null;
        _fsmStates = new Dictionary<HeroStateType, AbstractHeroFSMState>();
        FloatingJoystick joystick = FindObjectOfType<FloatingJoystick>();
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        CapsuleCollider2D collider = GetComponent<CapsuleCollider2D>();
        Animator animator = GetComponent<Animator>();
        SpriteRenderer renderer = GetComponent<SpriteRenderer>();

        foreach (AbstractHeroFSMState state in _validStates)
        {
            state.SetExecutingFSM(this);
            state.SetRigidbody(rb);
            state.SetAnimator(animator);
            state.SetCollider(collider);
            state.SetJoystick(joystick);
            state.SetRenderer(renderer);
            _fsmStates.Add(state.HeroStateType, state);
        }
    }
    void Start()
    {
        EnterState(HeroStateType.IDLE);
    }
    void Update()
    {
        if (_currentState != null)
        {
            _currentState.UpdateState();
        }
    }
    void FixedUpdate()
    {
        if (_currentState != null)
        {
            _currentState.FixedUpdateState();
        }
    }
    #region STATE MANAGEMENT

    public void EnterState(AbstractHeroFSMState nextState)
    {
        if (nextState == null) return;
        if (_currentState != null)
            _currentState.ExitState();

        _currentState = nextState;
        _currentState.EnterState();
    }
    public void EnterState(HeroStateType stateType)
    {
        if (_fsmStates.ContainsKey(stateType))
        {
            AbstractHeroFSMState nextState = _fsmStates[stateType];
            EnterState(nextState);
        }
    }

    #endregion
}
