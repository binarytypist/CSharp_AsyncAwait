public class FileStorage
{
    public async Task SaveAsync(
        string fileName,
        string content,
        CancellationToken cancellationToken)
    {
        Console.WriteLine(
            $"Saving {fileName}..."
        );

        await File.WriteAllTextAsync(
            $"output-{fileName}",
            content,
            cancellationToken
        );
    }
}