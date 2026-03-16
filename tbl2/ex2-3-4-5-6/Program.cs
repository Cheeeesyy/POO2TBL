using System;
using System.Net.Http;
using Newtonsoft.Json;

namespace PokeApiConsole
{
    public class Pokemon
    {
        [JsonProperty("id")]
        public int Id { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("height")]
        public int Height { get; set; }

        [JsonProperty("weight")]
        public int Weight { get; set; }

        [JsonProperty("base_experience")]
        public int BaseExperience { get; set; }
    }

    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService()
        {
            _httpClient = new HttpClient();
        }

        public Pokemon BuscarPokemon(string nome)
        {
            string url = $"https://pokeapi.co/api/v2/pokemon/{nome.ToLower().Trim()}";
            string json = _httpClient.GetStringAsync(url).Result;
            return JsonConvert.DeserializeObject<Pokemon>(json);
        }

        public Pokemon BuscarPokemonAleatorio()
        {
            Random random = new Random();
            int numero = random.Next(1, 1026);
            string url = $"https://pokeapi.co/api/v2/pokemon/{numero}";
            string json = _httpClient.GetStringAsync(url).Result;
            return JsonConvert.DeserializeObject<Pokemon>(json);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            PokemonService service = new PokemonService();

            Console.WriteLine("1 - Buscar Pokémon pelo nome");
            Console.WriteLine("2 - Buscar Pokémon aleatório");
            Console.Write("Escolha uma opção: ");
            string opcao = Console.ReadLine();

            try
            {
                Pokemon pokemon;

                if (opcao == "2")
                {
                    pokemon = service.BuscarPokemonAleatorio();
                }
                else
                {
                    Console.Write("Digite o nome do Pokémon: ");
                    string nome = Console.ReadLine();
                    pokemon = service.BuscarPokemon(nome);
                }

                Console.WriteLine();
                Console.WriteLine("Pokemon encontrado!");
                Console.WriteLine();
                Console.WriteLine($"ID: {pokemon.Id}");
                Console.WriteLine($"Nome: {pokemon.Name}");
                Console.WriteLine($"Altura: {pokemon.Height}");
                Console.WriteLine($"Peso: {pokemon.Weight}");
                Console.WriteLine($"Base experience: {pokemon.BaseExperience}");
            }
            catch
            {
                Console.WriteLine();
                Console.WriteLine("Erro ao buscar o Pokémon.");
            }
        }
    }
}