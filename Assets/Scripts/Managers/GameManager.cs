using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

public class GameManager : MonoBehaviour
{
    [Header("<------ Game Setup Settings ------>")]
    [Tooltip("Referência ao personagem do primeiro player."), SerializeField] Transform playerPaddle;
    [Tooltip("Referência ao personagem do segundo player."), SerializeField] Transform enemyPaddle;

    [Tooltip("Referência à bola."), SerializeField] BallController ballController;

    [Header("<------ Points Settings ------>")]
    [Tooltip("Pontuação mínima para ganhar a partida."), SerializeField] int winPoints = 6;

    [Tooltip("Texto que vai contabilizar e atualizar a pontuação do primeiro jogador."), SerializeField] TextMeshProUGUI textPointsPlayer;
    [Tooltip("Texto que vai contabilizar e atualizar a pontuação do segundo jogador."), SerializeField] TextMeshProUGUI textPointsEnemy;

    private int playerScore = 0;
    private int enemyScore = 0;

    [Header("<------ Match Results Settings ------>")]
    [Tooltip("Tela de fim de jogo."), SerializeField] GameObject screenEndGame;
    [Tooltip("Texto de fim de jogo que vai mostrar quem ganhou a partida."), SerializeField] TextMeshProUGUI textEndGame;

    void Start()
    {
        ResetGame();
    }

    /// <summary>
    /// Configura todos os elementos de gameplay para suas posições e propósitos padrões;
    /// </summary>
    void ResetGame()
    {
        // Define as posições iniciais das raquetes.
        playerPaddle.position = new Vector3(-7f, 0f, 0f);
        enemyPaddle.position = new Vector3(7f, 0f, 0f);

        ballController.ResetBallPosition();

        playerScore = 0;
        enemyScore = 0;

        textPointsPlayer.text = playerScore.ToString();
        textPointsEnemy.text = enemyScore.ToString();

        screenEndGame.SetActive(false);
    }

    /// <summary>
    /// Atualiza a pontuação do primeiro player e verifica se a condição de vitória foi alcançada.
    /// </summary>
    public void ScorePlayer()
    {
        playerScore++;
        SaveController.Instance.pointsPlayer = playerScore;

        textPointsPlayer.text = playerScore.ToString();

        CheckWinCondition();
    }

    /// <summary>
    /// Atualiza a pontuação do segundo player e verifica se a condição de vitória foi alcançada.
    /// </summary>
    public void ScoreEnemy()
    {
        enemyScore++;
        SaveController.Instance.pointsEnemy = enemyScore;

        textPointsEnemy.text = enemyScore.ToString();

        CheckWinCondition();
    }

    /// <summary>
    /// A depender de quem fez o mínimo de pontos necessários, o jogo inicia sua fase de encerramento.
    /// </summary>
    void CheckWinCondition()
    {
        if (playerScore >= winPoints || enemyScore >= winPoints)
        {
            ballController.gameObject.SetActive(false);
            EndGame();
        }
    }

    /// <summary>
    /// Mostra a tela de quem foi o vencedor e leva os player, após poucos segundos, para a cena de menu. Também salva quem foi o ganhador dessa partida.
    /// </summary>
    void EndGame()
    {
        string winner = SaveController.Instance.GetName(playerScore > enemyScore);
        int points = SaveController.Instance.GetPoints(playerScore > enemyScore);

        screenEndGame.SetActive(true);
        textEndGame.text = $"Vitória para {winner}, fazendo {points} pontos.";
        SaveController.Instance.SaveWinner(winner, points);

        Invoke(nameof(LoadMenuScene), 2f);
    }

    void LoadMenuScene()
    {
        SceneManager.LoadScene("Menu");
    }
}