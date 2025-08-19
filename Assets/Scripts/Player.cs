using UnityEngine;

public class Player : MonoBehaviour
{
    public Shooter shooter;
    public Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }
}
