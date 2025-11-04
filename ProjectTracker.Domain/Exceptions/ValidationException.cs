using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProjectTracker.Domain.Exceptions;

public class ValidationException : DomainException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationException()
        : base("Une ou plusieurs erreurs de validation se sont produites.", "VALIDATION_ERROR")
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string message)
        : base(message)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string message, Exception innerException)
        : base(message, innerException)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(string message, string? errorCode = null)
        : base(message, errorCode)
    {
        Errors = new Dictionary<string, string[]>();
    }

    public ValidationException(IDictionary<string, string[]> errors)
        : base("Une ou plusieurs erreurs de validation se sont produites.", "VALIDATION_ERROR")
    {
        Errors = errors;
    }

    public void AddError(string field, string error)
    {
        if (Errors.TryGetValue(field, out var existingErrors))
        {
            var list = existingErrors.ToList();
            list.Add(error);
            Errors[field] = list.ToArray();
        }
        else
        {
            Errors[field] = new[] { error };
        }
    }
}
