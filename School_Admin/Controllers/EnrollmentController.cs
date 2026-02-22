using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using School_Admin.Data;
using School_Admin.Models.Domain;

namespace School_Admin.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EnrollmentController : ControllerBase
    {
        private readonly ApplicationDBContext _dbContext;
        public EnrollmentController(ApplicationDBContext dBContext)
        {
            this._dbContext = dBContext;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Enrollment>>> Get()
        {
            var enrollment = await _dbContext.Enrollments.ToListAsync();
            return Ok(enrollment);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Enrollment>> GetById(Guid id)
        {
            var enrollment = await _dbContext.Enrollments.FindAsync(id);
            if (enrollment == null)
            {
                return NotFound();
            }
            return Ok(enrollment);
        }

        [HttpPost]
        public async Task<IActionResult> CreateEnrollment([FromBody] Enrollment enrollment)
        {
            var studentExists = await _dbContext.Students.AnyAsync(s => s.StudentId == enrollment.StudentId);
            var courseExists = await _dbContext.Courses.AnyAsync(c => c.CourseId == enrollment.CourseId);

            if (!studentExists || !courseExists)
            {
                return NotFound("The Student or Course doesn't exist.");
            }

            enrollment.EnrollmentId = Guid.NewGuid();

            _dbContext.Enrollments.Add(enrollment);


            return CreatedAtAction(nameof(GetById), new { id = enrollment.EnrollmentId }, enrollment);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] Enrollment enrollment)
        {
            var studentExists = await _dbContext.Students.AnyAsync(s => s.StudentId == enrollment.StudentId);
            var courseExists = await _dbContext.Courses.AnyAsync(c => c.CourseId == enrollment.CourseId);

            if (!studentExists || !courseExists)
            {
                return BadRequest("Invalid Student Id or Course Id.");
            }

            var existingEnrollment = await _dbContext.Enrollments.FindAsync(id);

            if (existingEnrollment == null)
            {
                return NotFound("Enrollment not found!");
            }

            existingEnrollment.StudentId = enrollment.StudentId;
            existingEnrollment.CourseId = enrollment.CourseId;
            existingEnrollment.Semester = enrollment.Semester;
            existingEnrollment.Grade = enrollment.Grade;

            await _dbContext.SaveChangesAsync();

            return Ok(existingEnrollment);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id)
        {
            var enrollment = await _dbContext.Enrollments.FirstOrDefaultAsync(e => e.EnrollmentId == id);

            if (enrollment == null)
            {
                return NotFound();
            }

            _dbContext.Enrollments.Remove(enrollment);
            await _dbContext.SaveChangesAsync();

            return NoContent();
        }
    }
}
