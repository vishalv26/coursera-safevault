using SafeVault.Backend.Models;

namespace SafeVault.Backend.Services
{
    public interface IDbService
    {
        IEnumerable<Secret> GetAll();
        Secret? Get(int id);
        Secret Create(Secret secret);
        Secret? Update(int id, Secret secret);
        bool Delete(int id);
    }
}
