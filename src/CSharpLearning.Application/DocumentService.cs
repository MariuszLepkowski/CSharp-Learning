using CSharpLearning.Domain;

namespace CSharpLearning.Application;

public class DocumentService
{
    public void Process(Document document)
    {
        Console.WriteLine($"Processing document: {document.Id}");
    }
}
