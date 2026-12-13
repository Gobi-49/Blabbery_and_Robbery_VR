using UnityEngine;
using Valve.VR.InteractionSystem;
using System.Collections;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(Interactable))]
[RequireComponent(typeof(Throwable))]
public class WireConnection : MonoBehaviour
{
    [Header("Connection Settings")]
    [SerializeField] private float snapDistance = 0.06f;

    private WirePuzzle puzzleManager;
    private Transform sockets;

    private WirePiece wirePiece;
    private Rigidbody rb;
    private Throwable throwable;
    private Interactable interactable;

    private Transform originalParent;
    private Vector3 originalPosition;
    private Quaternion originalRotation;
    private Vector3 originalScale;

    public bool IsConnected { get; private set; }

    public void Initialize(WirePuzzle manager, Transform socketParent)
    {
        puzzleManager = manager;
        sockets = socketParent;

        wirePiece = GetComponent<WirePiece>();
        rb = GetComponent<Rigidbody>();
        throwable = GetComponent<Throwable>();
        interactable = GetComponent<Interactable>();

        // Store the starting transform.
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
        originalRotation = transform.localRotation;
        originalScale = transform.localScale;
    }

    private void OnDetachedFromHand(Hand hand)
    {
        if (IsConnected)
            return;

        StartCoroutine(CheckConnection());
    }

    private IEnumerator CheckConnection()
    {
        // Wait for SteamVR to finish detaching.
        yield return null;

        // Prevent snapping if another hand
        // has already grabbed the plug.
        if (interactable.attachedToHand != null)
            yield break;

        Transform closestSocket = null;
        float closestDistance = snapDistance;

        foreach (Transform socket in sockets)
        {
            float distance = Vector3.Distance(
                transform.position,
                socket.position
            );

            if (distance <= closestDistance)
            {
                closestDistance = distance;
                closestSocket = socket;
            }
        }

        if (closestSocket != null)
        {
            WirePiece socketPiece =
                closestSocket.GetComponent<WirePiece>();

            if (socketPiece != null &&
                socketPiece.wireID == wirePiece.wireID)
            {
                Connect(closestSocket);
                yield break;
            }
        }

        ReturnToOrigin();
    }

    private void Connect(Transform socket)
    {
        IsConnected = true;

        StopPhysics();

        transform.SetParent(originalParent, false);

        transform.localScale = originalScale;

        transform.SetPositionAndRotation(
            socket.position,
            socket.rotation
        );

        throwable.enabled = false;
        interactable.enabled = false;

        Debug.Log("Connected wire: " + wirePiece.wireID);

        puzzleManager.CheckPuzzleCompletion();

        transform.GetComponent<Interactable>().enabled = false;
    }

    private void ReturnToOrigin()
    {
        StopPhysics();

        transform.SetParent(originalParent);

        transform.localPosition = originalPosition;
        transform.localRotation = originalRotation;
        transform.localScale = originalScale;

        Debug.Log("Plug returned to origin.");
    }

    private void StopPhysics()
    {
        if (!rb.isKinematic)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }

        rb.useGravity = false;
        rb.isKinematic = true;
    }
}