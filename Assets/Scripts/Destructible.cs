using Unity.VisualScripting;
using UnityEngine;

namespace BomberMan
{
    public class Destructible : MonoBehaviour
    {
        [SerializeField] private float destructionTime = 1f;

        [Range(0.0f,1.0f)]
        [SerializeField] private float spawnChance = .2f;

        [SerializeField] private GameObject[] spawnableItems;

        private void Start()
        {
            Destroy(gameObject, destructionTime);
        }

        private void OnDestroy()
        {
            if (spawnableItems == null || 
                spawnableItems.Length == 0 || 
                Random.value > spawnChance) return;

            int index = Random.Range(0, spawnableItems.Length);
            Instantiate(spawnableItems[index], transform.position, Quaternion.identity);
        }

    }
}
