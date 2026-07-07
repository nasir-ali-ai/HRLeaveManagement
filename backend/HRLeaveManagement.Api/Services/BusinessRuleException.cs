namespace HRLeaveManagement.Api.Services;

/// <summary>Thrown when a business rule is violated (e.g. insufficient balance, overlapping request). Mapped to HTTP 400.</summary>
public class BusinessRuleException : Exception
{
    public BusinessRuleException(string message) : base(message)
    {
    }
}

/// <summary>Thrown when a requested entity does not exist. Mapped to HTTP 404.</summary>
public class NotFoundException : Exception
{
    public NotFoundException(string message) : base(message)
    {
    }
}
