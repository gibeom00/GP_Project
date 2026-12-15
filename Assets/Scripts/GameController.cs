using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// 게임 상태: 시작 대기 → 플레이 중 ⇄ 일시정지 → 게임오버
public enum GameState { Ready, Playing, Paused, GameOver }

public class GameController : MonoBehaviour
{
    [SerializeField] private TMP_Text timeText;      // 왼쪽 위 생존 시간 글자
    [SerializeField] private GameObject messagePanel; // 시작/결과 안내 패널
    [SerializeField] private TMP_Text messageText;   // 패널 안의 글자
    [SerializeField] private PlayerMove playerMove;  // 대시 쿨타임 표시용

    // 조작법 안내 (시작 화면, 일시정지 화면에서 같이 씀)
    private const string HowToPlay =
        "<size=50%><color=#9BE15D>[WASD]</color> MOVE     " +
        "<color=#9BE15D>[SPACE]</color> DASH     " +
        "<color=#9BE15D>[ESC]</color> PAUSE</size>";

    private const string BestKey = "BestTime"; // 최고 기록 저장 이름
    private static bool restarted;             // R로 재시작했는지 (씬을 다시 불러와도 유지됨)

    public GameState State { get; private set; }
    public float SurvivalTime { get; private set; } // 버틴 시간(초)
    public bool IsGameOver => State == GameState.GameOver;

    void Start()
    {
        if (restarted)
        {
            StartGame(); // 재시작이면 시작 화면 없이 바로 플레이
        }
        else
        {
            // 처음 켰을 때는 시작 화면에서 대기
            State = GameState.Ready;
            Time.timeScale = 0f; // 시작 전엔 시간을 멈춰 둠
            ShowMessage(
                "<size=170%><b><color=#9BE15D>ARROW SURVIVAL</color></b></size>\n" +
                "<size=50%>DODGE. DASH. SURVIVE.</size>\n\n" +
                HowToPlay + "\n\n" +
                $"<size=60%>Best: {GetBest():F1}s</size>\n\n" +
                "<color=#FFD54F>Press Space to start</color>");
        }
        UpdateHud();
    }

    void Update()
    {
        switch (State)
        {
            case GameState.Ready:
                if (Keyboard.current.spaceKey.wasPressedThisFrame) StartGame();
                break;

            case GameState.Playing:
                SurvivalTime += Time.deltaTime;
                UpdateHud();
                if (Keyboard.current.escapeKey.wasPressedThisFrame) Pause();
                break;

            case GameState.Paused:
                if (Keyboard.current.escapeKey.wasPressedThisFrame) Resume();
                break;

            case GameState.GameOver:
                if (Keyboard.current.rKey.wasPressedThisFrame)
                {
                    restarted = true;
                    Time.timeScale = 1f;
                    SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex); // 씬 다시 불러오기
                }
                break;
        }
    }

    void StartGame()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
        messagePanel.SetActive(false);
    }

    // Esc: 시간을 멈추고 안내 표시
    void Pause()
    {
        State = GameState.Paused;
        Time.timeScale = 0f;
        ShowMessage("<size=150%><b>PAUSED</b></size>\n\n" + HowToPlay +
                    "\n\n<color=#FFD54F>Press Esc to resume</color>");
    }

    // Esc 다시: 시간을 다시 흐르게 하고 안내 숨김
    void Resume()
    {
        State = GameState.Playing;
        Time.timeScale = 1f;
        messagePanel.SetActive(false);
    }

    // 화살에 맞았을 때 호출됨
    public void GameOver()
    {
        if (State != GameState.Playing) return; // 플레이 중일 때만
        State = GameState.GameOver;
        Time.timeScale = 0f; // 시간을 멈춤 (화살, 이동 모두 정지)

        // 최고 기록보다 오래 버텼으면 저장
        float best = GetBest();
        bool newRecord = SurvivalTime > best;
        if (newRecord)
        {
            best = SurvivalTime;
            PlayerPrefs.SetFloat(BestKey, best);
            PlayerPrefs.Save();
        }

        string recordLine = newRecord ? "<color=#FFD54F><b>NEW RECORD!</b></color>" : $"Best: {best:F1}s";
        ShowMessage("<size=170%><b><color=#FF5252>GAME OVER</color></b></size>\n\n" +
                    $"Time: {SurvivalTime:F1}s\n{recordLine}\n\n" +
                    "<color=#FFD54F>Press R to restart</color>");
    }

    // 왼쪽 위 글자: 시간, 최고 기록, 대시 상태
    void UpdateHud()
    {
        float cd = playerMove.CooldownLeft;
        string dashLine = cd > 0f
            ? $"<color=#AAAAAA>DASH {cd:F1}s</color>"
            : "<color=#9BE15D>DASH READY</color>";
        timeText.text = $"Time: {SurvivalTime:F1}s\n<size=60%>Best: {GetBest():F1}s\n{dashLine}</size>";
    }

    float GetBest()
    {
        return PlayerPrefs.GetFloat(BestKey, 0f); // 저장된 값이 없으면 0
    }

    void ShowMessage(string text)
    {
        messageText.text = text;
        messagePanel.SetActive(true);
    }
}
