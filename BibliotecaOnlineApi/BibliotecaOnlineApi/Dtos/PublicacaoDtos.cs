using BibliotecaOnlineApi.Models;

namespace BibliotecaOnlineApi.Dtos;

public record PublicacaoReadDto(
    int Id,
    string Titulo,
    string Autor,
    int Ano,
    string Tipo,
    decimal TaxaEmprestimo,
    object? DadosEspecificos
);

public record PublicacaoCreateDto(
    string Tipo, // "Livro" | "Revista" | "Jornal"
    string Titulo,
    string Autor,
    int Ano,
    int? Paginas,
    string? Genero,
    int? Edicao,
    string? Mes,
    DateOnly? DataPublicacao,
    string? Caderno
);

public static class DtoMapper
{
    public static PublicacaoReadDto ToReadDto(Publicacao p)
    {
        object? dados = p switch
        {
            Livro l => new { l.Paginas, l.Genero },
            Revista r => new { r.Edicao, r.Mes },
            Jornal j => new { j.DataPublicacao, j.Caderno },
            _ => null
        };
        return new PublicacaoReadDto(p.Id, p.Titulo, p.Autor, p.Ano, p.Tipo, p.CalcularTaxaEmprestimo(), dados);
    }
}
