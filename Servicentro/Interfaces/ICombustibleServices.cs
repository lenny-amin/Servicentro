using Servicentro.Models;
namespace Servicentro.Interfaces;
public interface ICombustibleServices
{
    public List<Combustible> GetAll();
    public Combustible GetById(int id);
    public void Add(Combustible combustible);
    public void Update(Combustible combustible);
    public void Delete(int id);
}