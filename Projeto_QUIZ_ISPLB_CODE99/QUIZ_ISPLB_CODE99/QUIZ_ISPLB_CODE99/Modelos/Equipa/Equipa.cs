using System;
using System.Collections.Generic;
using QUIZ_ISPLB_CODE99.Modelos.Pessoas;

namespace QUIZ_ISPLB_CODE99.Equipas;

public class Equipa
{
	private string nome = string.Empty;
	private List<Membro> membros = new List<Membro>();

	public const int MaximoMembros = 6;

	public string Nome
	{
		get { return nome; }
		private set { nome = value; }
	}

	public IReadOnlyList<Membro> Membros
	{
		get { return membros.AsReadOnly(); }
	}

	public Equipa(string nome)
	{
		if (string.IsNullOrWhiteSpace(nome))
			throw new ArgumentException("O nome da equipa é obrigatório.");

		Nome = nome.Trim();
	}

	public void AdicionarMembro(Membro membro)
	{
		if (membro == null)
			throw new ArgumentNullException(nameof(membro));

		if (membros.Count >= MaximoMembros)
			throw new EquipaCompletaException(
				"A equipa já atingiu o limite de 15 membros."
			);

		if (membros.Exists(m => m.Numero == membro.Numero))
			throw new MembroDuplicadoException(
				$"O membro com número {membro.Numero} já pertence à equipa."
			);

		membros.Add(membro);
	}

	public override string ToString()
	{
		return $"Equipa: {Nome} | Total de membros: {membros.Count}";
	}
}