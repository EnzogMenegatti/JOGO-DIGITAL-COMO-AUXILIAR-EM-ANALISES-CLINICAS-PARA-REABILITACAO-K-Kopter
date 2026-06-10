using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq; // Necessário para o .Max() e .Where()
using System.Threading.Tasks;
using Firebase.Database;

public class PatientCardUI : MonoBehaviour
{
    [Header("UI Elements")]
    public TMP_Text nameText;
    public TMP_Text ageText;
    public TMP_Text heightText;
    public TMP_Text weightText;
    public TMP_Text notesText;
    
    [Header("Scores UI")]
    public TMP_Text scoresText; // Arraste um Text (TMP) aqui para mostrar as notas no cartão
    
    [Header("Actions")]
    public Button exportPdfButton;

    private PatientData currentPatientData;
    private string currentPatientId;
    
    // Variável para guardar os recordes e mandar para o PDF depois
    private int[] patientTopScores = new int[5]; 

    public void SetupCard(PatientData patient, string firebaseId)
    {
        currentPatientData = patient;
        currentPatientId = firebaseId;

        nameText.text = patient.patientName;
        ageText.text = patient.patientAge + " anos";
        heightText.text = patient.patientHeight + "m";
        weightText.text = patient.patientWeight + "kg";
        notesText.text = patient.patientNotes;

        if (exportPdfButton != null)
        {
            exportPdfButton.onClick.RemoveAllListeners(); 
            exportPdfButton.onClick.AddListener(ExportThisPatient); 
        }

        // Inicia a busca pelas maiores pontuações assim que o cartão é criado
        LoadTopScores();
    }

    private async void LoadTopScores()
    {
        if (scoresText != null) scoresText.text = "Carregando notas...";

        FirebaseManager firebase = UnityEngine.Object.FindFirstObjectByType<FirebaseManager>();
        if (firebase == null) return;

        var snapshot = await firebase.DBreference.Child("users").Child(firebase.User.UserId)
            .Child("patients").Child(currentPatientId).Child("scores").GetValueAsync();

        if (!snapshot.Exists)
        {
            if (scoresText != null) scoresText.text = "Nenhuma partida jogada.";
            return;
        }

        // Transforma o JSON do Firebase em uma lista de objetos
        List<ScoreData> allScores = new List<ScoreData>();
        foreach (var child in snapshot.Children)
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

            patientTopScores[i - 1] = maxScore;
        }

        // Mostra no cartão da Unity
        if (scoresText != null)
        {
            scoresText.text = $"F1: {patientTopScores[0]} | F2: {patientTopScores[1]} | F3: {patientTopScores[2]} | F4: {patientTopScores[3]} | F5: {patientTopScores[4]}";
        }
    }

    public void OpenEditMenuButton()
    {
        UIManager.instance.OpenEditPatientScreen(currentPatientData, currentPatientId);
    }

    private void ExportThisPatient()
    {
        string documentosPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string pastaApp = Path.Combine(documentosPath, "Relatorios_K-Kopter");

        if (!Directory.Exists(pastaApp))
        {
            Directory.CreateDirectory(pastaApp);
        }

        string nomeArquivo = $"Relatorio_{currentPatientData.patientName.Replace(" ", "_")}.pdf";
        string caminhoFinal = Path.Combine(pastaApp, nomeArquivo);

        // ENVIAMOS AS NOTAS JUNTO COM OS DADOS E O CAMINHO!
        PDFExportManager.GeneratePatientReport(currentPatientData, caminhoFinal, patientTopScores);
        
        UnityEngine.Debug.Log($"PDF gerado e salvo em: {caminhoFinal}");
    }

    public void DeleteThisPatientButton()
    {
        FirebaseManager firebase = UnityEngine.Object.FindFirstObjectByType<FirebaseManager>();
        if (firebase != null)
        {
            firebase.DeletePatient(currentPatientId);
        }
    }
}