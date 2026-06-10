using System.Collections;
using UnityEngine;
using Firebase;
using Firebase.Auth;
using TMPro;
using System.Threading.Tasks;
using Firebase.Database;
using UnityEngine.UI;
using System.ComponentModel;
using System;
using System.IO;
using System.Diagnostics;
using System.Linq;
using System.Collections.Generic;

public class FirebaseManager : MonoBehaviour
{
[Header("Firebase")]
public DependencyStatus dependencyStatus;
public FirebaseAuth auth;    
public FirebaseUser User;
public DatabaseReference DBreference;
public TMP_Text warningGenericText;

[Header("Login")]
public Button loginButton;
public TMP_InputField emailLoginField;
public TMP_InputField passwordLoginField;
public TMP_Text warningLoginText;

[Header("Forgot Password")]
public TMP_InputField forgotPasswordEmailField;
public TMP_Text warningForgotPasswordText;

[Header("Register")]
public Button registerButton;
public TMP_InputField usernameRegisterField;
public TMP_InputField emailRegisterField;
public TMP_InputField passwordRegisterField;
public TMP_InputField passwordRegisterVerifyField;
public TMP_Text warningRegisterText;
public Toggle lgpdToggle;
public Toggle termsToggle;

[Header("Edit Patient")]
public TMP_InputField editPatientName;
public TMP_InputField editPatientAge;
public TMP_InputField editPatientHeight;
public TMP_InputField editPatientWeight;
public TMP_InputField editPatientNotes;
private string originalPatientSex;
public TMP_Text warningEditText;

[Header ("Medical History")]
public TMP_InputField pacientName;
public TMP_Dropdown pacientSex;
public TMP_InputField pacientAge;
public TMP_InputField pacientHeight;
public TMP_InputField pacientWeight;
public TMP_InputField pacientNotes;
public TMP_InputField scoreField;
public GameObject scoreElement;
public Transform scoreboardContent;
public TMP_Text SaveDataWarningText;

[Header("Dashboard Settings")]
public GameObject patientCardPrefab;
public UIManager uiManagerObject;
public Transform cardsContainer;
public TMP_Text warningDashboardText;
public static string selectedPatientId;


void Awake()
{
    FirebaseApp.CheckAndFixDependenciesAsync().ContinueWith(task =>
    {
        dependencyStatus = task.Result;
        if (dependencyStatus == DependencyStatus.Available)
        {
            InitializeFirebase();
        }
        else
        {
            UnityEngine.Debug.LogError("Could not resolve all Firebase dependencies: " + dependencyStatus);
        }
    });
}

private void InitializeFirebase()
{
    UnityEngine.Debug.Log("Setting up Firebase Auth");
    auth = FirebaseAuth.DefaultInstance;
    DBreference = FirebaseDatabase.DefaultInstance.RootReference;
    if (auth.CurrentUser != null)
        {
            User = auth.CurrentUser;

            if (UIManager.instance != null)
            {
                UIManager.instance.ButtonState(true);
                UIManager.instance.ToggleAuthUI(true);
            }
        }
}

public void ClearLoginField()
{
    emailLoginField.text = "";
    passwordLoginField.text = "";
}

public void ClearRegisterField()
{
    emailRegisterField.text = "";
    passwordRegisterField.text = "";
    passwordRegisterVerifyField.text = "";
    usernameRegisterField.text = "";
}
public void ClearPatientFields()
{
    pacientName.text = "";
    pacientAge.text = "";
    pacientHeight.text = "";
    pacientWeight.text = "";
    pacientNotes.text = "";
}

public void LoginButton()
{
    if(auth == null)
        {
            warningLoginText.text = "Inicializando sistema. Aguarde...";
        }
        StartCoroutine(Login(emailLoginField.text, passwordLoginField.text));
    
}

public void RegisterButton()
{
    if(auth == null)
        {
            warningLoginText.text = "Inicializando sistema. Aguarde...";
        }
        StartCoroutine(Register(emailRegisterField.text, passwordRegisterField.text, usernameRegisterField.text));
}

public void DeleteAccountButton()
{
    StartCoroutine(DeleteAccountCoroutine());
}
public void ForgotPasswordButton()
{
    string emailToReset = forgotPasswordEmailField.text;

    if (string.IsNullOrEmpty(emailToReset))
    {
        warningGenericText.text = "Por favor, digite um e-mail válido.";
        return;
    }

    warningGenericText.text = "Enviando...";
    StartCoroutine(SendPasswordResetEmail(emailToReset));
    warningGenericText.text = "";
}

public void SingOutButton()
{
    StartCoroutine(SignOutRoutine());
}

public void ExportPatientDataButton(string patientId)
{
    StartCoroutine(FetchPatientAndExport(patientId));
}

public void UpdatePatientButton()
    {
        UnityEngine.Debug.Log("1. Botão Salvar Edição foi clicado!");

        if (string.IsNullOrEmpty(selectedPatientId))
        {
            UnityEngine.Debug.LogError("ERRO: O selectedPatientId está vazio! O sistema esqueceu qual paciente está editando.");
            return;
        }

        UnityEngine.Debug.Log($"2. Iniciando corotina para salvar paciente ID: {selectedPatientId}");

        StartCoroutine(UpdatePatientCoroutine(
            selectedPatientId,
            editPatientName.text,
            originalPatientSex, 
            editPatientAge.text,
            editPatientHeight.text,
            editPatientWeight.text,
            editPatientNotes.text
        ));
    }

public void SaveGameScore(int score, string phase)
{
        if (string.IsNullOrEmpty(selectedPatientId))
        {
            UnityEngine.Debug.LogError("ERRO: Nenhum paciente selecionado na sessão! O score foi descartado para evitar a criação de um paciente fantasma.");
            return;
        }
}

public void LoadDashboard()
{
    StartCoroutine(FetchAndDisplayPatients());
}

public void ChangePasswordButton(string newPassword)
{
    StartCoroutine(UpdatePasswordCoroutine(newPassword));
}

public void ResetPasswordButton(string emailAddress)
{
    if (string.IsNullOrEmpty(emailAddress))
    {
        warningLoginText.text = "Digite seu e-mail para recuperar a senha.";
        return;
    }

    StartCoroutine(SendPasswordResetEmail(emailAddress));
}

public void SaveDataButton()
{
    if (string.IsNullOrEmpty(pacientAge.text) || string.IsNullOrEmpty(pacientHeight.text) || string.IsNullOrEmpty(pacientWeight.text))
    {
        SaveDataWarningText.text = "Por favor, preencha todos os campos de idade, peso e altura!";
        return; 
    }

    StartCoroutine(CreatePatient(
        pacientName.text, 
        pacientSex.options[pacientSex.value].text,
        pacientAge.text, 
        pacientHeight.text, 
        pacientWeight.text, 
        pacientNotes.text
    ));
}

public void DeletePatient(string patientId)
    {
        StartCoroutine(DeletePatientCoroutine(patientId));
    }

private IEnumerator Login(string _email, string _password)
{
    Task<AuthResult> LoginTask = auth.SignInWithEmailAndPasswordAsync(_email, _password);
    yield return new WaitUntil(predicate: () => LoginTask.IsCompleted);

    if (LoginTask.IsCanceled)
    {
        if (loginButton != null) loginButton.interactable = true;

        warningLoginText.text = "Login cancelado (Verifique a conexão).";

        yield break;
    }

    if (LoginTask.IsFaulted)
    {
        UnityEngine.Debug.LogWarning(message: $"Falha ao conectar usuario: {LoginTask.Exception}");

        FirebaseException firebaseEx = LoginTask.Exception.GetBaseException() as FirebaseException;

        AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

        string message = "Login Falhou! Confira se o email e senha estão corretos.";
        switch (errorCode)
        {
            case AuthError.MissingEmail:
                message = "Email em falta";
                break;
            case AuthError.MissingPassword:
                message = "Senha em falta";
                break;
            case AuthError.WrongPassword:
                message = "Senha incorreta";
                break;
            case AuthError.InvalidEmail:
                message = "Email inválido";
                break;
            case AuthError.UserNotFound:
                message = "Conta não existe";
                break;
        }
        if (loginButton != null) loginButton.interactable = true;

        warningLoginText.text = message;

        yield break;
    }
    
    {
    if (LoginTask.Result != null && LoginTask.Result.User != null)
    {
    User = LoginTask.Result.User;
    if (User.IsEmailVerified){
        if (warningLoginText != null) warningLoginText.text = "";
        if (warningLoginText != null) warningLoginText.text = "Login bem-sucedido!";
        yield return new WaitForSeconds(2);
        warningLoginText.text = "";
        
        UIManager.instance.ButtonState(true);
        UIManager.instance.ToggleAuthUI(true);

        yield return new WaitForSeconds(2);
        pacientName.text = "";
        ClearLoginField();
        ClearRegisterField();
    }
    else
    {
            if (warningLoginText != null) 
            warningLoginText.text = "Por favor, valide seu e-mail antes de entrar.";
            if (loginButton != null) 
            loginButton.interactable = true;
            auth.SignOut();
    }
    }
    }
}

private IEnumerator SignOutRoutine()
{
    auth.SignOut();
    if(auth.CurrentUser == null)
    {
    warningGenericText.text = "Desconectado com sucesso!";
    yield return new WaitForSeconds(2);
    warningGenericText.text = "";
    UIManager.instance.CloseScreen();
    ClearLoginField();
    ClearRegisterField();
    UIManager.instance.ButtonState(false);
    UIManager.instance.ToggleAuthUI(false);
    }
    else
    {
        warningGenericText.text = "Erro ao desconectar. Tente novamente.";
        yield return new WaitForSeconds(2);
        warningGenericText.text = "";
    }
}

private bool IsPasswordComplex(string password)
{
    if (string.IsNullOrEmpty(password) || password.Length < 6) return false;

    bool hasUpper = password.Any(char.IsUpper);
    
    bool hasNumber = password.Any(char.IsDigit);
    
    bool hasSymbol = password.Any(c => !char.IsLetterOrDigit(c));

    return hasUpper && hasNumber && hasSymbol;
}

private IEnumerator Register(string _email, string _password, string _username)
{
    DatabaseReference dbreference = FirebaseDatabase.DefaultInstance.RootReference;

    Query usernameQuery = dbreference.Child("users").OrderByChild("username").EqualTo(_username);

    Task<DataSnapshot> checkUsernameTask = usernameQuery.GetValueAsync();

    yield return new WaitUntil(predicate: () => checkUsernameTask.IsCompleted);

    if (checkUsernameTask.IsFaulted)
    {
        UnityEngine.Debug.LogError("Falha de conexão");
        warningRegisterText.text = "Erro de conexão";
        yield break;
    }
    DataSnapshot usernameSnapshot = checkUsernameTask.Result;
    if (usernameSnapshot.Exists)
    {
        warningRegisterText.text = "Nome de usuário já existe";
        yield break;
    }
    else if (_username == "")
    {
        warningRegisterText.text = "Nome de usúario faltando";
        yield break;
    }
    else if (passwordRegisterField.text != passwordRegisterVerifyField.text)
    {
        warningRegisterText.text = "Senhas não coencidem";
        yield break;
    }
    else if (!IsPasswordComplex(_password))
    {
        warningRegisterText.text = "A senha requer no mínimo 6 caracteres, 1 maiúscula, 1 número e 1 símbolo.";
        yield break;
    }
    else if ((lgpdToggle != null && !lgpdToggle.isOn) || (termsToggle != null && !termsToggle.isOn))
    {
        warningRegisterText.text = "Você precisa aceitar a LGPD e os Termos de Uso para continuar.";
        yield break;
    }
    else 
    {
        Task<AuthResult> RegisterTask = auth.CreateUserWithEmailAndPasswordAsync(_email, _password);

        yield return new WaitUntil(predicate: () => RegisterTask.IsCompleted);

        if (RegisterTask.IsCanceled)
        {
            if (registerButton != null) registerButton.interactable = true;
            warningRegisterText.text = "Cadastro Cancelado (Verifique a conexão).";
            yield break;
        }

        if (RegisterTask.IsFaulted)
        {
            UnityEngine.Debug.LogWarning(message: $"Erro ao cadastrar. Erro: {RegisterTask.Exception}");

            FirebaseException firebaseEx = RegisterTask.Exception.GetBaseException() as FirebaseException;
            AuthError errorCode = (AuthError)firebaseEx.ErrorCode;

            string message = "Falha no cadastro!";
            switch (errorCode)
            {
                case AuthError.MissingEmail:
                    message = "Email em falta";
                    break;
                case AuthError.MissingPassword:
                    message = "Senha em falta";
                    break;
                case AuthError.WeakPassword:
                    message = "Senha fraca";
                    break;
                case AuthError.EmailAlreadyInUse:
                    message = "Email já em uso";
                    break;
            }
            if (registerButton != null) registerButton.interactable = true;
            warningRegisterText.text = message;
        }
        else
        {
            User = RegisterTask.Result.User;

            if (User != null)
            {
                UserProfile profile = new UserProfile { DisplayName = _username };
            
                Task ProfileTask = User.UpdateUserProfileAsync(profile);

                yield return new WaitUntil(predicate: () => ProfileTask.IsCompleted);

                if (ProfileTask.Exception != null)
                {
                    UnityEngine.Debug.LogWarning(message: $"Falha ao registrar tarefa: {ProfileTask.Exception}");
                    FirebaseException firebaseEx = ProfileTask.Exception.GetBaseException() as FirebaseException;
                    AuthError errorCode = (AuthError)firebaseEx.ErrorCode;
                    warningRegisterText.text = "Registro de nome de usuário falhou!";
                }
                Task emailTask = User.SendEmailVerificationAsync();

                yield return new WaitUntil(() => emailTask.IsCompleted);
                
                if (emailTask.Exception != null)
                {
                    UnityEngine.Debug.LogWarning($"Falha ao enviar e-mail: {emailTask.Exception}");
                    warningRegisterText.text = "Erro ao enviar e-mail de verificação.";
                }
                else
                {
                    warningRegisterText.text = "Cadastro concluído! Verifique seu e-mail para ativar a conta.";
                    UIManager.instance.LoginScreen();
                    ClearLoginField();
                    ClearRegisterField();
                    auth.SignOut();
                }
            }
        }
    }
}

private IEnumerator CreatePatient(string _patientname, string _sex, string _age, string _height, string _weight, string _notes) 
{
    string currentDoctorName = FirebaseAuth.DefaultInstance.CurrentUser.DisplayName;
    

    string encName = CryptoManager.Encrypt(_patientname);
    string encSex = CryptoManager.Encrypt(_sex);
    string encAge = CryptoManager.Encrypt(_age);
    string encHeight = CryptoManager.Encrypt(_height);
    string encWeight = CryptoManager.Encrypt(_weight);
    string encNotes = CryptoManager.Encrypt(_notes);


    PatientData newPatient = new PatientData(currentDoctorName, encName, encSex, encAge, encHeight, encWeight, encNotes);
    
    string json = JsonUtility.ToJson(newPatient);

    UnityEngine.Debug.LogWarning("JSON Gerado (Protegido): " + json);

    string uniquePatientId = DBreference.Child("users").Child(User.UserId).Child("patients").Push().Key;
    var DBTask = DBreference.Child("users").Child(User.UserId).Child("patients").Child(uniquePatientId).SetRawJsonValueAsync(json);

    yield return new WaitUntil(() => DBTask.IsCompleted);

    if (DBTask.Exception != null)
    {
        UnityEngine.Debug.LogWarning($"Failed to register task with {DBTask.Exception}");
    }
    else
    {
        SaveDataWarningText.text = "Paciente criado com sucesso!";
        yield return new WaitForSeconds(2);
        warningRegisterText.text = "";
        ClearPatientFields();
        UIManager.instance.CloseSubScreen();
    }
}

private IEnumerator FetchPatientAndExport(string patientId)
{
    // 1. Busca os dados pessoais do paciente
    Task<DataSnapshot> DBTask = DBreference.Child("users").Child(User.UserId).Child("patients").Child(patientId).GetValueAsync();
    
    yield return new WaitUntil(() => DBTask.IsCompleted);

    if (DBTask.Exception != null)
    {
        UnityEngine.Debug.LogWarning($"Erro ao buscar paciente: {DBTask.Exception}");
        yield break;
    }

    DataSnapshot snapshot = DBTask.Result;

    if (snapshot.Exists)
    {
        string json = snapshot.GetRawJsonValue();
        PatientData patientToExport = JsonUtility.FromJson<PatientData>(json);

        // Descriptografando os dados
        patientToExport.patientName = CryptoManager.Decrypt(patientToExport.patientName);
        patientToExport.patientSex = CryptoManager.Decrypt(patientToExport.patientSex);
        patientToExport.patientAge = CryptoManager.Decrypt(patientToExport.patientAge);
        patientToExport.patientHeight = CryptoManager.Decrypt(patientToExport.patientHeight);
        patientToExport.patientWeight = CryptoManager.Decrypt(patientToExport.patientWeight);
        patientToExport.patientNotes = CryptoManager.Decrypt(patientToExport.patientNotes);

        int[] topScores = new int[5];

        Task<DataSnapshot> scoresTask = DBreference.Child("users").Child(User.UserId).Child("patients").Child(patientId).Child("scores").GetValueAsync();
        yield return new WaitUntil(() => scoresTask.IsCompleted);

        if (scoresTask.Exception == null && scoresTask.Result.Exists)
        {
            List<ScoreData> allScores = new List<ScoreData>();
            foreach (var child in scoresTask.Result.Children)
            {
                ScoreData data = JsonUtility.FromJson<ScoreData>(child.GetRawJsonValue());
                allScores.Add(data);
            }

            for (int i = 1; i <= 5; i++)
            {
                string phaseName = i.ToString(); 
                
                int maxScore = allScores.Where(s => s.phaseName == phaseName)
                                        .Select(s => s.scoreValue)
                                        .DefaultIfEmpty(0)
                                        .Max();
                
                topScores[i - 1] = maxScore;
            }
        }

        string documentosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string pastaApp = Path.Combine(documentosPath, "Relatorios_K-Kopter");

        if (!Directory.Exists(pastaApp))
        {
            Directory.CreateDirectory(pastaApp);
        }

        string nomeArquivo = $"Relatorio_{patientToExport.patientName.Replace(" ", "_")}.pdf";
        string caminhoFinal = Path.Combine(pastaApp, nomeArquivo);

        PDFExportManager.GeneratePatientReport(patientToExport, caminhoFinal, topScores);
        
        UnityEngine.Debug.Log($"PDF salvo com sucesso em: {caminhoFinal}");
    }
    else
    {
        UnityEngine.Debug.LogWarning("Nenhum paciente encontrado com este ID.");
    }
}

public IEnumerator FetchAndDisplayPatients()
{
    if (cardsContainer == null)
    {
        UnityEngine.Debug.LogError("ERRO: O 'cardsContainer' está vazio! Volte na Unity e arraste o Content do ScrollView para o FirebaseManager.");
        yield break; 
    }

    if (patientCardPrefab == null)
    {
        UnityEngine.Debug.LogError("ERRO: O 'patientCardPrefab' está vazio! Arraste o seu Prefab azul para o FirebaseManager na Unity.");
        yield break;
    }

    if (User == null)
    {
        UnityEngine.Debug.LogError("ERRO: O objeto 'User' está vazio! Você tentou abrir o Dashboard sem fazer login antes.");
        yield break; 
    }

    if (DBreference == null)
    {
        UnityEngine.Debug.LogError("ERRO: 'DBreference' está vazio! O banco de dados não conectou.");
        yield break; 
    }

    foreach (Transform child in cardsContainer)
    {
        Destroy(child.gameObject);
    }

    var DBTask = DBreference.Child("users").Child(User.UserId).Child("patients").GetValueAsync();

    yield return new WaitUntil(() => DBTask.IsCompleted);

    if (DBTask.Exception != null)
    {
        UnityEngine.Debug.LogError($"Erro ao baixar pacientes: {DBTask.Exception}");
        yield break;
    }

    DataSnapshot snapshot = DBTask.Result;

    if (!snapshot.Exists)
    {
        warningDashboardText.text = "Nenhum paciente encontrado para este médico.";
        yield return new WaitForSeconds(2f);
        warningDashboardText.text = "";
    }

    foreach (DataSnapshot patientRecord in snapshot.Children)
    {
        string jsonText = patientRecord.GetRawJsonValue();
        PatientData loadedData = JsonUtility.FromJson<PatientData>(jsonText);

        // DESCRIPTOGRAFA OS DADOS AQUI (Antes de mandar para a UI)
        loadedData.patientName = CryptoManager.Decrypt(loadedData.patientName);
        loadedData.patientSex = CryptoManager.Decrypt(loadedData.patientSex);
        loadedData.patientAge = CryptoManager.Decrypt(loadedData.patientAge);
        loadedData.patientHeight = CryptoManager.Decrypt(loadedData.patientHeight);
        loadedData.patientWeight = CryptoManager.Decrypt(loadedData.patientWeight);
        loadedData.patientNotes = CryptoManager.Decrypt(loadedData.patientNotes);

        GameObject newCard = Instantiate(patientCardPrefab, cardsContainer);

        PatientCardUI cardScript = newCard.GetComponent<PatientCardUI>();
        if (cardScript != null)
        {
            // O cartão agora recebe os dados já limpos e legíveis!
            cardScript.SetupCard(loadedData, patientRecord.Key);
        }
    }

    UnityEngine.Debug.Log("Dashboard carregado com sucesso!");
}

private IEnumerator SaveScoreCoroutine(int score, string phase)
    {
        string dataHora = System.DateTime.Now.ToString("dd/MM/yyyy - HH:mm");
        string json = $"{{\"dateAndHour\":\"{dataHora}\", \"phaseName\":\"{phase}\", \"scoreValue\":{score}}}";

        string uniqueScoreId = DBreference.Child("users").Child(User.UserId)
            .Child("patients").Child(selectedPatientId).Child("scores").Push().Key;

        var DBTask = DBreference.Child("users").Child(User.UserId)
            .Child("patients").Child(selectedPatientId).Child("scores").Child(uniqueScoreId).SetRawJsonValueAsync(json);

        yield return new WaitUntil(() => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            UnityEngine.Debug.LogError($"Erro ao salvar score no Firebase: {DBTask.Exception}");
        }
        else
        {
            UnityEngine.Debug.Log($"Score de {score} pontos salvo com sucesso na fase {phase} para o paciente {selectedPatientId}!");
        }
    }
private IEnumerator UpdatePatientCoroutine(string patientId, string _name, string _sex, string _age, string _height, string _weight, string _notes)
{
    string currentDoctorName = User.DisplayName;
    
    string encName = CryptoManager.Encrypt(_name);
    string encSex = CryptoManager.Encrypt(_sex);
    string encAge = CryptoManager.Encrypt(_age);
    string encHeight = CryptoManager.Encrypt(_height);
    string encWeight = CryptoManager.Encrypt(_weight);
    string encNotes = CryptoManager.Encrypt(_notes);

    PatientData updatedPatient = new PatientData(currentDoctorName, encName, encSex, encAge, encHeight, encWeight, encNotes);
    string json = JsonUtility.ToJson(updatedPatient);

    var DBTask = DBreference.Child("users").Child(User.UserId).Child("patients").Child(patientId).SetRawJsonValueAsync(json);

    yield return new WaitUntil(() => DBTask.IsCompleted);

    if (DBTask.Exception != null)
    {
        UnityEngine.Debug.LogError($"ERRO DO FIREBASE: {DBTask.Exception}");
    }
    else
    {
        warningEditText.text = "Paciente atualizado no banco de dados!";
        yield return new WaitForSeconds(2);
        warningEditText.text = "";
        UIManager.instance.CloseSubScreen();
        UIManager.instance.UserDashboardScreen();
    }
}

private IEnumerator DeletePatientCoroutine(string patientId)
    {
        Task DBTask = DBreference.Child("users").Child(User.UserId).Child("patients").Child(patientId).RemoveValueAsync();

        yield return new WaitUntil(() => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            UnityEngine.Debug.LogWarning($"Erro ao deletar paciente: {DBTask.Exception}");
        }
        else
        {
            warningEditText.text = "Paciente excluído com sucesso do banco de dados!";
            yield return new WaitForSeconds(2);
            warningEditText.text = "";
            LoadDashboard();
        }
    }

