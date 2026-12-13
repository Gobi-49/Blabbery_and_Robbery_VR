using UnityEngine;

/// <summary>Rotește încet obiectul (antena satelit de pe acoperiș).</summary>
public class VanSpin : MonoBehaviour
{
    [SerializeField] private Vector3 axis = Vector3.up;
    [Tooltip("Grade pe secundă.")]
    [SerializeField] private float speed = 12f;

    private void Update()
    {
        transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}
