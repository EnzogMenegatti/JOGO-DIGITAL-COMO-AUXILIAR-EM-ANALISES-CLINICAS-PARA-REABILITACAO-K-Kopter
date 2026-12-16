using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Firebase.Database;
using Firebase;
using Firebase.Auth;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
    public Transform novoCardsContainer;
    [SerializeField] private FirebaseManager firebaseManager;
    [SerializeField] GameObject loginUI;
    [SerializeField] GameObject registerUI;
    [SerializeField] GameObject accountUI;
    [SerializeField] GameObject userDataUi;
    [SerializeField] GameObject userDashboardUi;
    [SerializeField] GameObject helpBotUi;
    [SerializeField] GameObject OptionsUi;
    [SerializeField] GameObject levelSelector;
    [SerializeField] GameObject gameMenu;
    [SerializeField] Button butotnDash;
    [SerializeField] Button ButtonStart;
    [SerializeField] GameObject editPatientUI;
    [SerializeField] GameObject AccountExclusionUI;
    [SerializeField] GameObject navLoginButton;
    [SerializeField] GameObject navRegisterButton;
    [SerializeField] GameObject navLogoutButton;
    [SerializeField] GameObject deleteAccountButton;
    [SerializeField] GameObject lgpdpage;
    [SerializeField] GameObject termspage;
    [SerializeField] GameObject forgotPasswordUI;
    [SerializeField] GameObject loggedScreenPage;
    [SerializeField] private TMP_Text warningGenericText;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != null)
        {
            Debug.Log("Instancia já existe");
            Destroy(this);
        }

        FirebaseManager firebaseManager = Object.FindFirstObjectByType<FirebaseManager>();
        if (firebaseManager != null)        {
            this.firebaseManager = firebaseManager;
        }
        else
        {
            Debug.LogError("FirebaseManager não encontrado no UIManager!");
        }
    }

    private void Start()
    {
        CheckActiveSession();
    }

    public void LoginScreen()
    {
        accountUI.SetActive(true);
        loginUI.SetActive(true);
        registerUI.SetActive(false);
        if (loggedScreenPage != null) loggedScreenPage.SetActive(false);
    }
    public void RegisterScreen()
    {
        accountUI.SetActive(true);
        registerUI.SetActive(true);
        loginUI.SetActive(false);
        if (loggedScreenPage != null) loggedScreenPage.SetActive(false);
    }
    public void UserLoggedScreen()
    {
        accountUI.SetActive(true);
        if (loggedScreenPage != null) loggedScreenPage.SetActive(true);
        loginUI.SetActive(false);
        registerUI.SetActive(false);
    }
    public void CloseUserLoggedScreen()
    {
        loggedScreenPage.SetActive(false);
    }
    public void AccountScreen()
    {
        if (FirebaseManager.Instance != null && FirebaseManager.Instance.User != null)
        {
            UserLoggedScreen(); 
        }
        else
        {
            LoginScreen();
        }
    }
    public void TermsScreen()
    {
        termspage.SetActive(true);
    }

    public void LgpdScreen()
    {
        lgpdpage.SetActive(true);
    }
    public void UserDataScreen()
    {
        userDataUi.SetActive(true);
        loginUI.SetActive(false);
        registerUI.SetActive(false);
    }

    public void ForgotPasswordScreen()
    {
        forgotPasswordUI.SetActive(true);
    }

    public void OpenEditPatientScreen(PatientData data, string patientId)
    {
        UnityEngine.Debug.Log($"UIManager recebeu o pedido para o ID: {patientId}");
        
        FirebaseManager.selectedPatientId = patientId;

        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.PreFillEditFields(data);
        }
        editPatientUI.SetActive(true);
    }

    public void UserDashboardScreen()
    {
        userDataUi.SetActive(false);
        loginUI.SetActive(false);
        registerUI.SetActive(false);
        userDashboardUi.SetActive(true);

        if (FirebaseManager.Instance != null)
        {
            if (novoCardsContainer != null)
            {
                FirebaseManager.Instance.cardsContainer = novoCardsContainer;
            }
            else
            {
                Debug.LogWarning("O 'novoCardsContainer' não foi arrastado no Inspector do UIManager");
            }

            Debug.Log("Iniciando fetch dos pacientes para o dashboard");
            
            FirebaseManager.Instance.StartCoroutine(FirebaseManager.Instance.FetchAndDisplayPatients());
        }
        else
        {
            Debug.LogError("FirebaseManager.Instance não foi encontrado! O Singleton não está ativo.");
        }
    }

    public void SignOutButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.SingOut();
        }
        else
        {
            UnityEngine.Debug.LogError("FirebaseManager sumiu!");
        }
    }

    public void SaveDataButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.SaveDataButton();
            CloseSubScreen();
        }
    }
    public void EditDataButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.UpdatePatientButton();
            CloseSubScreen();
        }
    }

    public void DeleteAccountButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.DeleteAccount();
        }
    }

    public void CallPasswordReset()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.ResetPasswordButton();
        }
    }

    public void CallLoginButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.Login(); 
        }
    }

    public void CallRegisterButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.Register(); 
        }
    }

    public void CheckActiveSession()
    {
        FirebaseManager firebase = Object.FindFirstObjectByType<FirebaseManager>();

        bool usuarioEstaLogado = firebase != null && firebase.auth != null && firebase.auth.CurrentUser != null;

        ButtonState(usuarioEstaLogado);

        if (usuarioEstaLogado)
        {
            UnityEngine.Debug.Log($"Sessão restaurada para: {firebase.auth.CurrentUser.Email}");
            firebase.User = firebase.auth.CurrentUser;
            
            ToggleAuthUI(true); 
        }
        else
        {
            ToggleAuthUI(false); 
        }
    }

    public void ButtonState(bool logado)
    {
        if (butotnDash != null)
        {
            butotnDash.interactable = logado;
        }

        if (ButtonStart != null)
        {
            ButtonStart.interactable = logado;
        }
    }

    public void AccExclusionScreen()
    {
        AccountExclusionUI.SetActive(true);
    }

    public void OpenLevelSelectionForPatient(string patientId)
    {
        FirebaseManager.selectedPatientId = patientId;
        UnityEngine.Debug.Log($"Paciente {patientId} selecionado. Abrindo seleção de fases...");
        levelSelector.SetActive(true);
    }

    public void HelpBotScreen()
    {
        helpBotUi.SetActive(true);
    }

    public void OptionsScreen()
    {
        OptionsUi.SetActive(true);
    }

    public void GameMenuScreen()
    {
        gameMenu.SetActive(true);
    }
    public void CloseScreen()
    {
        loginUI.SetActive(false);
        registerUI.SetActive(false);
        userDashboardUi.SetActive(false);
        helpBotUi.SetActive(false);
        OptionsUi.SetActive(false);
        levelSelector.SetActive(false);
        gameMenu.SetActive(false);
        accountUI.SetActive(false);
        AccountExclusionUI.SetActive(false);
    }

    public void CloseSubScreen()
    {
        editPatientUI.SetActive(false);
        userDataUi.SetActive(false);
        termspage.SetActive(false);
        lgpdpage.SetActive(false);
        forgotPasswordUI.SetActive(false);
    }

    public void CloseChatBot(){
        helpBotUi.SetActive(false);
    }

    public void ShowGenericWarning(string mensagem)
    {
        if (warningGenericText != null)
        {
            warningGenericText.text = mensagem;
        }
    }

public void ToggleAuthUI(bool isLogged)
    {
        if (navLoginButton != null) navLoginButton.SetActive(!isLogged);
        if (navRegisterButton != null) navRegisterButton.SetActive(!isLogged);
        
        if (navLogoutButton != null) navLogoutButton.SetActive(isLogged);
        if (deleteAccountButton != null) deleteAccountButton.SetActive(isLogged);
    }

}