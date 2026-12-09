namespace BuildingBlocks.Exceptions;

public class AlreadyExistException : Exception
{
    public AlreadyExistException(string message) : base(message)
    {
    }

    public AlreadyExistException(string name, object key) : base($"{name} with {key} already exist.")
    {
    }

    public AlreadyExistException(string name, string key) : base($"{name} with {key} already exist.")
    {
    }

    public AlreadyExistException(string name, Guid key) : base($"{name} with {key} already exist.")
    {
    }

    public AlreadyExistException(string name, int key) : base($"{name} with {key} already exist.")
    {
    }
}
