using System;

namespace FloraDex.Web.Exceptions;

public class NoResponseFromAiException : Exception
{
    public NoResponseFromAiException() : base("No response from AI model.")
    {
    }

    public NoResponseFromAiException(string message) : base(message)
    {
    }

    public NoResponseFromAiException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
