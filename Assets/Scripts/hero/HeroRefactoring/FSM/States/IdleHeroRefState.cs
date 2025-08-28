using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "IdleState", menuName = "FSM/Hero/States/Idle")]
public class IdleHeroRefState : AbstractHeroFSMState
{
    [SerializeField]
    float toSleepDuration = 5f;
    float totalDuration;
    public override void OnEnable()
    {
        base.OnEnable();
        HeroStateType = HeroStateType.IDLE;
    }
    public override bool EnterState()
    {
        EnteredState = base.EnterState();
        if (EnteredState)
        {
            totalDuration = 0f;
        }
        return EnteredState;
    }
    public override void UpdateState()
    {
        Debug.Log("Тупа чилю!");
        totalDuration += Time.deltaTime;
        //Idle/Walk
        if (Mathf.Abs(_input.x) > 0.3f)
        {
            _fsm.EnterState(HeroStateType.WALK);
        }
        //Idle/Sleep
        if ((totalDuration += Time.deltaTime) >= toSleepDuration)
        {
            _fsm.EnterState(HeroStateType.SLEEP);
        }
    }
    public override bool ExitState()
    {
        totalDuration = 0f;
        return base.ExitState();
    }
}
