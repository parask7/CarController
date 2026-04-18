using UnityEngine;

public class LoseCondition : MonoBehaviour
{
    private CarSpeedoMeter _carSpeed;

    void Start()
    {
        _carSpeed = GetComponent<CarSpeedoMeter>();
    }

    void OnCollisionEnter(Collision collision)
    {
        if (_carSpeed != null && _carSpeed.speed >= 100)
        {
            Destroy(gameObject);
            Debug.Log("Game Over");
        }
    }
}