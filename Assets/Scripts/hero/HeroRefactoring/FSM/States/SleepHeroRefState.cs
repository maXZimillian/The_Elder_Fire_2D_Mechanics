using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "SleepState", menuName = "FSM/Hero/States/Sleep")]
public class SleepHeroRefState : AbstractHeroFSMState
{
    bool _timerEnabled;
    bool _wakeUpTriggered;
    [SerializeField]
    float _stunTimer = 0.5f;
    float _totalTime;
    public override void OnEnable()
    {
        base.OnEnable();
        HeroStateType = HeroStateType.SLEEP;
    }
    public override bool EnterState()
    {
        EnteredState = base.EnterState();
            _totalTime = 0f;
            _timerEnabled = _wakeUpTriggered = false;
        if (EnteredState)
        {
            _heroAnimator.SetTrigger(AnimatorParametersHash.SleptHash);
        }
        return EnteredState;
    }
    public override void UpdateState()
    {
        Debug.Log("СПИТ, СОБАКА!");
        if (Input.anyKeyDown && !_timerEnabled)
        _timerEnabled = true;

        if (_timerEnabled)
        {
            _totalTime += Time.deltaTime;
            if (!_wakeUpTriggered)
            {
                _heroAnimator.SetTrigger(AnimatorParametersHash.WakeUpHash);
                _wakeUpTriggered = true;
            }
            if (_totalTime >= _stunTimer)
            {
                _fsm.EnterState(HeroStateType.IDLE);
            }
        }
    }
}
