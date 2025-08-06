namespace WebScraping_Pokemon.Models
{
    public class Pokemon
    {
        public string Numero { get; set; }
        public string Nombre { get; set; }
        public List<string> Tipos { get; set; } = new();
        public string Total { get; set; }
        public string HP { get; set; }
        public string Ataque { get; set; }
        public string Defensa { get; set; }
        public string SpAtk { get; set; }
        public string SpDef { get; set; }
        public string Velocidad { get; set; }
    }
}
