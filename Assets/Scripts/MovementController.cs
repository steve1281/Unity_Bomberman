using UnityEngine;
using UnityEngine.InputSystem;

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

        private void Awake()
        {
            rigidbody = GetComponent<Rigidbody2D>();
        }
        private void Update()
        {
            if (Keyboard.current == null) return;

            // Replaces Input.GetKey(inputUp)
            if (Keyboard.current[inputUp].isPressed)
            {
                SetDirection(Vector2.up);
            } else if (Keyboard.current[inputDown].isPressed)
            {
                SetDirection(Vector2.down);
            } else if (Keyboard.current[inputLeft].isPressed)
            {
                SetDirection(Vector2.left);
            } else if (Keyboard.current[inputRight].isPressed)
            {
                SetDirection(Vector2.right);
            } else
            {
                SetDirection(Vector2.zero);
            }
        }
        private void FixedUpdate()
        {
            Vector2 position = transform.position;
            Vector2 translation = direction * speed * Time.fixedDeltaTime;
            rigidbody.MovePosition(position + translation);
        }
        private void SetDirection(Vector2 newDirection)
        {
            direction = newDirection;
        }
    }
}
