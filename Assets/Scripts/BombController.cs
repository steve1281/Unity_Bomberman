using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

namespace BomberMan
{
    public class BombController : MonoBehaviour
    {
        [Header("Bomb")]
        [SerializeField] private GameObject prefab;
        [SerializeField] private Key inputKey = Key.Space;
        [SerializeField] private float bombFuseTime = 3.0f;
        [SerializeField] private int bombAmount = 1;
        private int bombsRemaining = 0;

        [Header("Explosion")]
        [SerializeField] private Explosion explosionPrefab;
        [SerializeField] private float explosionDuration = 1f;
        [SerializeField] private int explosionRadius = 1;
        [SerializeField] public LayerMask explosionLayerMask;


        private void OnEnable()
        {
            bombsRemaining = bombAmount;
        }

        private void Update()
        {
            if (Keyboard.current == null) return;
            if (bombsRemaining <=0) return;

            // Replaces Input.GetKey(inputUp)
            if (Keyboard.current[inputKey].wasPressedThisFrame)
            {
                StartCoroutine(PlaceBomb());
            }
        }

        private IEnumerator PlaceBomb()
        {
            Vector2 position = transform.position;
            position.x = Mathf.Round(position.x);
            position.y = Mathf.Round(position.y);

            GameObject bomb = GameObject.Instantiate(prefab, position, Quaternion.identity);
            bombsRemaining--;

            yield return new WaitForSecondsRealtime(bombFuseTime);

            position = bomb.transform.position;  // recall that bomb can be moved by players
            position.x = Mathf.Round(position.x);
            position.y = Mathf.Round(position.y);

            Explosion explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
            explosion.SetActiveRenderer(explosion.start);
            Destroy(explosion.gameObject, explosionDuration);

            Explode(position, Vector2.up, explosionRadius);
            Explode(position, Vector2.down, explosionRadius);
            Explode(position, Vector2.left, explosionRadius);
            Explode(position, Vector2.right, explosionRadius);


            Destroy(bomb );  // need an explosion later

            bombsRemaining++;
        }
        private void Explode(Vector2 position, Vector2 direction, int length)
        {
            if (length <=0) return;

            position += direction;

            if (Physics2D.OverlapBox(position, Vector2.one / 2f, 0f, explosionLayerMask ))
            {
                return;
            }

            Explosion explosion = Instantiate(explosionPrefab, position, Quaternion.identity);
            explosion.SetActiveRenderer(length>1?explosion.middle:explosion.end);
            explosion.SetDirection(direction);
            Destroy(explosion.gameObject, explosionDuration);

            Explode(position, direction, length-1);


        }

        private void OnTriggerExit2D(Collider2D other)
        {
            if (other.gameObject.layer == Layers.Bomb) 
            {
                other.isTrigger = false;
            }
        }
    }
}
