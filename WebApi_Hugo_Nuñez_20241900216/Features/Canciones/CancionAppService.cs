using WebApi_Hugo_Nuñez_20241900216.Entities;
namespace WebApi_Hugo_Nuñez_20241900216.Features.Canciones
{
    public class CancionAppService
    {
        private readonly CancionDomainService _domainService;
        private List<Cancion> _lista;

        public CancionAppService()
        {
            _domainService = new CancionDomainService();

            _lista = new List<Cancion>
            {
                new Cancion { Id = 1, Titulo = "Tití Me Preguntó", Artista = "Bad Bunny", Album = "Un Verano Sin Ti", Año = 2022 },
                new Cancion { Id = 2, Titulo = "Bohemian Rhapsody", Artista = "Queen", Album = "A Night at the Opera", Año = 1975 },
                new Cancion { Id = 3, Titulo = "Shape of You", Artista = "Ed Sheeran", Album = "Divide", Año = 2017 },
                new Cancion { Id = 4, Titulo = "Smells Like Teen Spirit", Artista = "Nirvana", Album = "Nevermind", Año = 1991 },
                new Cancion { Id = 5, Titulo = "Billie Jean", Artista = "Michael Jackson", Album = "Thriller", Año = 1982 }
            };
        }

        public List<Cancion> ObtenerTodas()
        {
            return _lista;
        }

        public Cancion? ObtenerPorId(int id)
        {
            return _lista.FirstOrDefault(x => x.Id == id);
        }

        public bool Agregar(Cancion nueva)
        {
            if (!_domainService.Validar(nueva))
                return false;

            nueva.Id = _lista.Max(x => x.Id) + 1;
            _lista.Add(nueva);
            return true;
        }

        public bool Actualizar(int id, Cancion actualizada)
        {
            var existente = ObtenerPorId(id);

            if (existente == null)
                return false;

            if (!_domainService.Validar(actualizada))
                return false;

            existente.Titulo = actualizada.Titulo;
            existente.Artista = actualizada.Artista;
            existente.Album = actualizada.Album;
            existente.Año = actualizada.Año;

            return true;
        }

        public bool Eliminar(int id)
        {
            var cancion = ObtenerPorId(id);

            if (cancion == null)
                return false;

            _lista.Remove(cancion);
            return true;
        }

    }
}
