using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMove : MonoBehaviour
{
    [SerializeField] private InputActionReference move; // Move 액션 (Inspector에서 연결)
    [SerializeField] private InputActionReference dash; // Jump 액션 = Space (Inspector에서 연결)
    [SerializeField] private float speed = 6f;          // 이동 속도
    [SerializeField] private float limitX = 8f;         // 좌우로 갈 수 있는 한계
    [SerializeField] private float limitY = 4.5f;       // 위아래로 갈 수 있는 한계

    [Header("대시")]
    [SerializeField] private float dashSpeed = 20f;     // 대시 중 속도
    [SerializeField] private float dashTime = 0.2f;     // 대시 지속 시간(초)
    [SerializeField] private float dashCooldown = 1.5f; // 다음 대시까지 기다리는 시간(초)

    private float dashTimer;     // 남은 대시 시간
    private float cooldownTimer; // 남은 쿨타임
    private Vector2 dashDir;     // 대시 방향
    private SpriteRenderer sr;   // 색을 바꿀 그림 컴포넌트

    public bool IsDashing => dashTimer > 0f;      // 대시 중이면 무적
    public float CooldownLeft => cooldownTimer;   // UI 표시용

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        move.action.Enable(); // 입력을 읽기 시작
        dash.action.Enable();
    }

    void OnDisable()
    {
        move.action.Disable();
        dash.action.Disable();
    }

    void Update()
    {
        if (Time.timeScale == 0f) return; // 시작 전·일시정지·게임오버면 아무것도 안 함

        Vector2 input = move.action.ReadValue<Vector2>(); // 방향키/WASD → (x, y)

        // 쿨타임 줄이기
        if (cooldownTimer > 0f) cooldownTimer -= Time.deltaTime;

        // Space를 눌렀고, 움직이는 중이고, 쿨타임이 끝났으면 대시 시작
        if (dash.action.WasPressedThisFrame() && input != Vector2.zero && cooldownTimer <= 0f)
        {
            dashDir = input.normalized;
            dashTimer = dashTime;
            cooldownTimer = dashCooldown;
        }

        if (IsDashing)
        {
            // 대시 중: 정해 둔 방향으로 빠르게 이동
            transform.position += (Vector3)(dashDir * dashSpeed * Time.deltaTime);
            dashTimer -= Time.deltaTime;
        }
        else
        {
            // 평소: 입력 방향으로 이동
            transform.position += (Vector3)(input * speed * Time.deltaTime);
        }

        // 대시 중엔 반투명하게 (무적이라는 표시)
        Color c = sr.color;
        c.a = IsDashing ? 0.4f : 1f;
        sr.color = c;

        // 위치를 범위 안으로 잘라서 화면 밖으로 못 나가게 함
        Vector3 pos = transform.position;
        pos.x = Mathf.Clamp(pos.x, -limitX, limitX);
        pos.y = Mathf.Clamp(pos.y, -limitY, limitY);
        transform.position = pos;
    }
}
