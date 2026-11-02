using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private InputActionReference move; // Move 액션 (Inspector에서 연결)
    [SerializeField] private float speed = 6f;          // 이동 속도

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
    }
}
