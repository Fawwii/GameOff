using UnityEngine;

public class PlayerMove : MonoBehaviour
{
    private static readonly int IsWalkingId = Animator.StringToHash("IsWalking");

    private const float WalkThreshold = 0.01f;

    [SerializeField] private float _playerSpeed;

    [SerializeField] private Animator _animator;
    [SerializeField] private SpriteRenderer _sprite;

    [SerializeField] private bool _spriteFacesRight = true;

    private CharacterController _controller;

    private void Awake()
    {
        _controller = GetComponent<CharacterController>();

        if (_animator == null)
        {
            _animator = GetComponentInChildren<Animator>();
        }

        if (_sprite == null)
        {
            _sprite = GetComponentInChildren<SpriteRenderer>();
        }
    }

    private void Update()
    {
        float x = Input.GetAxis("Horizontal");
        Vector3 move = x * transform.right;

        _controller.Move(move * _playerSpeed * Time.deltaTime);

        bool walking = Mathf.Abs(x) > WalkThreshold;
        SetWalking(walking);

        if (walking && _sprite != null)
        {
            bool movesRight = x > 0f;
            _sprite.flipX = _spriteFacesRight ? !movesRight : movesRight;
        }
    }

    private void OnDisable()
    {
        SetWalking(false);
    }

    private void SetWalking(bool walking)
    {
        if (_animator != null)
        {
            _animator.SetBool(IsWalkingId, walking);
        }
    }
}
