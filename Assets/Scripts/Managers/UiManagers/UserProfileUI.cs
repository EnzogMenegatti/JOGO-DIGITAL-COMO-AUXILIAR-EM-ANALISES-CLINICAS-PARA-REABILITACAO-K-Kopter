using UnityEngine;
using TMPro;
using Firebase.Auth;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Threading.Tasks;

public class UserProfileUI : MonoBehaviour
{
    [Header("Elementos de UI")]
    public TMP_InputField nameInputField;
    public TMP_InputField emailInputField;
    public Button saveButton;
    public TMP_Text feedbackText;
    public static UserProfileUI Instance { get; private set; }

    private void Awake()
    {  
        if (Instance == null)
        {
            Instance = this;
        }
        else if (Instance != this)
        {
            Debug.LogWarning("Mais de uma instância de UserProfileUI encontrada! Destruindo a nova.");
            Destroy(this);
            return;
        }
    }

    public void LoadUserData()
    {
        if (feedbackText != null) feedbackText.text = "";

        if (FirebaseManager.Instance != null && FirebaseManager.Instance.User != null)
        {
            UIManager.instance.UserLoggedScreen();
            FirebaseUser currentUser = FirebaseManager.Instance.User;
            
            emailInputField.text = currentUser.Email;
            nameInputField.text = currentUser.DisplayName;
        }
    }

    public async void SaveProfileChanges()
    {
        if (FirebaseManager.Instance == null || FirebaseManager.Instance.User == null) return;

        string newName = nameInputField.text.Trim();
        string newEmail = emailInputField.text.Trim();
        FirebaseUser currentUser = FirebaseManager.Instance.User;

        if (saveButton != null) saveButton.interactable = false;
        if (feedbackText != null) feedbackText.text = "Salvando alterações...";

        bool hasError = false;
        bool emailVerificationSent = false;

        if (currentUser.DisplayName != newName)
        {
            UserProfile profileUpdate = new UserProfile { DisplayName = newName };
            var updateNameTask = currentUser.UpdateUserProfileAsync(profileUpdate);
            await updateNameTask;

            if (updateNameTask.Exception != null)
            {
                Debug.LogError($"Erro ao atualizar nome: {updateNameTask.Exception}");
                hasError = true;
            }
            else
            {
                await FirebaseManager.Instance.DBreference.Child("users").Child(currentUser.UserId).Child("username").SetValueAsync(newName);

                var patientsSnapshot = await FirebaseManager.Instance.DBreference.Child("users").Child(currentUser.UserId).Child("patients").GetValueAsync();
                
                if (patientsSnapshot.Exists)
                {
                    Dictionary<string, object> childUpdates = new Dictionary<string, object>();
                    
                    foreach (var patientRecord in patientsSnapshot.Children)
                    {
                        string caminhoDoCampo = $"users/{currentUser.UserId}/patients/{patientRecord.Key}/doctorName";
                        
                        childUpdates[caminhoDoCampo] = newName;
                    }

                    if (childUpdates.Count > 0)
                    {
                        await FirebaseManager.Instance.DBreference.UpdateChildrenAsync(childUpdates);
                        Debug.Log($"Nome do responsável técnico atualizado em {childUpdates.Count} pacientes com sucesso!");
                    }
                }
            }
        }

        if (currentUser.Email != newEmail)
        {
            var updateEmailTask = currentUser.SendEmailVerificationBeforeUpdatingEmailAsync(newEmail);
            await updateEmailTask;

            if (updateEmailTask.Exception != null)
            {
                Debug.LogError($"Erro ao atualizar e-mail: {updateEmailTask.Exception}");
                if (feedbackText != null) feedbackText.text = "Erro: Faça login novamente para trocar o e-mail.";
                hasError = true;
            }
            else
            {
                emailVerificationSent = true;
            }
        }

        if (saveButton != null) saveButton.interactable = true;

        if (!hasError)
        {
            if (emailVerificationSent)
            {
                if (feedbackText != null) feedbackText.text = "Verifique sua nova caixa de entrada para confirmar a troca de e-mail!";
                Debug.Log($"Perfil de {newName} salvo! E-mail de verificação enviado para {newEmail}.");
            }
            else
            {
                if (feedbackText != null) feedbackText.text = "Perfil atualizado com sucesso!";
                Debug.Log($"Perfil de {newName} salvo!");
            }
        }
    }
}