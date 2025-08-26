using BibliotecaOnlineApi.Models;
using System.Collections.Concurrent;

namespace BibliotecaOnlineApi.Services;

public interface IPublicacaoService
{
    IEnumerable<Publicacao> GetAll();
    Publicacao? GetById(int id);
    Publicacao Add(Publicacao item);
    bool Update(int id, Publicacao item);
    bool Delete(int id);
    IEnumerable<Publicacao> GetByTipo(string tipo);
}

public class PublicacaoService : IPublicacaoService
{
    private readonly ConcurrentDictionary<int, Publicacao> _itens = new();
    private int _nextId = 1;

    public PublicacaoService()
    {
        // Seed inicial
        Add(new Livro { Titulo = "Padrões de Projeto", Autor = "GoF", Ano = 1994, Paginas = 395, Genero = "Engenharia de Software" });
        Add(new Revista { Titulo = "Ciência Hoje", Autor = "SBPC", Ano = 2023, Edicao = 412, Mes = "Junho" });
        Add(new Jornal { Titulo = "Gaceta Diário", Autor = "Redação", Ano = DateTime.UtcNow.Year, DataPublicacao = DateOnly.FromDateTime(DateTime.UtcNow), Caderno = "Economia" });
    }

    public IEnumerable<Publicacao> GetAll() => _itens.Values.OrderBy(p => p.Id);

    public Publicacao? GetById(int id) => _itens.TryGetValue(id, out var p) ? p : null;

    public Publicacao Add(Publicacao item)
    {
        var id = Interlocked.Increment(ref _nextId);
        item.Id = id;
        _itens[id] = item;
        return item;
    }

    public bool Update(int id, Publicacao item)
    {
        if (!_itens.ContainsKey(id)) return false;
        item.Id = id;
        _itens[id] = item;
        return true;
    }

    public bool Delete(int id) => _itens.TryRemove(id, out _);

    public IEnumerable<Publicacao> GetByTipo(string tipo) =>
        _itens.Values.Where(p => string.Equals(p.Tipo, tipo, StringComparison.OrdinalIgnoreCase));
}
