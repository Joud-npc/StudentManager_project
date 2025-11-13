using StudentManager.Models;

namespace StudentManager.Services
{
    // Contrat (interface) pour les opérations sur les étudiants
    public interface IStudentService
    {
        Task<List<Student>> GetAllAsync();
        Task<Student?> GetByIdAsync(int id);
        Task AddAsync(Student student);
        Task UpdateAsync(Student student);
        Task DeleteAsync(int id);
    }
}