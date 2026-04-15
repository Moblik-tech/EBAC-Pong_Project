using UnityEngine;
using TMPro;

public class MainMenuController : MonoBehaviour
{
    [Header("<------ Winner Settings ------>")]
    [Tooltip("Referência ao campo de texto que vai mostrar quem foi o ganhador da partida passada."), SerializeField] TextMeshProUGUI uiWinner;

    void Start()
    {
        ShowLastWinner();
    }

    /// <summary>
    /// Reseta as customizações dos players e atualiza na tela quem foi o ganhador da partida passada.
    /// </summary>
    void ShowLastWinner()
    {
        SaveController.Instance.Reset();

        string lastWinner = SaveController.Instance.GetLastWinner();
        int lastWinnerPoints = SaveController.Instance.GetLastWinnerPoints();

        if (lastWinner != "" && lastWinnerPoints != 0)
        {
            uiWinner.text = $"Último vencedor: {lastWinner}\nPontuação atingida: {lastWinnerPoints}";
        }
        else
        {
            uiWinner.text = "";
        }        
    }
}