using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Firebase.Database;
using System.Collections;
using UnityEngine.SceneManagement;

public class PatientDropdownSelector : MonoBehaviour
{
    [SerializeField] private TMP_Dropdown patientDropdown;
    
    private List<string> patientIdsList = new List<string>();

    private void Start()
    {
        if (patientDropdown != null)
        {
            patientDropdown.onValueChanged.RemoveAllListeners();
            patientDropdown.onValueChanged.AddListener(HandleDropdownValueChanged);
        }
    }

    private void OnEnable()
    {
        InitializeSelector();
    }

    public void InitializeSelector()
    {
        StartCoroutine(FetchAndPopulateDropdown());
    }

    private IEnumerator FetchAndPopulateDropdown()
    {
        patientDropdown.ClearOptions();
        patientIdsList.Clear();

        List<string> options = new List<string>();

        FirebaseManager firebaseManager = Object.FindFirstObjectByType<FirebaseManager>();
        if (firebaseManager == null || firebaseManager.DBreference == null || firebaseManager.User == null)
        {
            Debug.LogError("FirebaseManager ou referencia do usuário está nula!");
            yield break;
        }

        var DBTask = firebaseManager.DBreference.Child("users").Child(firebaseManager.User.UserId).Child("patients").GetValueAsync();
        yield return new WaitUntil(() => DBTask.IsCompleted);

        if (DBTask.Exception != null)
        {
            Debug.LogError($"Falha ao buscar pacientes: {DBTask.Exception}");
            yield break;
        }

        DataSnapshot snapshot = DBTask.Result;
        if (!snapshot.Exists)
        {
            Debug.LogWarning("Nenhum paciente encontrado para preencher o dropdown.");
            yield break;
        }

        foreach (DataSnapshot patientRecord in snapshot.Children)
        {
            string jsonText = patientRecord.GetRawJsonValue();
            PatientData patientData = JsonUtility.FromJson<PatientData>(jsonText);

            string DescripName = CryptoManager.Decrypt(patientData.patientName);
            
            string DescripAge = CryptoManager.Decrypt(patientData.patientAge);

            string displayText = $"{DescripName} ({DescripAge} anos)";

            options.Add(displayText); 
            
            patientIdsList.Add(patientRecord.Key); 
        }

        patientDropdown.AddOptions(options);

        if (!string.IsNullOrEmpty(FirebaseManager.selectedPatientId))
        {
            int savedIndex = patientIdsList.IndexOf(FirebaseManager.selectedPatientId);
            if (savedIndex != -1)
            {
                patientDropdown.value = savedIndex;
            }
        }
        else if (patientIdsList.Count > 0)
        {
            HandleDropdownValueChanged(0);
        }
    }

    public void LockInPatientAndLoadPhase(string nomeDaCenaDaFase)
    {
        if (patientIdsList == null || patientIdsList.Count == 0)
        {
            UnityEngine.Debug.LogWarning("Aguarde a lista de pacientes carregar ou cadastre um paciente primeiro!");
            return;
        }

        int indiceExato = patientDropdown.value;
        
        FirebaseManager.selectedPatientId = patientIdsList[indiceExato];

        UnityEngine.Debug.Log($"ID cravada com sucesso: {FirebaseManager.selectedPatientId}. Iniciando fase...");

        UnityEngine.SceneManagement.SceneManager.LoadScene(nomeDaCenaDaFase);
    }

    private void HandleDropdownValueChanged(int index)
    {
        if (index >= 0 && index < patientIdsList.Count)
        {
            FirebaseManager.selectedPatientId = patientIdsList[index];
            Debug.Log($"Active session patient changed to ID: {FirebaseManager.selectedPatientId}");
        }
    }
}