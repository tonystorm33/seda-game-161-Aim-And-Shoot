using UnityEngine;

public class BulletGate : MonoBehaviour
{
    public int bonusBullets = 3;

    public void TriggerGate()
    {
        GameManager.instance.AddBullet(bonusBullets);
        Destroy(gameObject); // 用过就消失
    }
}
