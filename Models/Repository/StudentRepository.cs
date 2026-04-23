using Example.Data;
using Example.Models.Domain;
using Example.Models.ViewModel;

namespace Example.Models.Repository
{
    public class StudentRepository : IStudentRepository
    {
        private readonly SchoolDbContext db;

        public StudentRepository(SchoolDbContext db)
        {
            this.db = db;
        }

        public IEnumerable<Student> GetAll()
        {
            return db.Students.ToList();
        }

        public VMStudent GetById(int id)
        {
            var s = db.Students.FirstOrDefault(x => x.Id == id);
            if (s == null) return null;

            return new VMStudent
            {
                Id = s.Id,
                Name = s.Name,
                Birth = s.Birth,
                Gender = s.Gender == true ? "male" : "female",
                ImgUrl = s.ImgUrl,
                Mssv = s.Mssv,
                Description = s.Description
            };
        }

        public void Add(VMStudent model)
        {
            var s = new Student
            {
                Name = model.Name,
                Birth = model.Birth,
                Gender = model.Gender == "male",
                ImgUrl = model.ImgUrl,
                Mssv = model.Mssv,
                Description = model.Description
            };

            db.Students.Add(s);
            db.SaveChanges();
        }

        public void Update(int id, VMStudent model)
        {
            var s = db.Students.FirstOrDefault(x => x.Id == id);
            if (s == null) return;

            s.Name = model.Name;
            s.Birth = model.Birth;
            s.Gender = model.Gender == "male";
            s.ImgUrl = model.ImgUrl;
            s.Mssv = model.Mssv;
            s.Description = model.Description;

            db.SaveChanges();
        }

        public void Delete(int id)
        {
            var s = db.Students.FirstOrDefault(x => x.Id == id);
            if (s != null)
            {
                db.Students.Remove(s);
                db.SaveChanges();
            }
        }
    }
}