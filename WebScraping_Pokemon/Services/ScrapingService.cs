using HtmlAgilityPack;
using WebScraping_Pokemon.Models;

namespace WebScraping_Pokemon.Services
{
    public class ScrapingService
    {
        public async Task<List<Pokemon>> ObtenerPokemones()
        {
            var url = "https://pokemondb.net/pokedex/all";
            var httpClient = new HttpClient();
            httpClient.DefaultRequestHeaders.UserAgent.ParseAdd("Mozilla/5.0");

            var html = await httpClient.GetStringAsync(url);
            var doc = new HtmlDocument();
            doc.LoadHtml(html);

            var tabla = doc.DocumentNode.Descendants("table")
            .FirstOrDefault(x => x.Id == "pokedex");

            //var filas = tabla.SelectNodes(".//tbody/tr");
            var filas = tabla.Descendants("tbody")?
                    .FirstOrDefault()?.Descendants("tr").ToList();

            var pokemons = new List<Pokemon>();

            foreach (var fila in filas)
            {
                //var celdas = fila.SelectNodes("td");
                var celdas = fila.Descendants("td").ToList();
                if (celdas == null || celdas.Count() < 10) continue;

                var numero = celdas[0].InnerText.Trim() ?? "";
                //var nombre = celdas[1].SelectSingleNode(".//a").InnerText.Trim();
                var nombre = celdas[1].Descendants("a")?.FirstOrDefault()?.InnerText.Trim() ?? "";

                //var tiposNodos = celdas[2].SelectNodes(".//a");
                var tiposNodos = celdas[2].Descendants("a");
                var tipos = tiposNodos?.Select(t => t.InnerText.Trim()).ToList() ?? new List<string>();

                pokemons.Add(new Pokemon
                {
                    Numero = numero,
                    Nombre = nombre,
                    Tipos = tipos,
                    Total = celdas[3].InnerText.Trim(),
                    HP = celdas[4].InnerText.Trim(),
                    Ataque = celdas[5].InnerText.Trim(),
                    Defensa = celdas[6].InnerText.Trim(),
                    SpAtk = celdas[7].InnerText.Trim(),
                    SpDef = celdas[8].InnerText.Trim(),
                    Velocidad = celdas[9].InnerText.Trim()
                });
            }

            return pokemons;
        }
    }
}
