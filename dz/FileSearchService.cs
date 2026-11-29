using System.IO;
using System.Text.RegularExpressions;

namespace dz;

public class FileSearchService
{
    public async Task<List<SearchResultItem>> SearchAsync(
        string directoryPath,
        string searchWord,
        bool matchCase,
        bool onlyFilesWithMatches,
        IProgress<SearchProgressInfo> progress,
        CancellationToken cancellationToken)
    {
        if (!Directory.Exists(directoryPath))
        {
            throw new DirectoryNotFoundException($"Директорію не знайдено: {directoryPath}");
        }

        var results = new List<SearchResultItem>();
        var allFiles = Directory.GetFiles(directoryPath, "*", SearchOption.AllDirectories);
        int totalFiles = allFiles.Length;
        int processedFiles = 0;
        int matchesCount = 0;

        var progressInfo = new SearchProgressInfo
        {
            TotalFiles = totalFiles,
            ProcessedFiles = 0,
            MatchesCount = 0,
            CurrentFileName = totalFiles > 0 ? "Початок аналізу..." : "Файли відсутні"
        };
        progress.Report(progressInfo);

        if (totalFiles == 0)
        {
            return results;
        }

        RegexOptions regexOptions = RegexOptions.Compiled;
        if (!matchCase)
        {
            regexOptions |= RegexOptions.IgnoreCase;
        }

        string escapedWord = Regex.Escape(searchWord);
        var regex = new Regex(escapedWord, regexOptions);

        foreach (var filePath in allFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string fileName = Path.GetFileName(filePath);
            progressInfo.CurrentFileName = fileName;
            progressInfo.ProcessedFiles = processedFiles;
            progress.Report(progressInfo);

            int occurrences = 0;
            long fileSize = 0;

            try
            {
                var fileInfo = new FileInfo(filePath);
                fileSize = fileInfo.Length;

                if (fileSize <= 50 * 1024 * 1024)
                {
                    string content = await File.ReadAllTextAsync(filePath, cancellationToken);
                    occurrences = regex.Matches(content).Count;
                }
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch
            {
                occurrences = 0;
            }

            if (occurrences > 0)
            {
                matchesCount++;
                progressInfo.MatchesCount = matchesCount;
            }

            if (!onlyFilesWithMatches || occurrences > 0)
            {
                results.Add(new SearchResultItem
                {
                    FileName = fileName,
                    FilePath = filePath,
                    OccurrencesCount = occurrences,
                    FileSizeBytes = fileSize
                });
            }

            processedFiles++;
            progressInfo.ProcessedFiles = processedFiles;
            progress.Report(progressInfo);
        }

        return results;
    }
}
