using UnityEngine;

namespace BomberMan
{
    public class ItemPickup : MonoBehaviour
    {
        [SerializeField] private ItemType type;

        private void OnItemPickup(GameObject player)
        {
            switch (type)
            {
                case ItemType.BlastRadius: 
                    player.GetComponent<BombController>().IncrementBlastRadius(1);
                    break;
                case ItemType.ExtraBomb:
                    player.GetComponent<BombController>().IncrementBombs(1);
                    break;
                case ItemType.SpeedIncrease:
                    player.GetComponent<MovementController>().IncrementSpeed(1f);
                    break;
                default:
                    break;
            }

            Destroy(gameObject);
        }
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.CompareTag(Tags.Player))
            {
                OnItemPickup(other.gameObject);
            }
        }
    }
    public enum ItemType
    {
        ExtraBomb,
        BlastRadius,
        SpeedIncrease
    }
}
