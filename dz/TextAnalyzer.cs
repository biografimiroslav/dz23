using System.Text.RegularExpressions;

namespace dz;

public static class TextAnalyzer
{
    public static async Task<TextReport> AnalyzeAsync(string text)
    {
        var taskChars = Task.Run(() => text.Length);
        var taskCharsNoSpaces = Task.Run(() => text.Count(c => !char.IsWhiteSpace(c)));

        var taskWords = Task.Run(() =>
        {
            if (string.IsNullOrWhiteSpace(text)) return 0;
            var matches = Regex.Matches(text, @"[\p{L}\p{N}]+(?:['-][\p{L}\p{N}]+)*");
            return matches.Count;
        });

        var taskSentences = Task.Run(() => ExtractSentences(text));

        await Task.WhenAll(taskChars, taskCharsNoSpaces, taskWords, taskSentences);

        var sentences = await taskSentences;

        var taskQuestions = Task.Run(() => sentences.Count(s => s.EndsWith('?') || s.Contains('?')));
        var taskExclamations = Task.Run(() => sentences.Count(s => s.EndsWith('!') || s.Contains('!')));

        await Task.WhenAll(taskQuestions, taskExclamations);

        return new TextReport
        {
            TotalCharacters = await taskChars,
            CharactersWithoutSpaces = await taskCharsNoSpaces,
            TotalWords = await taskWords,
            TotalSentences = sentences.Count,
            QuestionSentences = await taskQuestions,
            ExclamationSentences = await taskExclamations
        };
    }

    private static List<string> ExtractSentences(string text)
    {
        var list = new List<string>();
        if (string.IsNullOrWhiteSpace(text))
        {
            return list;
        }

        var matches = Regex.Matches(text, @"[^.!?]+[.!?]+");
        foreach (Match m in matches)
        {
            string s = m.Value.Trim();
            if (!string.IsNullOrWhiteSpace(s))
            {
                list.Add(s);
            }
        }

        if (list.Count == 0 && !string.IsNullOrWhiteSpace(text))
        {
            list.Add(text.Trim());
        }

        return list;
    }
}
