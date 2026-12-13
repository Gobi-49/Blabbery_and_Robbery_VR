using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class Wire : MonoBehaviour
{
    private Transform anchor;
    private Transform plug;
    private LineRenderer line;

    [SerializeField] private int segments = 30;
    [SerializeField] private float sag = 0.05f;
    [SerializeField] private float width = 0.008f;

    public void Initialize(Transform anchor, Transform plug, Material material)
    {
        this.anchor = anchor;
        this.plug = plug;

        line = GetComponent<LineRenderer>();

        line.sharedMaterial = material;
        line.useWorldSpace = true;
        line.positionCount = segments + 1;

        line.startWidth = width;
        line.endWidth = width;

        line.numCapVertices = 4;
        line.numCornerVertices = 4;

        UpdateWire();
    }

    private void LateUpdate()
    {
        if (anchor == null || plug == null)
            return;

        UpdateWire();
    }

    private void UpdateWire()
    {
        Vector3 start = anchor.position;
        Vector3 end = plug.position;

        Vector3 middle = (start + end) / 2f;
        middle += Vector3.down * sag;

        for (int i = 0; i <= segments; i++)
        {
            float t = (float)i / segments;

            Vector3 a = Vector3.Lerp(start, middle, t);
            Vector3 b = Vector3.Lerp(middle, end, t);

            Vector3 point = Vector3.Lerp(a, b, t);

            line.SetPosition(i, point);
        }
    }
}