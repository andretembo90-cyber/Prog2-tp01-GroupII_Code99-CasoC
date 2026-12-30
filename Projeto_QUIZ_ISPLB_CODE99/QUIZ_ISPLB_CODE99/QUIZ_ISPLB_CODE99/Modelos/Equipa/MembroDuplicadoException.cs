using System;

namespace QUIZ_ISPLB_CODE99.Equipas;

public class MembroDuplicadoException : Exception
{
    public MembroDuplicadoException(string mensagem)
        : base(mensagem)
    {
    }
}