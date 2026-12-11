using UnityEngine;

public class Moving : MonoBehaviour
{
    Vector3 startPos;
    Vector3 endPos;
    float movementFactor;
    [SerializeField] private Vector3 movementVector;
    [SerializeField] float speed = 1.0f;
    [SerializeField] bool shouldRotate = false;
    [SerializeField] float rotationSpeed = 50f;
    [SerializeField] Vector3 rotationAxis = Vector3.right;

    void Start()
    {
        startPos = transform.position;
        endPos = startPos + movementVector;
    }

    void Update()
    {
        MovePlatform();

        if (shouldRotate)
        {
            RotatePlatform();
        }
    }

    void MovePlatform()
    {
        movementFactor = Mathf.PingPong(Time.time * speed, 1);
        transform.position = Vector3.Lerp(startPos, endPos, movementFactor);
    }

    void RotatePlatform()
    {
        transform.Rotate(rotationAxis * rotationSpeed * Time.deltaTime);
    }
}
