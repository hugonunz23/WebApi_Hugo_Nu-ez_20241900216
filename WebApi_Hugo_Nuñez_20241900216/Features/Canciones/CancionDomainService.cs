using WebApi_Hugo_Nuñez_20241900216.Entities;

namespace WebApi_Hugo_Nuñez_20241900216.Features.Canciones
{
    public class CancionDomainService
    {
        public bool Validar(Cancion cancion)
        {
            if (string.IsNullOrWhiteSpace(cancion.Titulo))
                return false;

            if (string.IsNullOrWhiteSpace(cancion.Artista))
                return false;

            if (string.IsNullOrWhiteSpace(cancion.Album))
                return false;

            if (cancion.Año < 1900 || cancion.Año > DateTime.Now.Year)
                return false;

            return true;




        }
    }
}
