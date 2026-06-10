using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Firebase.Database;
using Firebase;
using Firebase.Auth;

public class UIManager : MonoBehaviour
{
    public static UIManager instance;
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
    [SerializeField] GameObject PatientExclusionUI;
    [SerializeField] GameObject navLoginButton;
    [SerializeField] GameObject navRegisterButton;
    [SerializeField] GameObject navLogoutButton;
    [SerializeField] GameObject deleteAccountButton;
    [SerializeField] GameObject lgpdpage;
    [SerializeField] GameObject termspage;
    [SerializeField] GameObject forgotPasswordUI;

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
    }

    private void Start()
    {
        CheckActiveSession();
    }

    public void LoginScreen()
    {
        loginUI.SetActive(true);
        registerUI.SetActive(false);
    }
    public void RegisterScreen()
    {
        loginUI.SetActive(false);
        registerUI.SetActive(true);
    }
    public void AccountScreen()
    {
        accountUI.SetActive(true);
        loginUI.SetActive(true);
        registerUI.SetActive(false);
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
        UnityEngine.Debug.Log($"2. UIManager recebeu o pedido para o ID: {patientId}");
        
        FirebaseManager.selectedPatientId = patientId;

        FirebaseManager firebase = Object.FindFirstObjectByType<FirebaseManager>();
        if (firebase != null)
        {
            firebase.PreFillEditFields(data);
        }

        editPatientUI.SetActive(true);
        userDashboardUi.SetActive(false); 
    }

    public void UserDashboardScreen()
    {
        userDataUi.SetActive(false);
        loginUI.SetActive(false);
        registerUI.SetActive(false);
        userDashboardUi.SetActive(true);
        if(firebaseManager != null)
        {
            Debug.Log("Iniciando fetch dos pacientes para o dashboard");
            StartCoroutine(firebaseManager.FetchAndDisplayPatients());
        }
        else
        {
            Debug.LogError("FirebaseManager não está atribuído no UIManager!");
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
            
            LoginScreen();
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

    public void PatientExclusionScreen()
    {
        PatientExclusionUI.SetActive(true);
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
        PatientExclusionUI.SetActive(false);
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

public void ToggleAuthUI(bool isLogged)
    {
        if (navLoginButton != null) navLoginButton.SetActive(!isLogged);
        if (navRegisterButton != null) navRegisterButton.SetActive(!isLogged);
        
        if (navLogoutButton != null) navLogoutButton.SetActive(isLogged);
        if (deleteAccountButton != null) deleteAccountButton.SetActive(isLogged);

        if (isLogged)
        {
            CloseScreen();
        }
        else
        {
            CloseScreen();
            LoginScreen();
        }
    }

}