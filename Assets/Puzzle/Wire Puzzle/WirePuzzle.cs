using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class WirePuzzle : MonoBehaviour
{
    [Header("Hierarchy")]
    [SerializeField] private Transform plugs;
    [SerializeField] private Transform wireAnchors;
    [SerializeField] private Transform sockets;

    [Header("Material")]
    [SerializeField] private Material baseMaterial;

    [Header("Puzzle Completion")]
    [SerializeField] private UnityEvent onPuzzleCompleted;

    private List<WireConnection> connections = new List<WireConnection>();

    private bool puzzleCompleted = false;

    private List<Material> materials = new List<Material>();

    private void Start()
    {
        GeneratePuzzle();
    }

    private void GeneratePuzzle()
    {
        if (plugs == null || wireAnchors == null || sockets == null || baseMaterial == null)
        {
            Debug.LogError("Missing puzzle references!");
            return;
        }

        int count = sockets.childCount;

        if (count == 0 || count != wireAnchors.childCount || count != sockets.childCount)
        {
            Debug.LogError("Puzzle object counts don't match!");
            return;
        }

        GameObject cables = new GameObject("Cables");
        cables.transform.SetParent(transform, false);

        float startingHue = Random.value;

        int[] socketOrder = new int[count];

        for (int i = 0; i < count; i++)
        {
            socketOrder[i] = i;
        }

        Shuffle(socketOrder);

        for (int i = 0; i < count; i++)
        {
            // Generate a random distinct colour.
            float hue = Mathf.Repeat(
                startingHue + (float)i / count, 1f
            );

            Color color = Color.HSVToRGB(
                hue, 0.85f, 1f
            );

            // Create a new material.
            Material material = new Material(baseMaterial);

            material.name = "WireMaterial_" + i;
            material.color = color;

            materials.Add(material);

            // Retrieve objects from the hierarchy.
            Transform anchor = wireAnchors.GetChild(i);
            Transform plug = plugs.GetChild(i);

            Transform socket =
                sockets.GetChild(socketOrder[i]);

            // Assign matching colours and IDs.
            SetupPiece(anchor, i, material);
            SetupPiece(plug, i, material);
            SetupPiece(socket, i, material);

            WireConnection connection = plug.GetComponent<WireConnection>();

            if (connection == null)
            {
                connection = plug.gameObject.AddComponent<WireConnection>();
            }

            connection.Initialize(this, sockets);

            connections.Add(connection);

            // Create the cable.
            GameObject cable = new GameObject("Wire_" + i);

            cable.transform.SetParent(
                cables.transform, false
            );

            Wire wire = cable.AddComponent<Wire>();

            wire.Initialize(anchor, plug, material);
        }
    }

    public void CheckPuzzleCompletion()
    {
        if (puzzleCompleted || connections.Count == 0)
            return;

        int connectedCount = 0;

        foreach (WireConnection connection in connections)
        {
            if (connection.IsConnected)
            {
                connectedCount++;
            }
        }

        Debug.Log("Connected: " + connectedCount + "/" + connections.Count);

        if (connectedCount == connections.Count)
        {
            puzzleCompleted = true;

            Debug.Log("WIRE PUZZLE COMPLETED!");

            onPuzzleCompleted?.Invoke();
        }
    }

    private void SetupPiece(
        Transform target, int id, Material material)
    {
        WirePiece piece = target.GetComponent<WirePiece>();

        if (piece == null)
        {
            piece = target.gameObject.AddComponent<WirePiece>();
        }

        piece.Initialize(id, material);
    }

    private void Shuffle(int[] array)
    {
        for (int i = array.Length - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            int temp = array[i];
            array[i] = array[randomIndex];
            array[randomIndex] = temp;
        }
    }

    private void OnDestroy()
    {
        foreach (Material material in materials)
        {
            Destroy(material);
        }
    }
}
