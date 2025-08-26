using System.Net.Http.Json;

Console.WriteLine("Cliente Console - Loja de Carros");
var baseUrl = Environment.GetEnvironmentVariable("API_BASE_URL") ?? "http://localhost:5000/";
if (!baseUrl.EndsWith("/")) baseUrl += "/";

using var http = new HttpClient { BaseAddress = new Uri(baseUrl) };

Console.WriteLine($"Consumindo: {http.BaseAddress}api/carros");

try
{
    var carros = await http.GetFromJsonAsync<List<CarroDto>>("api/carros");
    Console.WriteLine("Estoque de Carros:");
    carros?.ForEach(c => Console.WriteLine($"- {c.Id}: {c.Marca} {c.Modelo} ({c.Ano}) - R$ {c.Preco:N2}"));

    var novo = new CarroDto { Marca = "Chevrolet", Modelo = "Onix", Ano = 2024, Preco = 95000m };
    var resp = await http.PostAsJsonAsync("api/carros", novo);
    Console.WriteLine($"POST status: {(int)resp.StatusCode}");

    var criado = await resp.Content.ReadFromJsonAsync<CarroDto>();
    if (criado is not null)
        Console.WriteLine($"Criado: {criado.Id} - {criado.Marca} {criado.Modelo} ({criado.Ano}) - R$ {criado.Preco:N2}");
}
catch (Exception ex)
{
    Console.WriteLine("Erro ao consumir a API: " + ex.Message);
}

public class CarroDto
{
    public int Id { get; set; }
    public string Marca { get; set; } = string.Empty;
    public string Modelo { get; set; } = string.Empty;
    public int Ano { get; set; }
    public decimal Preco { get; set; }
}
