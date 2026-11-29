using System.Text;

namespace dz;

public class TextReport
{
    public int TotalCharacters { get; set; }
    public int CharactersWithoutSpaces { get; set; }
    public int TotalWords { get; set; }
    public int TotalSentences { get; set; }
    public int QuestionSentences { get; set; }
    public int ExclamationSentences { get; set; }

    public string ToFormattedString()
    {
        var sb = new StringBuilder();
        sb.AppendLine("==========================================================");
        sb.AppendLine("                   ЗВІТ АНАЛІЗУ ТЕКСТУ                    ");
        sb.AppendLine("==========================================================");
        sb.AppendLine($"Дата та час аналізу:          {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine("----------------------------------------------------------");
        sb.AppendLine($"• Загальна кількість речень:   {TotalSentences}");
        sb.AppendLine($"• Загальна кількість символів: {TotalCharacters} (без пробілів: {CharactersWithoutSpaces})");
        sb.AppendLine($"• Загальна кількість слів:     {TotalWords}");
        sb.AppendLine($"• Питальних речень:           {QuestionSentences}");
        sb.AppendLine($"• Окличних речень:            {ExclamationSentences}");
        sb.AppendLine("==========================================================");
        return sb.ToString();
    }
}
