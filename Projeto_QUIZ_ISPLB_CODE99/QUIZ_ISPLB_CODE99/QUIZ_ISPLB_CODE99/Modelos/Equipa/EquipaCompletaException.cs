using System;

namespace QUIZ_ISPLB_CODE99.Equipas;

public class EquipaCompletaException : Exception
{
    public EquipaCompletaException(string mensagem)
        : base(mensagem)
    {
    }
}