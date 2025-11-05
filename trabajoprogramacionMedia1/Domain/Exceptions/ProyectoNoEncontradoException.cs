using System;

namespace trabajoprogramacionMedia1.Domain.Exceptions;

public class ProyectoNoEncontradoException : Exception
{
    public ProyectoNoEncontradoException(string mensaje) : base(mensaje) { }
}
