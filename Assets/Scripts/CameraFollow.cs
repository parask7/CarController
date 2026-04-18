using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform _cameraTarget;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (_cameraTarget != null)
        {

            Vector3 targetPosition = transform.position;

            targetPosition.z = _cameraTarget.position.z;

            transform.position = targetPosition;

        }

    }
}
