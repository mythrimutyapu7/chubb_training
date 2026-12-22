namespace OOPAssignments;

public interface IFileStorage
{
    void Save(string fileName);
    void Delete(string fileName);
}

class LocalFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine(fileName + " saved locally");
    }

    public void Delete(string fileName)
    {
        Console.WriteLine(fileName + " deleted locally");
    }
}

class AzureFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine(fileName + " saved in Azure");
    }

    public void Delete(string fileName)
    {
        Console.WriteLine(fileName + " deleted from Azure");
    }
}

class AwsFileStorage : IFileStorage
{
    public void Save(string fileName)
    {
        Console.WriteLine(fileName + " saved in AWS");
    }

    public void Delete(string fileName)
    {
        Console.WriteLine(fileName + " deleted from AWS");
    }
}

class FileManager
{
    public void Upload(IFileStorage storage, string fileName)
    {
        storage.Save(fileName);
    }

    public void Upload(IFileStorage storage, string[] fileNames)
    {
        foreach (string file in fileNames)
        {
            storage.Save(file);
        }
    }
}