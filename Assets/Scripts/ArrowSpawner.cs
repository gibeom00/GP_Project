using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    [SerializeField] private Arrow arrowPrefab;            // 찍어낼 화살 프리팹
    [SerializeField] private Transform player;             // 조준할 대상
    [SerializeField] private GameController gameController; // 버틴 시간을 읽어 올 곳
    [SerializeField] private float edgeX = 10f;            // 화면 왼쪽/오른쪽 바깥 위치
    [SerializeField] private float edgeY = 6f;             // 화면 위/아래 바깥 위치

    [Header("난이도")]
    [SerializeField] private float startInterval = 1f;   // 처음 생성 간격(초)
    [SerializeField] private float minInterval = 0.25f;  // 가장 짧은 생성 간격
    [SerializeField] private float startSpeed = 4f;      // 처음 화살 속도
    [SerializeField] private float maxSpeed = 10f;       // 가장 빠른 화살 속도
    [SerializeField] private float rampTime = 60f;       // 이 시간(초)에 최고 난이도 도달

    private float timer;

    void Update()
    {
        timer += Time.deltaTime; // 지난 시간을 더해 감
        if (timer >= CurrentInterval())
        {
            timer = 0f;
            Spawn();
        }
    }

    // 0(시작) ~ 1(최고 난이도) 사이의 진행도
    float Difficulty()
    {
        return Mathf.Clamp01(gameController.SurvivalTime / rampTime);
    }

    // 진행도에 따라 간격은 줄고, 속도는 늘어남
    float CurrentInterval() => Mathf.Lerp(startInterval, minInterval, Difficulty());
    float CurrentSpeed() => Mathf.Lerp(startSpeed, maxSpeed, Difficulty());

    void Spawn()
    {
        Vector2 spawnPos = GetRandomEdgePosition();

        // 화살을 spawnPos 위치에 만들어냄
        Arrow arrow = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);

        // (Player 위치 - 생성 위치) = Player를 향하는 방향
        Vector2 direction = (Vector2)player.position - spawnPos;
        arrow.SetDirection(direction);
        arrow.SetSpeed(CurrentSpeed());
    }

    // 화면 바깥 네 변 중 한 곳의 무작위 위치
    Vector2 GetRandomEdgePosition()
    {
        int side = Random.Range(0, 4); // 0, 1, 2, 3 중 하나

        switch (side)
        {
            case 0:  return new Vector2(-edgeX, Random.Range(-edgeY, edgeY)); // 왼쪽
            case 1:  return new Vector2(edgeX, Random.Range(-edgeY, edgeY));  // 오른쪽
            case 2:  return new Vector2(Random.Range(-edgeX, edgeX), edgeY);  // 위
            default: return new Vector2(Random.Range(-edgeX, edgeX), -edgeY); // 아래
        }
    }
}
