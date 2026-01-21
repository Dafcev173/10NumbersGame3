using UnityEngine;

public class BallClick : MonoBehaviour
{
    private Ball ball;

    void Start()
    {
        ball = GetComponent<Ball>();
    }

    void OnMouseDown()
    {
        // Кога кликнеме на топчето (без да го влечеме)
        if (ball != null)
        {
            ball.ToggleSelection();
        }
    }
}