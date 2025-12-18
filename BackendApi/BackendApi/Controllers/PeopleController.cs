using BackendApi.DAL.EFCore;
using BackendApi.Entities;
using BackendApi.Entities.DTOs.PersonDTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Reflection.Metadata.Ecma335;

namespace BackendApi.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class PeopleController : ControllerBase
    {
        private readonly BackendDbContext _context;

        public PeopleController(BackendDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetPeople()
        {
            // return Ok(_context.People.ToList());
            //return StatusCode((int)HttpStatusCode.OK,_context.People.ToList());
           
            var result =await _context.People.ToListAsync();
            return StatusCode((int)HttpStatusCode.OK, result);
        }

        [HttpPost]
        public async Task<IActionResult> CreatePerson(CreatePersonDTO dto)
        {
            Person person = new Person()
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Age = dto.Age
            };
            await _context.People.AddAsync(person);
            await _context.SaveChangesAsync();
             return  NoContent();
        }

        [HttpPut]
        public async Task<IActionResult> UpdatePerson(int id, UpdatePersonDTO dto)
        {
            Person validperson=await _context.People.FirstOrDefaultAsync(p=>p.Id==id);
            validperson.FirstName = dto.FirstName == null ? dto.FirstName : validperson.FirstName;
            validperson.LastName = dto.LastName;
            validperson.Age = dto.Age;

            _context.People.Update(validperson);
           await _context.SaveChangesAsync();
            return NoContent();    
        }

        [HttpDelete]
        public async Task<IActionResult> DeletePerson(int id)
        {
            Person deleteperson= await _context.People.FirstOrDefaultAsync(p=>p.Id == id);
            _context.People.Remove(deleteperson);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [HttpGet]
        public async Task<IActionResult> GetStudentById(int id) 
        { 
           Person getperson= await _context.People.FirstOrDefaultAsync(p=>p.Id==id);
            return StatusCode((int)HttpStatusCode.Found, getperson);

          
        }
    }
}
