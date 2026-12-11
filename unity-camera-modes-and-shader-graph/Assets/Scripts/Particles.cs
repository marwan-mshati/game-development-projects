using UnityEngine;
using TMPro;
using System.Collections;

public class Particles : MonoBehaviour
{
    [SerializeField] private ParticleSystem particleSystemToPlay;
    [SerializeField] private GameObject messageText;
    [SerializeField] private float messageDuration = 2f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (particleSystemToPlay != null)
            {
                particleSystemToPlay.Play();
                Debug.Log("Particle system played!");
            }
            else
            {
                Debug.LogWarning("No ParticleSystem assigned in the inspector!");
            }

            if (messageText != null)
            {
                messageText.SetActive(true);
                StartCoroutine(HideMessageAfterDelay());
            }
        }
    }

    private IEnumerator HideMessageAfterDelay()
    {
        yield return new WaitForSeconds(messageDuration);
        messageText.SetActive(false);
    }
}
