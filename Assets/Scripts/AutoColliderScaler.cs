using UnityEngine;

public class AutoColliderScaler : MonoBehaviour
{
    private CircleCollider2D circleCollider;
    private Vector3 lastScale;

    void Start()
    {
        circleCollider = GetComponent<CircleCollider2D>();

        if (circleCollider == null)
        {
            Debug.LogError("AutoColliderScaler не може да најде CircleCollider2D!");
            return;
        }

        // Прилагоди го collider-от на почеток
        UpdateColliderSize();
        lastScale = transform.localScale;
    }

    void Update()
    {
        // Провери дали scale-от се променил
        if (transform.localScale != lastScale)
        {
            UpdateColliderSize();
            lastScale = transform.localScale;
        }
    }

    void UpdateColliderSize()
    {
        if (circleCollider == null) return;

        // Земи го максималниот scale (обично X и Y се исти)
        float maxScale = Mathf.Max(transform.localScale.x, transform.localScale.y);

        
        // Стандардниот radius е 0.5, така што го множиме со scale
        circleCollider.radius = 0.5f;

        Debug.Log($"Collider Radius прилагоден за scale {maxScale}: Radius = {circleCollider.radius}");
    }

    // Визуелизација во Scene view
    void OnDrawGizmosSelected()
    {
        if (circleCollider != null)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, circleCollider.radius * Mathf.Max(transform.localScale.x, transform.localScale.y));
        }
    }
}