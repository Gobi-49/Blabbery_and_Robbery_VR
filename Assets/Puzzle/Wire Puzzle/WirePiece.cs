using UnityEngine;

public class WirePiece : MonoBehaviour
{
    public int wireID;

    public void Initialize(int id, Material material)
    {
        wireID = id;

        GetComponent<Renderer>().sharedMaterial = material;
    }
}