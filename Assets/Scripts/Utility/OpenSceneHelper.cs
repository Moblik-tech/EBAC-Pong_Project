using UnityEngine;
using UnityEngine.SceneManagement;

public class OpenSceneHelper : MonoBehaviour
{
    [Header("<------ Scene Settings ------>")]
    [Tooltip("Cena que deve ser aberta com esse botão."), SerializeField] string sceneToOpen = "";

    /// <summary>
    /// Abre a cena escrita na variável.
    /// </summary>
    public void OpenScene()
    {
        SceneManager.LoadScene(sceneToOpen);
    }

    public void QuitGame()
    {
        Application.Quit();
    }
}