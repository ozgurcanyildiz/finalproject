using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private bool movingRight = true;

    [Header("Detection Settings")]
    [SerializeField] private float rayDistance = 1f;
    [SerializeField] private LayerMask obstacleLayer;

    [Header("Sensors")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform wallCheck;

    private void Update()
    {
        transform.Translate(Vector2.right * moveSpeed * Time.deltaTime);
        RaycastHit2D groundInfo = Physics2D.Raycast(groundCheck.position, Vector2.down, rayDistance, obstacleLayer);

        RaycastHit2D wallInfo = Physics2D.Raycast(wallCheck.position, transform.right, rayDistance, obstacleLayer);

        if (groundInfo.collider == false || wallInfo.collider == true)
        {
            Flip();
        }
    }

    private void Flip()
    {
        if (movingRight)
        {
            transform.eulerAngles = new Vector3(0, -180, 0);
            movingRight = false;
        }
        else
        {
            transform.eulerAngles = new Vector3(0, 0, 0);
            movingRight = true;
        }
    }

    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(groundCheck.position, groundCheck.position + Vector3.down * rayDistance);
        }

        if (wallCheck != null)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawLine(wallCheck.position, wallCheck.position + transform.right * rayDistance);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            // Eklemedim coop yaparým diye koydum
        }
    }
}