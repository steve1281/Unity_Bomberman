using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace BomberMan
{
    public class AnimatedSpriteRenderer : MonoBehaviour
    {
        [SerializeField] private float animationTime = 0.25f;

        [SerializeField] private Sprite[] animationSprites;
        [SerializeField] private Sprite idleSprite;
        [SerializeField] private bool loop = true;
        [SerializeField] public bool idle = true;  // made public for access from MovementController

        private int animationFrame = 0;

        private SpriteRenderer spriteRenderer;
        private void Awake()
        {
            spriteRenderer = GetComponent<SpriteRenderer>();
        }
        private void OnEnable()
        {
            spriteRenderer.enabled = true;
            StartCoroutine(NextFrame());
        }
        private void OnDisable()
        {
            spriteRenderer.enabled = false;
            StopAllCoroutines();

        }
        private IEnumerator NextFrame()
        {
            while (true)
            {
                yield return new WaitForSecondsRealtime(animationTime);

                animationFrame++;

                // animate the sprite here
                if (loop && animationFrame >= animationSprites.Length)
                {
                    animationFrame = 0;
                }
                if (idle)
                {
                    spriteRenderer.sprite = idleSprite;
                } else if (animationFrame >=0 && animationFrame < animationSprites.Length) 
                {
                    spriteRenderer.sprite = animationSprites[animationFrame];
                }
            }
        }
    }
}
