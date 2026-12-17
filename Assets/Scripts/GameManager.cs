using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using System.Collections;

namespace BomberMan
{
    [AutoStaticsCleanup]
    public partial class GameManager : MonoBehaviour
    {
        [SerializeField] private GameObject[] players;


        private static GameManager instance;
        public static GameManager Instance { get => instance; private set => instance = value; }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void CheckWinState()
        {
            int aliveCount = 0;

            foreach (GameObject player in players)
            {
                if (player.activeSelf == true)
                {
                    aliveCount++;
                }

            }
            if (aliveCount <=1)
            {
                StartCoroutine(NewGame());
            }

        }
        private IEnumerator NewGame()
        {
            yield return new WaitForSecondsRealtime(3.0f);
            Debug.Log("----==== NewGame ====----");
        }
    }
}
