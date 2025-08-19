using UnityEngine;

[RequireComponent(typeof(LineRenderer))]
public class AimLineReflect : MonoBehaviour
{
    public Transform firePoint;
    public float maxDistance = 50f;
    public int maxReflections = 5;

    private LineRenderer line;
    [Tooltip("选择需要检测的层（比如 Enemy、Wall），不要勾 Bullet 层")]
    public LayerMask hitMask;

    void Start()
    {
        line = GetComponent<LineRenderer>();
        line.material = new Material(Shader.Find("Sprites/Default"));
        line.startColor = Color.red;
        line.endColor = Color.red;
        line.startWidth = 0.05f;
        line.endWidth = 0.02f;
    }

    void Update()
    {
        DrawReflectLine();
    }

    void DrawReflectLine()
    {
        Vector3 startPos = firePoint.position;
        Vector3 direction = firePoint.forward;

        line.positionCount = 1;
        line.SetPosition(0, startPos);

        for (int i = 0; i < maxReflections; i++)
        {
            if (Physics.Raycast(startPos, direction, out RaycastHit hit, maxDistance, hitMask))
            {
                line.positionCount++;
                line.SetPosition(line.positionCount - 1, hit.point);

                // 🟥 碰到敌人（Target）就停止，不再反射
                if (hit.collider.CompareTag("Target"))
                {
                    break;
                }

                // ✅ 继续反射（比如墙）
                startPos = hit.point;
                direction = Vector3.Reflect(direction, hit.normal);
            }
            else
            {
                // 没碰到物体，画到最大长度
                line.positionCount++;
                line.SetPosition(line.positionCount - 1, startPos + direction * maxDistance);
                break;
            }
        }
    }
}
