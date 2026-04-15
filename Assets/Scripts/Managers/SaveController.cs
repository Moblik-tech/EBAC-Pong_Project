using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveController : MonoBehaviour
{
    [Header("<------ Player Customization Visualizer ------>")]
    [Tooltip("NÃO É NECESSÁRIO ALTERAR ESSE VALOR.\nSalva as customizações feitas pelos jogadores para a partida que vier.")] public string namePlayer = "";
    [Tooltip("NÃO É NECESSÁRIO ALTERAR ESSE VALOR.\nSalva as customizações feitas pelos jogadores para a partida que vier.")] public int pointsPlayer = 0;
    [Tooltip("NÃO É NECESSÁRIO ALTERAR ESSE VALOR.\nSalva as customizações feitas pelos jogadores para a partida que vier.")] public Color colorPlayer = Color.white;

    [Space(15)]

    [Tooltip("NÃO É NECESSÁRIO ALTERAR ESSE VALOR.\nSalva as customizações feitas pelos jogadores para a partida que vier.")] public string nameEnemy = "";
    [Tooltip("NÃO É NECESSÁRIO ALTERAR ESSE VALOR.\nSalva as customizações feitas pelos jogadores para a partida que vier.")] public int pointsEnemy = 0;
    [Tooltip("NÃO É NECESSÁRIO ALTERAR ESSE VALOR.\nSalva as customizações feitas pelos jogadores para a partida que vier.")] public Color colorEnemy = Color.white;

    private static SaveController _instance;
    private string stringKeyWinner = "SavedWinner";
    private string stringKeyWinnerPoints = "SavedPoints";

    /// <summary>
    /// Propriedade estática pra acessar a instância
    /// </summary>
    public static SaveController Instance
    {
        get
        {
            if (_instance == null)
            {
                // Procura a instância na cena
                _instance = FindObjectOfType<SaveController>();

                // Se não encontrar, cria uma nova instância
                if (_instance == null)
                {
                    GameObject singletonObject = new GameObject(typeof(SaveController).Name);
                    _instance = singletonObject.AddComponent<SaveController>();
                }
            }

            return _instance;
        }
    }

    void Awake()
    {
        // Garante que apenas uma instância do Singleton exista
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Mantém o Singleton ativo entre as cenas
        DontDestroyOnLoad(gameObject);
    }

    /// <summary>
    /// Capta os nomes dos player.
    /// </summary>
    /// <param name="isPlayer">Se for o player um, retorna verdadeiro.</param>
    /// <returns>Retorna um único nome a depender do estado do parâmetro.</returns>
    public string GetName(bool isPlayer)
    {
        return isPlayer ? namePlayer : nameEnemy;
    }

    /// <summary>
    /// Capta os pontos dos players.
    /// </summary>
    /// <param name="isPlayer">Se for o player um, retorna verdadeiro.</param>
    /// <returns>Retorna uma única pontuação a depender do estado do parâmetro.</returns>
    public int GetPoints(bool isPlayer)
    {
        return isPlayer ? pointsPlayer : pointsEnemy;
    }

    /// <summary>
    /// Pega da memória a chave do nome do ganhador.
    /// </summary>
    /// <returns>Retorna o nome salvo do jogador que ganhou a última partida.</returns>
    public string GetLastWinner()
    {
        return PlayerPrefs.GetString(stringKeyWinner);
    }

    /// <summary>
    /// Pega da memória a chave dos pontos do ganhador.
    /// </summary>
    /// <returns>Retorna a pontuação salva do jogador que ganhou a última partida.</returns>
    public int GetLastWinnerPoints()
    {
        return PlayerPrefs.GetInt(stringKeyWinnerPoints);
    }

    /// <summary>
    /// Salvará quem foi o ganhador da última partida.
    /// </summary>
    /// <param name="winner">Nome do player que ganhou.</param>
    /// <param name="points">Quantidade de pontos do player vencedor.</param>
    public void SaveWinner(string winner, int points)
    {
        PlayerPrefs.SetString(stringKeyWinner, winner);
        PlayerPrefs.SetInt(stringKeyWinnerPoints, points);
    }

    /// <summary>
    /// Redefine os valores configurados para o padrão de inicialização.
    /// </summary>
    public void Reset()
    {
        namePlayer = "";
        pointsPlayer = 0;
        colorPlayer = Color.white;
        nameEnemy = "";
        pointsEnemy = 0;
        colorEnemy = Color.white;
    }

    /// <summary>
    /// Limpa todo tipo de save feito e recarrega a cena atual.
    /// </summary>
    public void ClearSave()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}