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

    public void ToggleVisibility()
    {
        if (passwordInputField == null) return;

        isHidden = !isHidden;

        if (isHidden)
        {
            passwordInputField.contentType = TMP_InputField.ContentType.Password;
        }
        else
        {
            passwordInputField.contentType = TMP_InputField.ContentType.Standard;
        }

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