using UnityEngine;

namespace RunLight.Player
{
    // 掛在攝影機物件上。LateUpdate 偵測攝影機是否進入幾何體，若是則往安全位置推回。
    public class CameraCollision : MonoBehaviour
    {
        [SerializeField] private float checkRadius = 0.15f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private Camera _cam;

        private void Start()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null) _cam = GetComponentInChildren<Camera>();
        }

        private void LateUpdate()
        {
            if (_cam == null) return;

            // 多次迭代確保完全推出
            for (int iter = 0; iter < 3; iter++)
            {
                var overlaps = Physics.OverlapSphere(
                    transform.position, checkRadius, collisionMask, QueryTriggerInteraction.Ignore);

                bool anyPush = false;
                foreach (var col in overlaps)
                {
                    if (col.transform.IsChildOf(transform.root)) continue;

                    Vector3 closest = col.ClosestPoint(transform.position);
                    Vector3 diff    = transform.position - closest;
                    float   dist    = diff.magnitude;
                    float   depth   = checkRadius - dist;
                    if (depth <= 0f) continue;

                    if (dist < 0.0001f)
                    {
                        // 完全在幾何體中心，直接往下推
                        transform.position += Vector3.down * checkRadius;
                    }
                    else if (col.bounds.Contains(transform.position))
                    {
                        // 攝影機中心在碰撞體「內部」（例如穿進了天花板）
                        // ClosestPoint 返回的是最近表面（通常是天花板底面，位置在攝影機下方）
                        // 正確做法：移到該面以外 checkRadius 距離的地方（往下穿出）
                        transform.position = closest - diff.normalized * checkRadius;
                    }
                    else
                    {
                        // 攝影機球體從外部觸碰表面：往遠離表面的方向推
                        transform.position += diff.normalized * depth;
                    }

                    anyPush = true;
                }

                if (!anyPush) break;
            }
        }
    }
}
