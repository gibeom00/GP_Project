using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public bool IsGameOver { get; private set; } // 게임오버 상태인지

    // 화살에 맞았을 때 호출됨
    public void GameOver()
    {
        if (IsGameOver) return; // 이미 게임오버면 무시
        IsGameOver = true;
        Time.timeScale = 0f;    // 시간을 멈춤 (화살, 이동 모두 정지)
        Debug.Log("게임오버! R 키로 재시작");
    }

    void Update()
    {
        // 게임오버 상태에서 R을 누르면 다시 시작
        if (IsGameOver && Keyboard.current.rKey.wasPressedThisFrame)
        {
            Time.timeScale = 1f;  // 멈춘 시간을 되돌림
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // 씬 다시 불러오기
        }
    }
}
