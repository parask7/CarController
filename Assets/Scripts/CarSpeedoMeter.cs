using UnityEngine;
using TMPro;

public class CarSpeedoMeter : MonoBehaviour
{
    [SerializeField] private Rigidbody carRigidBody;
    public float speed;
    [SerializeField] private TextMeshProUGUI speedText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        speed = carRigidBody.linearVelocity.magnitude * 3.6f;
        speedText.text = speed.ToString("0") + "km/h";
    }
}
