namespace CSharpLearning.Domain;

public class Document
{
    public string Id { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending";
    public int Version { get; set; } = 1;

    public void DisplayInfo()
    {
        Console.WriteLine($"Id: {Id} | Status: {Status} | Version: {Version}");
    }
}
