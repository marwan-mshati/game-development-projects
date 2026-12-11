using UnityEngine;
using System.Collections.Generic;

public class SimpleBarrowGrabDragger : MonoBehaviour
{
    [Header("Refs")]
    public Rigidbody rb;
    public Transform handleGrip;
    public Transform playerCamera;

    [Header("Toggle")]
    public KeyCode interactKey = KeyCode.E;
    public float maxGrabDistance = 2.2f;
    public bool requireFacing = true;
    [Range(0f, 1f)] public float facingDotMin = 0.2f;

    [Header("Spring Drag")]
    public float holdDistance = 1.1f;   // ↑ farther ahead so it doesn’t sit inside player
    public float spring = 1200f;        // stronger pull along ground
    public float damper = 140f;
    public float sideTorque = 90f;
    public float comYOffset = -0.35f;
    public float comZOffset = 0.10f;

    [Header("Quality of life")]
    public float sideOffset = 0.15f;    // small offset to the right so it’s not dead-center in you
    public float minPullDistance = 0.25f; // dead zone so it won’t yank when already close
    public bool ignorePlayerCollisionWhileHeld = true; // new

    [Header("Parking")]
    public float linearDampingReleased = 0.25f;
    public float angularDampingReleased = 0.35f;
    public float linearDampingHeld = 0.05f;
    public float angularDampingHeld = 0.15f;

    bool holding;
    readonly List<(Collider a, Collider b)> ignoredPairs = new();

    void Reset() { rb = GetComponent<Rigidbody>(); }

    void Start()
    {
        if (!rb) rb = GetComponent<Rigidbody>();
        rb.centerOfMass = new Vector3(0f, comYOffset, comZOffset);
        SetDamping(false);
    }

    void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            if (holding) Release();
            else if (CanGrab()) Grab();
        }
    }

    void FixedUpdate()
    {
        if (!holding || !playerCamera || !handleGrip) return;

        // Target point in front of the camera, slightly to the side
        Vector3 camF = playerCamera.forward; camF.y = 0f; camF.Normalize();
        Vector3 camR = playerCamera.right; camR.y = 0f; camR.Normalize();
        Vector3 targetPos = playerCamera.position + camF * holdDistance + camR * sideOffset;
        targetPos.y = handleGrip.position.y; // keep pull at handle height (no vertical yank)

        // Vector from handle to target; only pull along the ground plane
        Vector3 xWorld = targetPos - handleGrip.position;
        Vector3 xHoriz = Vector3.ProjectOnPlane(xWorld, Vector3.up);
        float dist = xHoriz.magnitude;
        if (dist < minPullDistance) return; // dead zone near the player

        Vector3 vAtPoint = rb.GetPointVelocity(handleGrip.position);
        Vector3 vHoriz = Vector3.ProjectOnPlane(vAtPoint, Vector3.up);

        Vector3 force = xHoriz.normalized * (spring * dist) - vHoriz * damper;
        rb.AddForceAtPosition(force, handleGrip.position, ForceMode.Force);

        // Gentle yaw alignment with camera facing
        float yaw = Vector3.SignedAngle(transform.forward, camF, Vector3.up) / 90f;
        rb.AddTorque(Vector3.up * (yaw * sideTorque), ForceMode.Force);
    }

    bool CanGrab()
    {
        if (!playerCamera || !handleGrip) return false;
        if (Vector3.Distance(playerCamera.position, handleGrip.position) > maxGrabDistance) return false;
        if (requireFacing)
        {
            Vector3 toHandle = (handleGrip.position - playerCamera.position).normalized;
            if (Vector3.Dot(playerCamera.forward, toHandle) < facingDotMin) return false;
        }
        return true;
    }

    void Grab()
    {
        holding = true;
        SetDamping(true);
        if (ignorePlayerCollisionWhileHeld) ToggleIgnorePlayerCollision(true);
    }

    void Release()
    {
        holding = false;
        SetDamping(false);
        if (ignorePlayerCollisionWhileHeld) ToggleIgnorePlayerCollision(false);
    }

    void SetDamping(bool held)
    {
        rb.linearDamping = held ? linearDampingHeld : linearDampingReleased;
        rb.angularDamping = held ? angularDampingHeld : angularDampingReleased;
    }

    void ToggleIgnorePlayerCollision(bool on)
    {
        // Find player colliders via the camera root
        var playerRoot = playerCamera ? playerCamera.root : null;
        if (!playerRoot) return;

        Collider[] cartCols = GetComponentsInChildren<Collider>();
        Collider[] playerCols = playerRoot.GetComponentsInChildren<Collider>();

        if (on)
        {
            ignoredPairs.Clear();
            foreach (var a in cartCols)
                foreach (var b in playerCols)
                {
                    if (!a || !b) continue;
                    if (Physics.GetIgnoreCollision(a, b)) continue;
                    Physics.IgnoreCollision(a, b, true);
                    ignoredPairs.Add((a, b));
                }
        }
        else
        {
            foreach (var pair in ignoredPairs)
            {
                if (pair.a && pair.b) Physics.IgnoreCollision(pair.a, pair.b, false);
            }
            ignoredPairs.Clear();
        }
    }
}
