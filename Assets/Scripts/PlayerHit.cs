using UnityEngine;

public class PlayerHit : MonoBehaviour
{
    [SerializeField] private GameController gameController;

    // 다른 Trigger와 겹치는 순간 한 번 호출됨
    void OnTriggerEnter2D(Collider2D other)
    {
        // 겹친 물체가 화살이면 게임오버
        if (other.GetComponent<Arrow>() != null)
        {
            gameController.GameOver();
        }
    }
}
