using UnityEngine;

public class Arrow : MonoBehaviour
{
    [SerializeField] private float speed = 5f; // 화살 속도

    private Vector2 direction = Vector2.left;  // 날아가는 방향

    // 만들어진 직후에 방향을 정해줌
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;   // 길이를 1로 맞춤 (방향만 남김)
        transform.right = direction;  // 화살 머리가 날아가는 쪽을 보게 돌림
    }

    // 난이도에 따라 속도를 바꿀 때 사용
    public void SetSpeed(float newSpeed)
    {
        speed = newSpeed;
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        // 화면 밖으로 멀리 나가면 제거
        Vector3 pos = transform.position;
        if (Mathf.Abs(pos.x) > 15f || Mathf.Abs(pos.y) > 10f)
        {
            Destroy(gameObject);
        }
    }
}
