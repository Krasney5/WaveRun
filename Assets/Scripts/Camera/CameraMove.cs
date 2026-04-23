using UnityEngine;

namespace Scripts.Camera
{

    public class CameraFollow : MonoBehaviour
    {
        [Header("Target")]
        [SerializeField] private Transform _target;

        [Header("Offset")]
        [SerializeField] private Vector3 _offset;

        [Header("Smoothing")]
        [SerializeField] private float _smoothSpeed;

        private void Update()
        {
            if (_target == null) return;

            Vector3 desiredPosition = new Vector3(
                _target.position.x + _offset.x,
                _offset.y,             
                _offset.z
            );

            transform.position = Vector3.Lerp(
                transform.position,
                desiredPosition,
                _smoothSpeed * Time.deltaTime
            );
        }
    }
}