using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class PasswordVisibilityToggle : MonoBehaviour
{
    [Header("Configurações do Campo")]
    [SerializeField] private TMP_InputField passwordInputField;

    [Header("Configurações Visuais (Opcional)")]
    [SerializeField] private Image iconImage;
    [SerializeField] private Sprite eyeOpenSprite;   
    [SerializeField] private Sprite eyeClosedSprite; 

    private bool isHidden = true;

    private void Start()
    {
        if (passwordInputField != null)
        {
            passwordInputField.contentType = TMP_InputField.ContentType.Password;
            passwordInputField.ForceLabelUpdate();
        }

        AtualizarIcone();
    }

    // Função que o botão da interface vai chamar no OnClick
    public void ToggleVisibility()
    {
        if (passwordInputField == null) return;

        // Inverte o estado atual
        isHidden = !isHidden;

        // Altera o tipo de conteúdo com base no estado
        if (isHidden)
        {
            passwordInputField.contentType = TMP_InputField.ContentType.Password;
        }
        else
        {
            passwordInputField.contentType = TMP_InputField.ContentType.Standard;
        }

        // LINHA CRUCIAL: Força o TextMeshPro a redesenhar os caracteres imediatamente na tela
        passwordInputField.ForceLabelUpdate();

        AtualizarIcone();
    }

    private void AtualizarIcone()
    {
        if (iconImage == null) return;

        if (isHidden)
        {
            if (eyeClosedSprite != null) iconImage.sprite = eyeClosedSprite;
        }
        else
        {
            if (eyeOpenSprite != null) iconImage.sprite = eyeOpenSprite;
        }
    }
}