    private IEnumerator DeleteAccountCoroutine()
    {
        if (User == null) yield break;
        Task DBTask = DBreference.Child("users").Child(User.UserId).RemoveValueAsync();
        yield return new WaitUntil(() => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            UnityEngine.Debug.LogError($"Erro ao apagar dados do banco: {DBTask.Exception}");
            if (warningGenericText != null) warningGenericText.text = "Erro ao limpar dados. Tente novamente.";
            yield break;
        }
        Task DeleteUserTask = User.DeleteAsync();
        yield return new WaitUntil(() => DeleteUserTask.IsCompleted);

        if (DeleteUserTask.Exception != null)
        {
            UnityEngine.Debug.LogError($"Erro ao deletar conta Auth: {DeleteUserTask.Exception}");
            
            if (warningGenericText != null) warningGenericText.text = "Por segurança, faça logout, logue novamente e tente excluir.";
        }
        else
        {
            warningGenericText.text = "Conta e todos os dados excluídos com sucesso!";
            yield return new WaitForSeconds(2);
            warningGenericText.text = "";
            User = null;
            auth.SignOut();
            UIManager.instance.CloseScreen();
            UIManager.instance.LoginScreen();
            UIManager.instance.ButtonState(false);
            ClearLoginField();
        }
    }

private IEnumerator UpdatePasswordCoroutine(string newPassword)
{
    if (User == null)
    {
        UnityEngine.Debug.LogWarning("Erro: Nenhum usuário logado para trocar a senha.");
        yield break;
    }

    Task updateTask = User.UpdatePasswordAsync(newPassword);

    yield return new WaitUntil(() => updateTask.IsCompleted);

    if (updateTask.IsCanceled)
    {
        warningGenericText.text = "Troca de senha cancelada.";
        yield return new WaitForSeconds(2);
        warningGenericText.text = "";
        yield break;
    }

    if (updateTask.IsFaulted)
    {

        warningGenericText.text = "Erro ao alterar a senha. Tente deslogar e logar novamente.";
        yield break;
    }
    warningGenericText.text = "Senha atualizada com sucesso!";
    yield return new WaitForSeconds(2);
    warningGenericText.text = "";
}

private IEnumerator SendPasswordResetEmail(string email)
    {
        Task resetTask = auth.SendPasswordResetEmailAsync(email);

        yield return new WaitUntil(() => resetTask.IsCompleted);

        if (resetTask.IsCanceled)
        {
            UnityEngine.Debug.LogWarning("Recuperação de senha cancelada.");
            warningGenericText.text = "Operação cancelada.";
            yield return new WaitForSeconds(3);
            warningGenericText.text = "";
            yield break;
        }

        if (resetTask.IsFaulted)
        {
            UnityEngine.Debug.LogError($"Erro ao enviar e-mail de recuperação: {resetTask.Exception}");
            warningGenericText.text = "Erro ao enviar e-mail. Verifique o endereço digitado.";
            yield return new WaitForSeconds(3);
            warningGenericText.text = "";
            yield break;
        }

        UnityEngine.Debug.Log("E-mail de recuperação enviado com sucesso!");
        warningGenericText.text = "E-mail enviado! Verifique sua caixa de entrada (e o Spam).";
        yield return new WaitForSeconds(3);
        warningGenericText.text = "";
        forgotPasswordEmailField.text = ""; // Limpa o campo após enviar
    }

public void PreFillEditFields(PatientData data)
    {
        if (editPatientName != null) editPatientName.text = data.patientName;
        if (editPatientAge != null) editPatientAge.text = data.patientAge;
        if (editPatientHeight != null) editPatientHeight.text = data.patientHeight;
        if (editPatientWeight != null) editPatientWeight.text = data.patientWeight;
        if (editPatientNotes != null) editPatientNotes.text = data.patientNotes;
        originalPatientSex = data.patientSex;
    }

private void OnApplicationQuit()
    {
        if (auth != null && auth.CurrentUser != null)
        {
            auth.SignOut();
            UnityEngine.Debug.Log("Sessão limpa com sucesso antes de fechar.");
        }
    }
}