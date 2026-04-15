using UnityEngine;

public class BallController : MonoBehaviour
{
    [Header("<------ Mobility Settings ------>")]
    [Tooltip("Velocidade base da bola ao começar o jogo ou até alguém rebater ela."), SerializeField] float speed = 5f;
    [Tooltip("Multiplicador máximo de velocidade da bola para aumentar o nível de dificuldade da partida até alguém pontuar."), SerializeField, Min(1f)] float speedUpMultiplier = 1.1f;
    private Vector2 startingVelocity;
    private Rigidbody2D rb;

    [Header("Audios")]
    [Tooltip("Efeito sonoro que vai tocar quando a bola for rebatida."), SerializeField] AudioClip sFXNormalHit;
    [Tooltip("Efeito sonoro que vai tocar quando uma pontuação for feita."), SerializeField] AudioClip sFXScoreHit;

    [Header("<------ External References ------>")]
    [Tooltip("Referência do Game Manager para verificar e adicionar um ponto ao jogador que marcou."), SerializeField] GameManager gameManager;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            Vector2 newVelocity = rb.velocity;

            newVelocity.y *= -1;
            rb.velocity = newVelocity;

            audioSource.PlayOneShot(sFXNormalHit);
        }
        if (collision.gameObject.CompareTag("Player") || collision.gameObject.CompareTag("Enemy"))
        {
            rb.velocity = new Vector2(-rb.velocity.x, rb.velocity.y);
            rb.velocity *= Random.Range(1, speedUpMultiplier);

            audioSource.PlayOneShot(sFXNormalHit);
        }

        if (collision.gameObject.CompareTag("WallPlayer"))
        {
            gameManager.ScoreEnemy();
            ResetBallPosition();

            audioSource.PlayOneShot(sFXScoreHit);
        }
        else if (collision.gameObject.CompareTag("WallEnemy"))
        {
            gameManager.ScorePlayer();
            ResetBallPosition();

            audioSource.PlayOneShot(sFXScoreHit);
        }
    }

    /// <summary>
    /// Reseta a posição e velocidade da bola após alguma pontuação ser feita.
    /// </summary>
    public void ResetBallPosition()
    {
        transform.position = Vector2.zero;

        if (rb == null)
        {
            rb = GetComponent<Rigidbody2D>();
        }

        RandomizeDirection();
        rb.velocity = startingVelocity;
    }

    /// <summary>
    /// Define aleatoriamente a direção inicial da bola, ajustando os sinais dos eixos X e Y da velocidade.
    /// </summary>
    void RandomizeDirection()
    {
        int x = Random.value < 0.5f ? -1 : 1;
        int y = Random.value < 0.5f ? -1 : 1;

        startingVelocity = new Vector2(x, y) * speed;
    }
}