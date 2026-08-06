using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float delayTime;
    private AudioSource audioSource;
    [SerializeField] private AudioClip sfxExplode;
    [SerializeField] private AudioClip sfxSuccess;
    [SerializeField] private ParticleSystem vfxExplode;
    [SerializeField] private ParticleSystem vfxSuccess;


    private bool isControllable = true;
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (Keyboard.current.lKey.wasPressedThisFrame)
        {
            LoadNextLevel();
        }
        if (Keyboard.current.cKey.wasPressedThisFrame)
        {
            isControllable = !isControllable;
        }
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Application.Quit();
        }
    }
    void OnCollisionEnter(Collision collision)
    {
        if (!isControllable)
        {
            return;
        }
        switch (collision.gameObject.tag)
        {
            case "Friendly":
                Debug.Log(collision.gameObject.name);
                break;
            case "Finish":
                Debug.Log("Level completed");
                StartFinishSequence();
                break;
            default:
                Debug.Log("Explode");
                StartCrashSequence();
                break;

        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Fuel"))
        {
            Destroy(other.gameObject);
        }
    }

    private void StartFinishSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(sfxSuccess);
        vfxSuccess.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("LoadNextLevel", delayTime);
    }

    private void StartCrashSequence()
    {
        isControllable = false;
        audioSource.Stop();
        audioSource.PlayOneShot(sfxExplode);
        vfxExplode.Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadScene", delayTime);
    }

    private void LoadNextLevel()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        int nextIndex = currentScene + 1;

        if (currentScene == SceneManager.sceneCountInBuildSettings - 1)
        {
            nextIndex = 0;
        }

        SceneManager.LoadScene(nextIndex);
    }

    private void ReloadScene()
    {
        int currentScene = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentScene);
    }
}
