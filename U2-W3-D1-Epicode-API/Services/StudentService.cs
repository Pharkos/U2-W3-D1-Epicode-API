using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using U2_W3_D1_Epicode_API.Controllers;
using U2_W3_D1_Epicode_API.Models.Entity;

namespace U2_W3_D1_Epicode_API.Services
{
    public class StudentService 


   
    {
        private readonly ApplicationDbContext _context;


        public StudentService(ApplicationDbContext context) {  _context = context; }    


        // Delete

        public async Task<bool>Delete(Guid Id)
        {
            // Remove Student 

            Student student = await this.GetByID(Id);

            if (student is not null)
            {
                this._context.Students.Remove(student);
                return await this._context.SaveChangesAsync() > 0;

            }

            return false;



        }

        public async Task<Student> GetByID(Guid id)
        {
            return await this._context.Students.FirstOrDefaultAsync(s => s.Id == id);
        }


        public async Task<List<Student>> GetsAsNotTracking()
        {
            return await this._context.Students.AsNoTracking().ToListAsync();
        }


        public async Task<bool> Create(Student student)
        {

            await this._context.AddAsync(student);
            return await this._context.SaveChangesAsync() > 0;


        }

        public async Task<bool> Save()
        {

            return await this._context.SaveChangesAsync() > 0;
        }


    }
}
