using UnityEngine;
using UnityEngine.InputSystem; // For new Input System

public class CameraShake : MonoBehaviour
{
    [Header("Shake Settings")]
    public float shakeDuration = 0.3f;
    public float shakeMagnitude = 0.2f;
    public float dampingSpeed = 1.0f;

    [Header("Object to Show")]
    public GameObject objectToShow; // Drag your empty GameObject here in Inspector

    private Vector3 initialPosition;
    private float currentShakeDuration = 0f;

    void Start()
    {
        initialPosition = transform.localPosition;

        // Hide object at start
        if (objectToShow != null)
            objectToShow.SetActive(false);
    }

    void Update()
    {
        // When E is pressed
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            TriggerShake();

            if (objectToShow != null)
                objectToShow.SetActive(true); // Show the object
        }

        if (currentShakeDuration > 0)
        {
            transform.localPosition = initialPosition + Random.insideUnitSphere * shakeMagnitude;
            currentShakeDuration -= Time.deltaTime * dampingSpeed;
        }
        else
        {
            currentShakeDuration = 0f;
            transform.localPosition = initialPosition;
        }
    }

    public void TriggerShake()
    {
        currentShakeDuration = shakeDuration;
    }
}
