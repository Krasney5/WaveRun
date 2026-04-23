using UnityEngine;

namespace Wave
{

    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(TrailRenderer))]
    public class WaveMovement : MonoBehaviour
    {
    
        [Header("Movement")]
        [SerializeField] private float _horizontalSpeed;
        [SerializeField] private float _verticalSpeed;

        [Header("Trail")]
        [SerializeField] private float _trailTime;
        [SerializeField] private float _trailWidth;

        [Header("Collision")]
        [SerializeField] private LayerMask _obstacleLayer;


        private Rigidbody2D _rigidbody;
        private TrailRenderer _trail;

        private bool _isHoldingInput;
        private Vector2 _velocity;


        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _trail     = GetComponent<TrailRenderer>();

            InitializePhysics();
            InitializeTrail();
        }

        private void Update()
        {
            ReadInput();
        }

        private void FixedUpdate()
        {
            ApplyMovement();
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (IsObstacle(collision.gameObject))
            {
                HandleDeath();
            }
        }

    
        private void InitializePhysics()
        {
            _rigidbody.gravityScale = 0f;
            _rigidbody.freezeRotation = true;
            _rigidbody.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void InitializeTrail()
        {
            _trail.time      = _trailTime;
            _trail.startWidth = _trailWidth;
            _trail.endWidth   = 0f;
        }

    
        private void ReadInput()
        {
            // если чёт сломается тут, меня не трогать(сугубо с негативом)
            _isHoldingInput = Input.GetButton("Jump")
                           || Input.GetMouseButton(0)
                           || IsTouchHeld();
        }

        private static bool IsTouchHeld()
        {
            return Input.touchCount > 0
                && Input.GetTouch(0).phase == TouchPhase.Stationary
                || Input.touchCount > 0
                && Input.GetTouch(0).phase == TouchPhase.Moved;
        }


        private void ApplyMovement()
        {
            float verticalDirection = _isHoldingInput ? 1f : -1f;

            _velocity = new Vector2(
                _horizontalSpeed,
                _verticalSpeed * verticalDirection
            );

            _rigidbody.velocity = _velocity;

            RotateToMatchVelocity();
        }

  
        private void RotateToMatchVelocity()
        {
            if (_velocity == Vector2.zero) return;

            float angle = Mathf.Atan2(_velocity.y, _velocity.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle - 45f);
        }
        
        private bool IsObstacle(GameObject target)
        {
            return ((_obstacleLayer.value & (1 << target.layer)) != 0);
        }

        private void HandleDeath()
        {
            // тута написать вызов экрана смерти и да мне лень писать отдельный скрипт
            
            gameObject.SetActive(false);
        }
        
        public void SetSpeed(float horizontal, float vertical)
        {
            _horizontalSpeed = horizontal;
            _verticalSpeed   = vertical;
        }
    }
}