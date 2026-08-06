using UnityEngine;
using UnityEngine.InputSystem;
public class Movement : MonoBehaviour
{
    [SerializeField] private InputAction thrust;
    [SerializeField] private InputAction rotation;
    [SerializeField] private ParticleSystem vfxMainThruster;
    [SerializeField] private ParticleSystem vfxRightThruster;
    [SerializeField] private ParticleSystem vfxLeftThruster;

    private Rigidbody rb;
    private AudioSource audioSource;
    [SerializeField] private AudioClip sfxThrust;


    [SerializeField] private float thrustPower;
    [SerializeField] private float rotationPower;

    void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        ProcessThrust();
    }

    void Update()
    {
        ProcessRotation();
    }

    private void ProcessRotation()
    {
        float rotationValue = rotation.ReadValue<float>();
        if (rotationValue != 0)
        {
            rb.freezeRotation = true;
            transform.Rotate(rotationValue * Vector3.forward * rotationPower * Time.deltaTime);
            rb.freezeRotation = false;
        }
        else
        {
            vfxRightThruster.Stop();
            vfxLeftThruster.Stop();
        }
        if (rotationValue == 1)
        {
            vfxLeftThruster.Play();
        }
        if (rotationValue == -1)
        {
            vfxRightThruster.Play();
        }


    }

    private void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(sfxThrust);
            }
            if (!vfxMainThruster.isPlaying)
            {
                vfxMainThruster.Play();
            }
            rb.AddRelativeForce(Vector3.up * thrustPower * Time.deltaTime);
        }
        else
        {
            audioSource.Stop();
            vfxMainThruster.Stop();
        }
    }


}
