using Servicentro.Models;
using Servicentro.Interfaces;

namespace Servicentro.Services;
public class CombustibleServices : ICombustibleServices
{
    public List<Combustible>? combustibles;
    public List<Combustible> GetAll()
    {
        // Lógica para obtener todos los combustibles
        return new List<Combustible>();
    }
    public Combustible GetById(int id)
    {
        // Lógica para obtener un combustible por su ID
        return new Combustible();
    }
    public void Add(Combustible combustible)
    {
        // Lógica para agregar un nuevo combustible
    }
    public void Update(Combustible combustible)
    {
        // Lógica para actualizar un combustible existente
    }
    public void Delete(int id)
    {
        // Lógica para eliminar un combustible por su ID
    }
}