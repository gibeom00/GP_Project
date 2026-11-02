using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private InputActionReference move; // Move 액션 (Inspector에서 연결)
    [SerializeField] private float speed = 6f;          // 이동 속도
    [SerializeField] private float limitX = 8f;         // 좌우로 갈 수 있는 한계
    [SerializeField] private float limitY = 4.5f;       // 위아래로 갈 수 있는 한계

    void OnEnable()
    {
        move.action.Enable(); // 입력을 읽기 시작
    }

    void OnDisable()
    {
        move.action.Disable();
    }

    void Update()
    {
        Vector2 input = move.action.ReadValue<Vector2>(); // 방향키/WASD → (x, y)
        transform.position += (Vector3)(input * speed * Time.deltaTime);

        // 위치를 범위 안으로 잘라서 화면 밖으로 못 나가게 함
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
        pos.y = Mathf.Clamp(pos.y, -limitY, limitY);
        transform.position = pos;
    }
}
