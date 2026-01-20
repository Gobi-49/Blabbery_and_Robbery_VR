using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField] public string doorPassword;

    public Animator animator;

    private void OnEnable()
    {
        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public void OpenDoor()
    {
        if (animator != null)
        {
            animator.Play("DoorOpen");
        }
    }
}
