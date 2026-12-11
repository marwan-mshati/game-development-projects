using UnityEngine;

public class PortalTeleport : MonoBehaviour
{
    public Transform teleportDestination;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.GetComponent<CharacterController>().enabled = false;
            other.transform.position = teleportDestination.position;
            other.GetComponent<CharacterController>().enabled = true;


            other.transform.rotation = teleportDestination.rotation;

            Debug.Log("Player teleported!");
        }
    }
}
