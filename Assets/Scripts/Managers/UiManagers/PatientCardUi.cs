using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.IO;
using System;
using System.Collections.Generic;
using System.Linq;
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
    [SerializeField] GameObject exclusionConfirm;
    private int[] patientTopScores = new int[5]; 
    private string[] patientReportLines = new string[5];
    private string dataUltimaSessao = "Nenhum registro";
    
    [Header("Scores UI")]
    public TMP_Text scoresText;
    public TMP_Text warningGenericText;
    
    [Header("Actions")]
    public Button exportPdfButton;
    

    private PatientData currentPatientData;
    private string currentPatientId;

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

        LoadTopScores();
    }

    public void ShowExclusionConfirm()
    {
        if (exclusionConfirm != null)
        {
            exclusionConfirm.SetActive(true);
        }
    }

    public void HideExclusionConfirm()
    {
        if (exclusionConfirm != null)
        {
            exclusionConfirm.SetActive(false);
        }
    }

    private async void LoadTopScores()
    {
        if (scoresText != null) scoresText.text = "Carregando notas...";

        
        if (FirebaseManager.Instance == null) return;

        var snapshot = await FirebaseManager.Instance.DBreference.Child("users").Child(FirebaseManager.Instance.User.UserId)
            .Child("patients").Child(currentPatientId).Child("scores").GetValueAsync();

        if (!snapshot.Exists)
        {
            if (scoresText != null) scoresText.text = "Nenhuma partida jogada.";
            
            for (int i = 0; i < 5; i++)
            {
                patientReportLines[i] = $"Fase {i + 1}: Nenhuma partida registrada.";
            }
            return;
        }

        List<ScoreData> allScores = new List<ScoreData>();
        foreach (var child in snapshot.Children)
        {
            ScoreData data = JsonUtility.FromJson<ScoreData>(child.GetRawJsonValue());
            allScores.Add(data);
        }

        if (allScores.Count > 0)
        {
            var partidaMaisRecente = allScores.OrderByDescending(s => 
                System.DateTime.ParseExact(s.dateAndHour, "dd/MM/yyyy - HH:mm", System.Globalization.CultureInfo.InvariantCulture)
            ).FirstOrDefault();

            if (partidaMaisRecente != null)
            {
                dataUltimaSessao = partidaMaisRecente.dateAndHour;
            }
        }

        for (int i = 1; i <= 5; i++)
        {
            string phaseName = i.ToString(); 
            
            var melhorPartida = allScores.Where(s => s.phaseName == phaseName)
                                         .OrderByDescending(s => s.scoreValue)
                                         .FirstOrDefault();

            if (melhorPartida != null && melhorPartida.scoreValue > 0)
            {
                patientTopScores[i - 1] = melhorPartida.scoreValue; 
                patientReportLines[i - 1] = $"Fase {i}: {melhorPartida.scoreValue} pontos (Data: {melhorPartida.dateAndHour})"; 
            }
            else
            {
                patientTopScores[i - 1] = 0;
                patientReportLines[i - 1] = $"Fase {i}: Nenhuma partida registrada.";
            }
        }

        if (scoresText != null)
        {
            scoresText.text = $"F1: {patientTopScores[0]} | F2: {patientTopScores[1]} | F3: {patientTopScores[2]} | F4: {patientTopScores[3]} | F5: {patientTopScores[4]}";
        }
    }

    private void ExportThisPatient()
    {
        string documentosPath = System.Environment.GetFolderPath(System.Environment.SpecialFolder.MyDocuments);
        string pastaApp = Path.Combine(documentosPath, "Relatorios_K-Kopter");

        if (!Directory.Exists(pastaApp))
        {
            Directory.CreateDirectory(pastaApp);
        }

        string nomeArquivo = $"Relatorio_{currentPatientData.patientName.Replace(" ", "_")}.pdf";
        string caminhoFinal = Path.Combine(pastaApp, nomeArquivo);

        PDFExportManager.GeneratePatientReport(currentPatientData, caminhoFinal, patientReportLines, dataUltimaSessao);
        
        if (UIManager.instance != null)
        {
            UIManager.instance.ShowGenericWarning($"PDF gerado e salvo em: {caminhoFinal}");
        }
    }

    public void DeleteThisPatientButton()
    {
        if (FirebaseManager.Instance != null)
        {
            FirebaseManager.Instance.DeletePatient(currentPatientId);
        }
    }

    public void OpenEditScreen()
    {
        if (FirebaseManager.Instance != null)
        {
            UIManager.instance.OpenEditPatientScreen(currentPatientData, currentPatientId);
        }
    }
}