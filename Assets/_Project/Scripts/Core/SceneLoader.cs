using UnityEngine;
using UnityEngine.SceneManagement;

namespace KingdomLastStand.Core
{
    public class SceneLoader : MonoBehaviour
    {
        private void Start()
        {
            SceneManager.LoadScene("MainMenu");
        }
    }
}