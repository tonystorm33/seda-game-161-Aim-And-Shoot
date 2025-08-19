using UnityEngine;

public class Target : MonoBehaviour
{
    public void Hit()
    {
        GameManager.instance.TargetDestroyed();
        Destroy(gameObject);
    }
}
