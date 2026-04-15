using UnityEngine;

public class EnemyPaddleController : MonoBehaviour
{
    [Header("<------ Mobility Settings ------>")]
    [Tooltip("Define a velocidade de movimento do inimigo."), SerializeField] float speed = 3f;

    private GameObject ball;

    void Start()
    {
        ball = GameObject.Find("Ball");
    }

    void Update()
    {
        TrackBall();
    }

    /// <summary>
    /// Capta a posição da bola e a segue com base na sua velocidade definida no Inspector.
    /// </summary>
    void TrackBall()
    {
        if (ball != null)
        {
            float targetY = Mathf.Clamp(ball.transform.position.y, -4.5f, 4.5f); // Limita a posição vertical da raquete pra que ela não saia da tela.
            Vector2 targetPosition = new Vector2(transform.position.x, targetY); // Atualiza a nova posição no eixo Y que a raquete deve ter.

            // Move pra posição Y da bola de acordo com a variável "targetPosition".
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        }
    }
}