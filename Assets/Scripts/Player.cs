using System.Collections;
using System.Collections.Generic;
using UnityEngine;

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

    private void Awake()
    {
        playerInstance = this;
        _rigidbody = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }
    // Start is called before the first frame update
    void Start()
    {
      
    }

    // Update is called once per frame
    void Update()
    {
        _moveHorizontal = Input.GetAxisRaw("Horizontal");
        _isMoving = (_moveHorizontal != 0);
        _isGrounded = Physics2D.CircleCast(transform.position, radius, Vector3.down, groundRayDist, groundLayer);
        if(Input.GetButtonDown("Jump") && _isGrounded == true)
        {
            jump();
        }

        _animator.SetBool("isMoving", _isMoving);
        _animator.SetBool("isGrounded", _isGrounded);

        flip(_moveHorizontal);
    }

    void FixedUpdate()
    {
        _rigidbody.velocity = new Vector2(_moveHorizontal * speed, _rigidbody.velocity.y);
    }

    public void jump()
    {
        _rigidbody.velocity = Vector2.up * jumpForce;
    }

    private void flip(float _xValue)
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
        playerInstance = null;
    }
}
