using Microsoft.AspNetCore.Mvc;
using BibliotecaOnlineApi.Services;
using BibliotecaOnlineApi.Models;
using BibliotecaOnlineApi.Dtos;

namespace BibliotecaOnlineApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PublicacoesController(IPublicacaoService service) : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<PublicacaoReadDto>> GetAll([FromQuery] string? tipo)
    {
        var items = string.IsNullOrWhiteSpace(tipo) ? service.GetAll() : service.GetByTipo(tipo);
        return Ok(items.Select(DtoMapper.ToReadDto));
    }

    [HttpGet("{id:int}")]
    public ActionResult<PublicacaoReadDto> GetById(int id)
    {
        var item = service.GetById(id);
        return item is null ? NotFound() : Ok(DtoMapper.ToReadDto(item));
    }

    [HttpPost]
    public ActionResult<PublicacaoReadDto> Create([FromBody] PublicacaoCreateDto dto)
    {
        var created = CriarDoDto(dto);
        if (created is null) return BadRequest("Tipo inválido. Use: Livro, Revista ou Jornal.");
        service.Add(created);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, DtoMapper.ToReadDto(created));
    }

    [HttpPut("{id:int}")]
    public IActionResult Update(int id, [FromBody] PublicacaoCreateDto dto)
    {
        var novo = CriarDoDto(dto);
        if (novo is null) return BadRequest("Tipo inválido. Use: Livro, Revista ou Jornal.");
        var ok = service.Update(id, novo);
        return ok ? NoContent() : NotFound();
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var ok = service.Delete(id);
        return ok ? NoContent() : NotFound();
    }

    private static Publicacao? CriarDoDto(PublicacaoCreateDto dto) =>
        dto.Tipo?.Trim().ToLower() switch
        {
            "livro" => new Livro
            {
                Titulo = dto.Titulo,
                Autor = dto.Autor,
                Ano = dto.Ano,
                Paginas = dto.Paginas ?? 0,
                Genero = dto.Genero ?? string.Empty
            },
            "revista" => new Revista
            {
                Titulo = dto.Titulo,
                Autor = dto.Autor,
                Ano = dto.Ano,
                Edicao = dto.Edicao ?? 0,
                Mes = dto.Mes ?? string.Empty
            },
            "jornal" => new Jornal
            {
                Titulo = dto.Titulo,
                Autor = dto.Autor,
                Ano = dto.Ano,
                DataPublicacao = dto.DataPublicacao ?? DateOnly.FromDateTime(DateTime.UtcNow),
                Caderno = dto.Caderno ?? string.Empty
            },
            _ => null
        };
}
