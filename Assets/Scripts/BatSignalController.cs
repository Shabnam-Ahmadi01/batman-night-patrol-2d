using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BatSignalController : MonoBehaviour
{
    public Light2D batSignalLight;
    public Light2D lighter;
    public GameObject batmanLogo;
    public float rotationSpeed = 8f;

    private bool isOn;

    void Start()
    {
        SetActive(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            SetActive(!isOn);
        }

        if (isOn)
        {
            // small movement around to simulate light swaying
            transform.Rotate(Vector3.forward * rotationSpeed * Mathf.Sin(2 * Time.time) * Time.deltaTime);
            transform.Translate(Vector3.up * 0.1f * Mathf.Sin(Time.time) * Time.deltaTime);
        }
    }

    void SetActive(bool value)
    {
        isOn = value;
        batSignalLight.enabled = value;
        lighter.enabled = value;
        batmanLogo.SetActive(value);
    }
}
