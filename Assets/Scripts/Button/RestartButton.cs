using UnityEngine;
using UnityEngine.SceneManagement;

namespace Button
{
    public class RestartButton : MonoBehaviour
    {
        public void RestartGame()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
