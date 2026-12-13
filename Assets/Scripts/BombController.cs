using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Windows;

namespace BomberMan
{
    public class BombController : MonoBehaviour
    {
        [SerializeField] private GameObject prefab;

        [SerializeField] private Key inputKey = Key.Space;
        [SerializeField] private float bombFuseTime = 3.0f;
        [SerializeField] private int bombAmount = 1;
        private int bombsRemaining = 0;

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

            Destroy(bomb );  // need an explosion later

            bombsRemaining++;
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
