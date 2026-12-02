using CSharpLearning.Domain;


Document original = new Document
{
    Id = "DOC-001",
    Status = "Pending",
    Version = 1,
};

Document referenceCopy = original;
referenceCopy.Status = "Approved";
referenceCopy.Version++;
original.DisplayInfo();

Document independentCopy = new Document
{
    Id = original.Id,
    Status = original.Status,
    Version = original.Version,
};

independentCopy.Status = "Archived";
independentCopy.DisplayInfo();
original.DisplayInfo();