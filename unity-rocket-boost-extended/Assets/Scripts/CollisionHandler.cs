using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

public class CollisionHandler : MonoBehaviour
{
    [SerializeField] float levelLoadDelay = 4f;
    [SerializeField] bool isControllable = true;
    [SerializeField] bool isCollidable = true;
    [SerializeField] public List<ParticleSystem> particleSystems;

    // Reference variables
    private Movement movement;
    private AudioSource audioSource;
    private GameObject scoreManagerObject;

    private void Start()
    {
        movement = GetComponent<Movement>();
        audioSource = GetComponent<AudioSource>();

        // Find the ScoreManager
        scoreManagerObject = GameObject.Find("ScoreManager");

        // Subscribe to movement events
        if (movement != null)
        {
            movement.onFuelEmpty.AddListener(OnFuelEmpty);
            movement.onFuelRefilled.AddListener(OnFuelRefilled);
        }
    }

    private void Update()
    {
        RespondToDebugKeys();
    }

    private void OnDestroy()
    {
        // Unsubscribe from events when destroyed
        if (movement != null)
        {
            movement.onFuelEmpty.RemoveListener(OnFuelEmpty);
            movement.onFuelRefilled.RemoveListener(OnFuelRefilled);
        }
    }

    private void OnFuelEmpty()
    {
        Debug.Log("Out of fuel!");
        // Add any fuel empty specific behavior here
    }

    private void OnFuelRefilled()
    {
        Debug.Log("Fuel tank refilled!");
        // Add any refill specific behavior here (like particles or sounds)
    }

    private void OnCollisionEnter(Collision other)
    {
        if (!isControllable || !isCollidable) { return; }

        switch (other.gameObject.tag)
        {
            case "Finish":
                SuccessSequence();
                break;
            case "Respawn":
                Debug.Log("This is the spawn point.");
                break;
            case "Fuel":
                movement.Refill();  // This is still okay as it's a public API
                break;
            default:
                CrashSequence();
                break;
        }
    }

    private void SuccessSequence()
    {
        isControllable = false;
        movement.audioSource.Stop();
        foreach (var ps in movement.particleSystems)
        {
            ps.Stop();
        }
        // Play success sound (index 1 in clips array)
        movement.audioSource.PlayOneShot(movement.clips[1]);
        particleSystems[0].Play();
        GetComponent<Movement>().enabled = false;

        // Calculate score for completed level
        if (scoreManagerObject != null)
        {
            // We use SendMessage to avoid direct type references that could cause errors
            scoreManagerObject.SendMessage("CalculateLevelScore", null, SendMessageOptions.DontRequireReceiver);
        }

        Invoke("NextLevel", levelLoadDelay);
    }

    void CrashSequence()
    {
        isControllable = false;
        movement.audioSource.Stop();
        foreach (var ps in movement.particleSystems)
        {
            ps.Stop();
        }
        // Play crash sound (index 2 in clips array)
        movement.audioSource.PlayOneShot(movement.clips[2]);
        particleSystems[1].Play();
        GetComponent<Movement>().enabled = false;
        Invoke("ReloadLevel", levelLoadDelay);
    }

    void NextLevel()
    {
        int nextLevelIndex = SceneManager.GetActiveScene().buildIndex + 1;
        if (nextLevelIndex < SceneManager.sceneCountInBuildSettings)
        {
            // Reset timer for the next level
            if (scoreManagerObject != null)
            {
                scoreManagerObject.SendMessage("ResetLevelTimer", null, SendMessageOptions.DontRequireReceiver);
            }

            SceneManager.LoadScene(nextLevelIndex);
        }
        else
        {
            Debug.Log("No more levels. Restarting from the beginning.");

            // Reset score when game is completed
            if (scoreManagerObject != null)
            {
                scoreManagerObject.SendMessage("ResetScore", null, SendMessageOptions.DontRequireReceiver);
            }

            SceneManager.LoadScene(0);
        }
    }

    void ReloadLevel()
    {
        int currentSceneIndex = SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(currentSceneIndex);
    }

    void RespondToDebugKeys()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            NextLevel();
        }
        else if (Input.GetKeyDown(KeyCode.C))
        {
            isCollidable = !isCollidable;
            Debug.Log("Collisions are " + (isCollidable ? "enabled" : "disabled"));
        }
        else if (Input.GetKeyDown(KeyCode.R))
        {
            ReloadLevel();
            Debug.Log("Restarting current level");
        }
        else if (Input.GetKeyDown(KeyCode.F))
        {
            movement.Refill();
            Debug.Log("Fuel tank refilled");
        }
    }
}

