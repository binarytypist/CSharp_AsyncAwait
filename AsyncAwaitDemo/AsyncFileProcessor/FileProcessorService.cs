public class FileProcessorService
{
    public async Task<string> ProcessAsync(
        string content,
        CancellationToken cancellationToken)
    {
        Console.WriteLine(
            "Processing file..."
        );

        cancellationToken.ThrowIfCancellationRequested();

        return await Task.Run(
            () => content.ToUpperInvariant(),
            cancellationToken
        );
    }
}