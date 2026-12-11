using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.Events;

public class Movement : MonoBehaviour
{
    // Events
    public UnityEvent onFuelEmpty;
    public UnityEvent onFuelRefilled;
    public UnityEvent<float> onFuelChanged;  // Sends current fuel percentage

    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float thrustStrength = 100f;
    [SerializeField] float rotationStrength = 100f;
    [SerializeField] float fuel = 100f;
    [SerializeField] float currentFuel;
    [SerializeField] float fuelConsumptionRate = 10f;
    [SerializeField] public List<AudioClip> clips;
    [SerializeField] public List<ParticleSystem> particleSystems;


    public AudioSource audioSource;
    Rigidbody rb;


    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
        currentFuel = fuel;
    }

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();

    }

    private void FixedUpdate()
    {
        ProcessingThrust();
        ProcessingRotation();
    }

    private void ProcessingThrust()
    {
        if (thrust.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }

    private void ProcessingRotation()
    {
        float rotationInput = rotation.ReadValue<float>();
        if (rotationInput < 0)
        {
            StartRotationLeft();

        }
        else if (rotationInput > 0)
        {
            StartRotationRight();

        }
        else
        {
            StopRotation();
        }

    }

    private void StopThrusting()
    {
        audioSource.Stop();
        particleSystems[0].Stop();
    }

    private void StartThrusting()
    {
        rb.AddRelativeForce(Vector3.up * thrustStrength * Time.fixedDeltaTime);
        UseFuel(fuelConsumptionRate * Time.fixedDeltaTime);
        if (!audioSource.isPlaying)
        {
            audioSource.PlayOneShot(clips[0]);
        }
        if (!particleSystems[0].isPlaying)
        {
            particleSystems[0].Play();
        }
    }
    private void StopRotation()
    {
        particleSystems[1].Stop();
        particleSystems[2].Stop();
    }

    private void StartRotationRight()
    {
        ApplyRotation(-rotationStrength);
        if (!particleSystems[2].isPlaying)
        {
            particleSystems[1].Stop();
            particleSystems[2].Play();
        }
    }

    private void StartRotationLeft()
    {
        ApplyRotation(rotationStrength);
        if (!particleSystems[1].isPlaying)
        {
            particleSystems[2].Stop();
            particleSystems[1].Play();
        }
    }

    private void ApplyRotation(float rotationThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.fixedDeltaTime);
        rb.freezeRotation = false;

    }
    void UseFuel(float FuelLoseRate)
    {
        currentFuel -= FuelLoseRate;
        currentFuel = Mathf.Max(0, currentFuel);
        onFuelChanged?.Invoke(currentFuel / fuel);  // Send fuel percentage
        if (currentFuel == 0)
        {
            thrust.Disable();
            onFuelEmpty?.Invoke();
        }
    }
    public void Refill()
    {
        currentFuel = fuel;
        thrust.Enable();
        onFuelRefilled?.Invoke();
        onFuelChanged?.Invoke(1f);  // Send 100% fuel level
    }

    public float GetFuelPercentage()
    {
        return currentFuel / fuel;
    }
}


