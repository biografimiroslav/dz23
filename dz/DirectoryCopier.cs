using System.IO;

namespace dz;

public class DirectoryCopier
{
    public async Task CopyDirectoryAsync(string sourceDir, string targetDir, IProgress<CopyProgressInfo> progress, CancellationToken cancellationToken)
    {
        if (!Directory.Exists(sourceDir))
        {
            throw new DirectoryNotFoundException($"Вихідну директорію не знайдено: {sourceDir}");
        }

        Directory.CreateDirectory(targetDir);

        var allFiles = Directory.GetFiles(sourceDir, "*", SearchOption.AllDirectories);
        long totalBytes = 0;

        foreach (var file in allFiles)
        {
            var info = new FileInfo(file);
            totalBytes += info.Length;
        }

        int totalFiles = allFiles.Length;
        int copiedFiles = 0;
        long copiedBytes = 0;

        var progressInfo = new CopyProgressInfo
        {
            TotalFiles = totalFiles,
            TotalBytes = totalBytes,
            CopiedFiles = 0,
            CopiedBytes = 0,
            CurrentFileName = totalFiles > 0 ? "Підготовка до копіювання..." : "Файли відсутні"
        };
        progress.Report(progressInfo);

        if (totalFiles == 0)
        {
            return;
        }

        byte[] buffer = new byte[81920];

        foreach (var sourceFile in allFiles)
        {
            cancellationToken.ThrowIfCancellationRequested();

            string relativePath = Path.GetRelativePath(sourceDir, sourceFile);
            string destinationFile = Path.Combine(targetDir, relativePath);
            string? destinationFolder = Path.GetDirectoryName(destinationFile);

            if (!string.IsNullOrEmpty(destinationFolder) && !Directory.Exists(destinationFolder))
            {
                Directory.CreateDirectory(destinationFolder);
            }

            progressInfo.CurrentFileName = Path.GetFileName(sourceFile);
            progress.Report(progressInfo);

            await using (var sourceStream = new FileStream(sourceFile, FileMode.Open, FileAccess.Read, FileShare.Read, 81920, true))
            await using (var destinationStream = new FileStream(destinationFile, FileMode.Create, FileAccess.Write, FileShare.None, 81920, true))
            {
                int bytesRead;
                while ((bytesRead = await sourceStream.ReadAsync(buffer, 0, buffer.Length, cancellationToken)) > 0)
                {
                    await destinationStream.WriteAsync(buffer, 0, bytesRead, cancellationToken);
                    copiedBytes += bytesRead;
                    progressInfo.CopiedBytes = copiedBytes;
                    progress.Report(progressInfo);
                }
            }

            copiedFiles++;
            progressInfo.CopiedFiles = copiedFiles;
            progress.Report(progressInfo);
        }
    }
}
