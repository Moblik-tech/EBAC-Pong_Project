using UnityEngine;
using UnityEngine.UI;

public class ColorSelectionButton : MonoBehaviour
{
    [Header("<------ Player Reference Settings ------>")]
    [Tooltip("Referência de qual player o botão irá mudar a sua cor."), SerializeField] Image paddleReference;
    [Tooltip("Marque essa opção para configurar o primeiro player."), SerializeField] bool isColorPlayer = false;

    /// <summary>
    /// Define a cor que o personagem do player terá durante a partida.
    /// </summary>
    public void DefineCharacterColor()
    {
        paddleReference.color = gameObject.GetComponent<Button>().colors.normalColor;

        if (isColorPlayer)
        {
            SaveController.Instance.colorPlayer = paddleReference.color;
        }
        else
        {
            SaveController.Instance.colorEnemy = paddleReference.color;
        }
    }
}