using UnityEngine;

public class EndlessCity : MonoBehaviour
{
    [SerializeField] private Transform playerCar;
    [SerializeField] private Transform otherCity;
    [SerializeField] private float cityLength = 160f;

    void Update()
    {
        if (playerCar != null)
        {
            // Check THIS city only
            if (playerCar.position.z > transform.position.z + cityLength / 2f + 10f)
            {
                transform.position = new Vector3(
                    transform.position.x,
                    transform.position.y,
                    otherCity.position.z + cityLength
                );
            }
        }
    }
}