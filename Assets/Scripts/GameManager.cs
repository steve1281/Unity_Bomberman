using UnityEngine;
using Unity.Scripting.LifecycleManagement;
using System.Collections;
using UnityEngine.SceneManagement;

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
                if (player != null && player.activeSelf == true)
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
            // reset score, etc here
            LoadLevel(0);
        }
        private async void LoadLevel(int index)
        {
            //level = index;
            Camera camera = Camera.main;
            if (camera != null) // note: this will happen, in Preload
            {
                camera.cullingMask = 0;
            }
            await Awaitable.WaitForSecondsAsync(1f, destroyCancellationToken);
            SceneManager.LoadScene(index);

        }
    }
}
