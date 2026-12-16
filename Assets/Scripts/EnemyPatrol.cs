using UnityEngine;

public class EnemyPatrol : MonoBehaviour
{
    public float speed = 1.5f;
    public LayerMask groundLayer;
    public float wallCheckDistance = 0.6f;
    public float edgeCheckDistance = 1f;
    public float edgeOffset = 0.5f;
    int direction = 1;

    void Update()
    {
        transform.Translate(Vector2.right * direction * speed * Time.deltaTime, Space.World);

        Vector2 pos = transform.position;
        bool wall = Physics2D.Raycast(pos, Vector2.right * direction, wallCheckDistance, groundLayer);
        Vector2 edgeOrigin = pos + Vector2.right * direction * edgeOffset;
        bool ground = Physics2D.Raycast(edgeOrigin, Vector2.down, edgeCheckDistance, groundLayer);

        if (wall || !ground) direction *= -1;

        Vector3 s = transform.localScale;
        s.x = Mathf.Abs(s.x) * direction;
        transform.localScale = s;
    }
}