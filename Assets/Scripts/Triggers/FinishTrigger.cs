using System;
using UnityEngine;
using UnityEngine.SceneManagement;
using Wave;

namespace Triggers
{
    public class FinishTrigger : MonoBehaviour
    {
        [SerializeField] private String _sceneName;

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.TryGetComponent(out WaveMovement wave))
            {
                SceneManager.LoadScene(_sceneName);
            }
        }
    }
}
