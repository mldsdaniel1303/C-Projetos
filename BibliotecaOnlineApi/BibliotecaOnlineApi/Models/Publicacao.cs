namespace BibliotecaOnlineApi.Models;

public interface IEmprestavel
{
    decimal CalcularTaxaEmprestimo();
}

public abstract class Publicacao : IEmprestavel
{
    public int Id { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Autor { get; set; } = string.Empty;
    public int Ano { get; set; }

    public string Tipo => GetType().Name;

    public abstract decimal CalcularTaxaEmprestimo();
}

public class Livro : Publicacao
{
    public int Paginas { get; set; }
    public string Genero { get; set; } = string.Empty;

    // Exemplo: taxa base 2.50 + 0.01 por página
    public override decimal CalcularTaxaEmprestimo() => 2.50m + (0.01m * Paginas);
}

public class Revista : Publicacao
{
    public int Edicao { get; set; }
    public string Mes { get; set; } = string.Empty;

    // Exemplo: taxa fixa para revistas
    public override decimal CalcularTaxaEmprestimo() => 1.50m;
}

public class Jornal : Publicacao
{
    public DateOnly DataPublicacao { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string Caderno { get; set; } = string.Empty;

    // Exemplo: taxa mais barata para jornais
    public override decimal CalcularTaxaEmprestimo() => 1.00m;
}
