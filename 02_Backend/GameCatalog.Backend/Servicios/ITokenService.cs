namespace GameCatalog.Backend.Servicios
{
    public interface ITokenService
    {
        string GenerarToken(string username);
    }
}