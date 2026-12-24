using UnityEngine;

namespace SpiderFrogStudios
{
    public class CheeseMovement : MonoBehaviour
    {
        private Camera mainCamera;
        private Vector2 currentTargetWorld;
        private bool wasFleeing;

        [SerializeField] private float moveSpeed = 3.5f;
        [SerializeField] private float fleeSpeed = 5f;
        [SerializeField] private float arrivalDistance = 0.1f;
        [SerializeField] private Transform ratHand;
        [SerializeField] private float fleeRadius = 3f;
        [SerializeField] private float viewportPadding = 0.08f;

        void Start()
        {
            mainCamera = Camera.main;
            PickRandomViewportTarget();
        }

        void FixedUpdate()
        {
            if (mainCamera == null) return;

            Vector2 cheesePos = transform.position;
            bool isFleeing = false;

            if (ratHand != null)
            {
                Vector2 offset = cheesePos - (Vector2)ratHand.position;
                float sqrDist = offset.sqrMagnitude;

                if (sqrDist < fleeRadius * fleeRadius)
                {
                    isFleeing = true;
                    Vector2 awayDir = sqrDist > 0.0001f ? offset.normalized : Vector2.right;
                    Vector2 viewportPos = WorldToViewport(cheesePos);
                    if (viewportPos.x < viewportPadding + 0.05f || viewportPos.x > 1f - viewportPadding - 0.05f ||
                        viewportPos.y < viewportPadding + 0.05f || viewportPos.y > 1f - viewportPadding - 0.05f)
                    {
                        Vector2 centerWorld = ViewportToWorld(new Vector2(0.5f, 0.5f));
                        Vector2 toCenter = (centerWorld - cheesePos).normalized;
                        awayDir = (awayDir + toCenter * 0.65f).normalized;
                    }

                    cheesePos += awayDir * fleeSpeed * Time.fixedDeltaTime;
                }
            }

            if (!isFleeing)
            {
                if (wasFleeing || Vector2.Distance(cheesePos, currentTargetWorld) < arrivalDistance)
                {
                    PickRandomViewportTarget();
                }

                cheesePos = Vector2.MoveTowards(cheesePos, currentTargetWorld, moveSpeed * Time.fixedDeltaTime);
            }

            wasFleeing = isFleeing;
            Vector2 clampedViewport = WorldToViewport(cheesePos);
            clampedViewport.x = Mathf.Clamp(clampedViewport.x, viewportPadding, 1f - viewportPadding);
            clampedViewport.y = Mathf.Clamp(clampedViewport.y, viewportPadding, 1f - viewportPadding);
            Vector2 finalPos = ViewportToWorld(clampedViewport);

            transform.position = new Vector3(finalPos.x, finalPos.y, transform.position.z);
        }

        void PickRandomViewportTarget()
        {
            float randomX = Random.Range(viewportPadding, 1f - viewportPadding);
            float randomY = Random.Range(viewportPadding, 1f - viewportPadding);
            currentTargetWorld = ViewportToWorld(new Vector2(randomX, randomY));
        }

        Vector2 WorldToViewport(Vector2 worldPos)
        {
            float camDepth = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);
            return mainCamera.WorldToViewportPoint(new Vector3(worldPos.x, worldPos.y, camDepth));
        }

        Vector2 ViewportToWorld(Vector2 viewportPos)
        {
            float camDepth = Mathf.Abs(transform.position.z - mainCamera.transform.position.z);
            return mainCamera.ViewportToWorldPoint(new Vector3(viewportPos.x, viewportPos.y, camDepth));
        }

        void OnDrawGizmosSelected()
        {
            if (ratHand == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(ratHand.position, fleeRadius);
        }
    }
}
