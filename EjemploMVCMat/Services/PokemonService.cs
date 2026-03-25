using Actividad_Autonoma_QA.Models;
using Newtonsoft.Json.Linq;


namespace Actividad_Autonoma_QA.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Pokemon>> GetPokemonsAsync()
        {
            var response = await _httpClient.GetStringAsync("https://pokeapi.co/api/v2/pokemon?limit=12");

            var data = JObject.Parse(response);
            var results = data["results"];

            var lista = new List<Pokemon>();

            foreach (var item in results)
            {
                var url = item["url"].ToString();

                var pokemon = await GetPokemonAsync(url);
                pokemon.Url = url;

                lista.Add(pokemon);
            }

            return lista;
        }

        public async Task<Pokemon> GetPokemonAsync(string url)
        {
            var response = await _httpClient.GetStringAsync(url);
            var data = JObject.Parse(response);

            var types = new List<string>();
            foreach (var t in data["types"])
            {
                types.Add(t["type"]["name"].ToString());
            }

            var abilities = new List<string>();
            foreach (var a in data["abilities"])
            {
                abilities.Add(a["ability"]["name"].ToString());
            }

            return new Pokemon
            {
                Id = (int)data["id"],
                Name = data["name"].ToString(),
                Image = data["sprites"]["front_default"].ToString(),
                Types = types,
                Hp = (int)data["stats"][0]["base_stat"],
                Attack = (int)data["stats"][1]["base_stat"],
                Height = (int)data["height"],
                Weight = (int)data["weight"],
                BaseExperience = (int)data["base_experience"],
                Abilities = abilities
            };
        }
    }
}
