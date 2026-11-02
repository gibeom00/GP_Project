using UnityEngine;

public class ArrowSpawner : MonoBehaviour
{
    [SerializeField] private Arrow arrowPrefab;   // 찍어낼 화살 프리팹
    [SerializeField] private Transform player;    // 조준할 대상
    [SerializeField] private float interval = 1f; // 화살 생성 간격(초)
    [SerializeField] private float edgeX = 10f;   // 화면 왼쪽/오른쪽 바깥 위치
    [SerializeField] private float edgeY = 6f;    // 화면 위/아래 바깥 위치

    private float timer;

    void Update()
    {
        timer += Time.deltaTime; // 지난 시간을 더해 감
        if (timer >= interval)
        {
            timer = 0f;
            Spawn();
        }
    }

    void Spawn()
    {
        Vector2 spawnPos = GetRandomEdgePosition();

        // 화살을 spawnPos 위치에 만들어냄
        Arrow arrow = Instantiate(arrowPrefab, spawnPos, Quaternion.identity);

        // (Player 위치 - 생성 위치) = Player를 향하는 방향
        Vector2 direction = (Vector2)player.position - spawnPos;
        arrow.SetDirection(direction);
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
