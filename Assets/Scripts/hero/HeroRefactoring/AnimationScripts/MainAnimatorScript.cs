using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainAnimatorScript : StateMachineBehaviour
{
    FloatingJoystick _joystick;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        _joystick = FindObjectOfType<FloatingJoystick>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float x = _joystick.Horizontal,y = _joystick.Vertical;
       animator.SetFloat(AnimatorParametersHash.XAxisHash,x);
       animator.SetFloat(AnimatorParametersHash.YAxisHash,y);
       animator.SetFloat(AnimatorParametersHash.XAxisAbsHash,Mathf.Abs(x));
       animator.SetFloat(AnimatorParametersHash.YAxisAbsHash, Mathf.Abs(y));
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

}
