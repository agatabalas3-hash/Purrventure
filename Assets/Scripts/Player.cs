using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public static Player playerInstance;
    public int lives = 3;
  
    public bool isImmune = false;
    public float speed = 5f;
    public float jumpForce = 6f;
    public float immuneTimeCnt = 0f;
    public float immuneTime = 0.5f;
    public LayerMask groundLayer;
    public float radius = 0.3f;
    public float groundRayDist = 0.5f;

    private Rigidbody2D _rigidbody;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;
    private bool _isGrounded = false;
    private bool _isMoving = false;
    private float _moveHorizontal;
    private InputAction _moveAction;
    private InputAction _jumpAction;

    private void Awake()
    {
        playerInstance = this;
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _moveAction = InputSystem.actions.FindAction("Player/Move", true);
        _jumpAction = InputSystem.actions.FindAction("Player/Jump", true);
    }
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        _moveHorizontal = _moveAction.ReadValue<Vector2>().x;
        _isMoving = (_moveHorizontal != 0);
        _isGrounded = Physics2D.CircleCast(transform.position, radius, Vector3.down, groundRayDist, groundLayer);
        if(_jumpAction.WasPressedThisFrame() && _isGrounded == true)
        {
            Jump();
        }

        _animator.SetBool("isMoving", _isMoving);
        _animator.SetBool("isGrounded", _isGrounded);

        Flip(_moveHorizontal);
    }

    void FixedUpdate()
    {
        _rigidbody.linearVelocity = new Vector2(_moveHorizontal * speed, _rigidbody.linearVelocity.y);
    }

    public void Jump()
    {
        _rigidbody.linearVelocity = Vector2.up * jumpForce;
    }

    private void Flip(float _xValue)
    {
        float localScaleX = transform.localScale.x;
        if (_xValue < 0)
        {
            localScaleX = Mathf.Abs(localScaleX) * -1f;
        }
        if (_xValue > 0)
        {
            localScaleX = Mathf.Abs(localScaleX);
        }

        transform.localScale = new Vector3(localScaleX, transform.localScale.y, transform.localScale.z);
    }

    void OnDestroy()
    {
        if (playerInstance == this) playerInstance = null;
    }
}
