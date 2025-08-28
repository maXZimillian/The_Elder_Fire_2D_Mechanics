using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "WalkState", menuName = "FSM/Hero/States/Walk")]
public class WalkHeroRefState : AbstractHeroFSMState
{
    [SerializeField]
    float _walkSpeed = 5f;
    public override void OnEnable()
    {
        base.OnEnable();
        HeroStateType = HeroStateType.WALK;
    }
    public override bool EnterState()
    {
        EnteredState = base.EnterState();
        return EnteredState;
    }
    public override void UpdateState()
    {
        Debug.Log("Иду в магаз, за пивасом!");
        //Walk/Idle
        if (Mathf.Abs(_input.x) < 0.1f)
        {
            _fsm.EnterState(HeroStateType.IDLE);
        }
    }
    public override void FixedUpdateState()
    {
        ChangeFacing();
        //Walking
        if (Mathf.Abs(_input.x) > 0.3f)
        {
            _heroRb.velocity = new Vector2(_input.x * _walkSpeed, _heroRb.velocity.y);
        }
    }
    public override bool ExitState()
    {
        if (base.ExitState()){
            _heroRb.velocity = new Vector2(0f,_heroRb.velocity.y);
        }
        return true;
    }
}
