using UnityEngine;

public class PlayerPaddleController : MonoBehaviour
{
    [Header("<------ Movement Settings ------>")]
    [Tooltip("Velocidade de movimento do personagem."), SerializeField] float speed = 5f;
    [Tooltip("Nome do eixo configurado para cada jogador poder movimentar seu personagem."), SerializeField] string movementAxisName = "Vertical1";

    [Header("<------ Identity Settings ------>")]
    [Tooltip("Desmarque essa opção para definir o Sprite Renderer do outro jogador."), SerializeField] bool isPlayer = true;
    [Tooltip("Referência ao próprio Sprite Renderer."), SerializeField] SpriteRenderer spriteRenderer;

    void Start()
    {
        if (isPlayer)
        {
            spriteRenderer.color = SaveController.Instance.colorPlayer;
        }
        else
        {
            spriteRenderer.color = SaveController.Instance.colorEnemy;
        }
    }

    void Update()
    {
        PlayerMovement();
    }

    /// <summary>
    /// Aplica movimentação ao personagem de cada player.
    /// </summary>
    void PlayerMovement()
    {
        float moveInput = Input.GetAxis(movementAxisName); // Captura a leitura dos inputs verticais (pra cima e pra baixo).
        Vector3 newPosition = transform.position + Vector3.up * moveInput * speed * Time.deltaTime; // Calcula a nova posição da raquete com base no input e na velocidade.

        newPosition.y = Mathf.Clamp(newPosition.y, -4.5f, 4.5f); // Limita a posição vertical da raquete pra que ela não saia da tela.

        transform.position = newPosition; // Atualiza a posição da raquete.
    }
}