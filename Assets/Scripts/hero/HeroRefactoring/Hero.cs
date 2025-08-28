using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Animator), typeof(CapsuleCollider2D))]
[RequireComponent(typeof(HeroStateMachine),typeof(SpriteRenderer))]
public class Hero : MonoBehaviour
{
    // Rigidbody2D _rb;
    // Animator _animator;
    // CapsuleCollider2D _heroStandCollider;
    // HeroStateMachine _heroStateMachine;
    // FloatingJoystick _joystick;
    // public Vector2 Input { get { return new Vector2(_joystick.Horizontal, _joystick.Vertical); } }
    public void Awake()
    {
        // _heroStandCollider = GetComponent<CapsuleCollider2D>();
        // _rb = GetComponent<Rigidbody2D>();
        // _animator = GetComponent<Animator>();
        // _heroStateMachine = GetComponent<HeroStateMachine>();
        // _joystick = FindObjectOfType<FloatingJoystick>();
    }
    public void Start()
    {

    }
    public void Update()
    {
        
    }
}
