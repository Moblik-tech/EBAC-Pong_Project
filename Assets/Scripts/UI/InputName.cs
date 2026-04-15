using UnityEngine;
using TMPro;

public class InputName : MonoBehaviour
{
    [Header("<------ Name Settings ------>")]
    [Tooltip("Desmarque essa opção para configurar o save de nome do outro jogador."), SerializeField] bool isPlayer = true;
    [Tooltip("Referência do Input Field do player."), SerializeField] TMP_InputField inputField;

    void Start()
    {
        inputField.onValueChanged.AddListener(UpdateName);
    }

    /// <summary>
    /// Atualiza o nome do jogador após ele digitar.
    /// </summary>
    /// <param name="name">Capta o nome escrito e salva para utilizar no momento de vitória e ganhador da partida passada.</param>
    void UpdateName(string name)
    {
        if (isPlayer)
        {
            SaveController.Instance.namePlayer = name;
        }
        else
        {
            SaveController.Instance.nameEnemy = name;
        }
    }
}