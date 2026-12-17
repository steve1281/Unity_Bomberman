using BomberMan;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

namespace BomberMan
{
    public class MovementController : MonoBehaviour
    {

        [SerializeField] private float speed = 5f;

        private Rigidbody2D rigidbody;
        private Vector2 direction = Vector2.down;
        [SerializeField] private Key inputUp = Key.W;
        [SerializeField] private Key inputDown = Key.S;
        [SerializeField] private Key inputLeft = Key.A;
        [SerializeField] private Key inputRight = Key.D;

        [SerializeField] private AnimatedSpriteRenderer spriteRendererUp;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererDown;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererLeft;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererRight;
        [SerializeField] private AnimatedSpriteRenderer spriteRendererDeath;
        private AnimatedSpriteRenderer activeSpriteRenderer;


        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
            activeSpriteRenderer = spriteRendererDown;
        }
        private void Update()
        {
            if (Keyboard.current == null) return;

            // Replaces Input.GetKey(inputUp)
            if (Keyboard.current[inputUp].isPressed)
            {
                SetDirection(Vector2.up, spriteRendererUp);
            }
            else if (Keyboard.current[inputDown].isPressed)
            {
                SetDirection(Vector2.down, spriteRendererDown);
            }
            else if (Keyboard.current[inputLeft].isPressed)
            {
                SetDirection(Vector2.left, spriteRendererLeft);
            }
            else if (Keyboard.current[inputRight].isPressed)
            {
                SetDirection(Vector2.right, spriteRendererRight);
            }
            else
            {
                SetDirection(Vector2.zero, activeSpriteRenderer); // really? ok.
            }
        }
        private void FixedUpdate()
        {
            Vector2 position = transform.position;
            Vector2 translation = direction * speed * Time.fixedDeltaTime;
            rigidbody.MovePosition(position + translation);
        }
        private void SetDirection(Vector2 newDirection, AnimatedSpriteRenderer spriteRenderer)
        {
            direction = newDirection;

            spriteRendererUp.enabled = spriteRendererUp == spriteRenderer;
            spriteRendererDown.enabled = spriteRendererDown == spriteRenderer;
            spriteRendererLeft.enabled = spriteRendererLeft == spriteRenderer;
            spriteRendererRight.enabled = spriteRendererRight == spriteRenderer;

            activeSpriteRenderer = spriteRenderer;
            activeSpriteRenderer.idle = direction == Vector2.zero;


        }

        public void IncrementSpeed(float speed)
        {
            this.speed += speed;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            Debug.Log($"MovementController::OnTriggerEnter2D called with {other.tag} {other.gameObject.layer}");
            if (other.gameObject.layer == Layers.Explosion)
            {
                Debug.Log("gleeeeep.");
                StartCoroutine(DeathSequence());
            }

        }
        private IEnumerator DeathSequence()
        {
            enabled = false;
            GetComponent<BombController>().enabled = false;
            spriteRendererUp.enabled = false;
            spriteRendererDown.enabled = false;
            spriteRendererLeft.enabled = false;
            spriteRendererRight.enabled = false;

            spriteRendererDeath.enabled = true;

            yield return new WaitForSecondsRealtime(1.25f);
            gameObject.SetActive(false);
            GameManager.Instance.CheckWinState();

        }
    }
}

