namespace ToursApiWeb.Servicios
{
    public interface IS3Service
    {
        string GeneratePresignedUrl(string key, int expiresMinutes = 30);
    }
}