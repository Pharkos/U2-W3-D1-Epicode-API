using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using U2_W3_D1_Epicode_API.Controllers;
using U2_W3_D1_Epicode_API.Models.Entity;

namespace U2_W3_D1_Epicode_API.Services
{
    public class StudentService 


   
    {
        private readonly ApplicationDbContext _context;


        public StudentService(ApplicationDbContext context) {  _context = context; }    


        public async Task<List<Student>> GetsAsNotTracking()
        {
            return await this._context.Students.AsNoTracking().ToListAsync();
        }


        public async Task<bool> Create(Student student)
        {

            await this._context.AddAsync(student);
            return await this._context.SaveChangesAsync() > 0;


        }


    }
}
