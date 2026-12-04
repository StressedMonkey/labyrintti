using UnityEngine;
using TMPro;


public class timer : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI timeLeft;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeLeft.text = "Timer: " + Mathf.Ceil(flashlight.remainingBatterySeconds);
    }
}
