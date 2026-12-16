using UnityEngine;
using PdfSharpCore.Pdf;
using PdfSharpCore.Drawing;
using System.IO;
using System.Collections.Generic; // Necessário para usar List<>

public class PDFExportManager : MonoBehaviour
{
    public static void GeneratePatientReport(PatientData patient, string filePath, string[] relatorioFases, string dataUltimaSessao)
    {
        PdfDocument document = new PdfDocument();
        
        document.Info.Title = $"Relatório Médico - {patient.patientName} - {dataUltimaSessao}";

        PdfPage page = document.AddPage();
        XGraphics gfx = XGraphics.FromPdfPage(page);

        XFont titleFont = new XFont("Arial", 18, XFontStyle.Bold);
        XFont bodyFont = new XFont("Arial", 12, XFontStyle.Regular);

        gfx.DrawString("Ficha Médica do Paciente", titleFont, XBrushes.DarkBlue, new XRect(0, 40, page.Width, 50), XStringFormats.TopCenter);

        int startY = 100;
        int spacing = 30;

        gfx.DrawString($"Responsável Técnico: {patient.doctorName}", bodyFont, XBrushes.Black, 50, startY);
        gfx.DrawString($"Nome: {patient.patientName}", bodyFont, XBrushes.Black, 50, startY + spacing);
        gfx.DrawString($"Sexo: {patient.patientSex}", bodyFont, XBrushes.Black, 50, startY + (spacing * 2));
        gfx.DrawString($"Idade: {patient.patientAge} anos", bodyFont, XBrushes.Black, 50, startY + (spacing * 3));
        gfx.DrawString($"Altura: {patient.patientHeight}m", bodyFont, XBrushes.Black, 50, startY + (spacing * 4));
        gfx.DrawString($"Peso: {patient.patientWeight}kg", bodyFont, XBrushes.Black, 50, startY + (spacing * 5));
        
        gfx.DrawString($"Última Sessão: {dataUltimaSessao}", new XFont("Arial", 12, XFontStyle.Bold), XBrushes.DarkRed, 50, startY + (spacing * 6));
        
        gfx.DrawString("Anotações:", new XFont("Arial", 12, XFontStyle.Bold), XBrushes.Black, 50, startY + (spacing * 8));
        
        
        string notasSeguras = string.IsNullOrEmpty(patient.patientNotes) ? "Nenhuma anotação registrada." : patient.patientNotes;
        List<string> linhasDeNotas = SplitTextIntoLines(notasSeguras, 85);

        int currentNoteY = startY + (spacing * 9);
        int espacamentoLinhaTexto = 15;

        foreach (string linha in linhasDeNotas)
        {
            gfx.DrawString(linha, bodyFont, XBrushes.Black, 50, currentNoteY);
            currentNoteY += espacamentoLinhaTexto; 
        }
        

        int scoresStartY = startY + (spacing * 9) + 190; 
        
        gfx.DrawString("Desempenho Motor (Recordes por Fase):", new XFont("Arial", 12, XFontStyle.Bold), XBrushes.Black, 50, scoresStartY);

        for (int i = 0; i < relatorioFases.Length; i++)
        {
            int currentY = scoresStartY + 25 + (i * 20); 
            
            gfx.DrawString(relatorioFases[i], bodyFont, XBrushes.Black, 50, currentY);
        }
                
        gfx.DrawString($"Responsável: Técnico(a). {patient.doctorName}", new XFont("Arial", 10, XFontStyle.Italic), XBrushes.Gray, new XRect(0, page.Height - 50, page.Width, 50), XStringFormats.Center);

        document.Save(filePath);
        UnityEngine.Debug.Log($"PDF exportado com sucesso para: {filePath}");
    }

    private static List<string> SplitTextIntoLines(string text, int maxCharsPerLine)
    {
        List<string> lines = new List<string>();
        if (string.IsNullOrEmpty(text)) return lines;

        string[] paragraphs = text.Split(new[] { "\r\n", "\r", "\n" }, System.StringSplitOptions.None);

        foreach (string paragraph in paragraphs)
        {
            string[] words = paragraph.Split(' ');
            string currentLine = "";

            foreach (string word in words)
            {
                if ((currentLine + word).Length > maxCharsPerLine)
                {
                    if (!string.IsNullOrEmpty(currentLine))
                    {
                        lines.Add(currentLine.TrimEnd());
                    }
                    currentLine = word + " ";
                }
                else
                {
                    currentLine += word + " ";
                }
            }

            if (!string.IsNullOrEmpty(currentLine))
            {
                lines.Add(currentLine.TrimEnd());
            }
        }

        return lines;
    }
}