using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Newtonsoft.Json;

class Program
{
    static async Task Main(string[] args)
    {
        Console.Write("Digite o nome do pokemon: ");
        string nomePokemon = Console.ReadLine().Trim().ToLower();

        string url = $"https://pokeapi.co/api/v2/pokemon/{nomePokemon}";

        using (HttpClient client = new HttpClient())
        {
            try
            {
                string resposta = await client.GetStringAsync(url);
                Pokemon pokemon = JsonConvert.DeserializeObject<Pokemon>(resposta);

                Console.WriteLine($"\nNome: {pokemon.Name}");
                Console.WriteLine($"Altura: {pokemon.Height}");
                Console.WriteLine($"Peso: {pokemon.Weight}");

                Console.WriteLine("Tipos:");
                foreach (var tipo in pokemon.Types)
                {
                    Console.WriteLine($"- {tipo.Type.Name}");
                }
            }
            catch
            {
                Console.WriteLine("\nPokémon não encontrado ou erro ao acessar a API.");
            }
        }
    }
}

class Pokemon
{
    [JsonProperty("name")]
    public string Name { get; set; }

    [JsonProperty("height")]
    public int Height { get; set; }

    [JsonProperty("weight")]
    public int Weight { get; set; }

    [JsonProperty("types")]
    public List<PokemonTypeSlot> Types { get; set; }
}

class PokemonTypeSlot
{
    [JsonProperty("type")]
    public PokemonType Type { get; set; }
}

class PokemonType
{
    [JsonProperty("name")]
    public string Name { get; set; }
}