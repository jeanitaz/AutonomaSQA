namespace Actividad_Autonoma_QA.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Image { get; set; } = string.Empty;

        public List<string> Types { get; set; } = new List<string>();

        public int Hp { get; set; }
        public int Attack { get; set; }

        public string Url { get; set; }

        public int Height { get; set; }
        public int Weight { get; set; }
        public int BaseExperience { get; set; }

        public List<string> Abilities { get; set; } = new List<string>();
    }
}
