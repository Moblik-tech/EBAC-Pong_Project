using UnityEngine;

public class ResetData : MonoBehaviour
{
    /// <summary>
    /// Executa a ação de limpar os dados salvos no SaveController.
    /// </summary>
    public void ClearData()
    {
        SaveController.Instance.ClearSave();
    }
}