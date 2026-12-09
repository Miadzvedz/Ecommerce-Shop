namespace BuildingBlocks.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }

    public NotFoundException(string name, object key) : base ($"{name} with {key} was not found.")
    {          
    }

    public NotFoundException(string name, string key) : base($"{name} with {key} was not found.")
    {
    }

    public NotFoundException(string name, Guid key) : base($"{name} with {key} was not found.")
    {
    }

    public NotFoundException(string name, int key) : base($"{name} with {key} was not found.")
    {
    }
}
