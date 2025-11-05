using System;

namespace trabajoprogramacionMedia1.Domain.Exceptions;

public class TareaInvalidaException : Exception
{
    public TareaInvalidaException(string mensaje) : base(mensaje) { }
}
