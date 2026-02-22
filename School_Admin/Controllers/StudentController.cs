using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Admin.Data;
using School_Admin.Models.Domain;

namespace School_Admin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;
        public StudentController(ApplicationDBContext dBContext)
        {
            this._dbContext = dBContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> Get()
        {
            var student = await _dbContext.Students.ToListAsync();
           
            return Ok(student);
        }

        [HttpGet ("{id}")]
        public async Task<ActionResult<Student>> GetById(Guid id)
        {
            var student = await _dbContext.Students.FindAsync(id);
            if (student == null)
            {
                return NotFound();
            }
            return Ok(student);
        }

        [HttpPost]
        public async Task<IActionResult> CreateCourse([FromBody] Student student)
        {
            student.StudentId = Guid.NewGuid();

            await _dbContext.Students.AddAsync(student);
            await _dbContext.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = student.StudentId }, student);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] Student student)
        {
            var existingStudent = await _dbContext.Students.FirstOrDefaultAsync(s => s.StudentId == id);

            if (existingStudent == null)
            {
                return NotFound();
            }

            existingStudent.StudentNo = student.StudentNo;
            existingStudent.FirstName = student.FirstName;
            existingStudent.MiddleName = student.MiddleName;
            existingStudent.LastName = student.LastName;
            existingStudent.Gender = student.Gender;
            existingStudent.Birthdate = student.Birthdate;
            existingStudent.Email = student.Email;

            await _dbContext.SaveChangesAsync();

            return Ok(existingStudent);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var student = await _dbContext.Students.FindAsync(id);

            if (student == null)
            {
                return NotFound();
            }

            _dbContext.Students.Remove(student);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
