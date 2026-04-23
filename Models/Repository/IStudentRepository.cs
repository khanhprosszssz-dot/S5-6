using Example.Models.Domain;
using Example.Models.ViewModel;

namespace Example.Models.Repository
{
    public interface IStudentRepository
    {
        IEnumerable<Student> GetAll();
        VMStudent GetById(int id);
        void Add(VMStudent model);
        void Update(int id, VMStudent model);
        void Delete(int id);
    }
}