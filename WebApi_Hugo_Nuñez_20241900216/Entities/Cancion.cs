namespace WebApi_Hugo_Nuñez_20241900216.Entities
{
    public class Cancion
    {
        public int Id { get; set; }
        public required string Titulo { get; set; }
        public required string Artista { get; set; }
        public required string Album { get; set; }
        public int Año { get; set; } 
    }
}
