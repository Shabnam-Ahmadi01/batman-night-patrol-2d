using UnityEngine;
using UnityEngine.Rendering.Universal;

public class BatmanStateController : MonoBehaviour
{
    public enum BatmanState { Normal, Stealth, Alert }
    public BatmanState currentState = BatmanState.Normal;

    public BatmobileController movement;

    public Light2D globalLight;

    public Light2D alertLightRed;
    public Light2D alertLightBlue;
    public Light2D normalLight;

    public AudioSource alarmAudio;

    private float blinkTimer;
    private bool redOn = true;

    void Start()
    {
        ApplyState();
    }

    void Update()
    {
        HandleInput();

        if (currentState == BatmanState.Alert)
        {
            HandleAlertBlinking();
        }
    }

    // inout is set based on pressed key
    void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.N))
            SetState(BatmanState.Normal);
        else if (Input.GetKeyDown(KeyCode.C))
            SetState(BatmanState.Stealth);
        else if (Input.GetKeyDown(KeyCode.Space))
            SetState(BatmanState.Alert);
    }

    void SetState(BatmanState newState)
    {
        if (currentState == newState) return;

        ExitState();
        currentState = newState;
        ApplyState();
    }

    void ApplyState()
    {
        if (currentState == BatmanState.Normal)
        {
            movement.normalSpeed = 5f;
            globalLight.intensity = 0.8f;
        }
        else if (currentState == BatmanState.Stealth)
        {
            movement.normalSpeed = 2.5f;
            globalLight.intensity = 0.6f;
        }
        else if (currentState == BatmanState.Alert)
        {
            alarmAudio.Play();
            alertLightRed.enabled = true; //starts by turning red on, HandleAlertBlinking will manage the rest
            alertLightBlue.enabled = false;
        }
    }

    void ExitState()
    {
        if (currentState == BatmanState.Alert)
        {
            alarmAudio.Stop();
            alertLightRed.enabled = false;
            alertLightBlue.enabled = false;
        }
    }

    void HandleAlertBlinking()
    {
        blinkTimer += Time.deltaTime;

        if (blinkTimer >= 0.3f)
        {
            blinkTimer = 0f;
            redOn = !redOn;

            alertLightRed.enabled = redOn;
            alertLightBlue.enabled = !redOn;
        }
    }
}
