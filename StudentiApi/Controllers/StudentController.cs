using Azure;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentiApi.Models.Dto;
using StudentiApi.Models.Entity;
using StudentiApi.Services;

namespace StudentiApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudentController : ControllerBase
    {
        private readonly StudentServices _studentService;

        private readonly ApplicationDbContext _context;
        public StudentController(StudentServices studentService, ApplicationDbContext applicationDbContext)
        {
            _studentService = studentService;
            _context = applicationDbContext;
        }

        //tutto ciò che è view per il cliente è asNoTracking
        [HttpGet]
        public async Task<IActionResult> GetsStudent()
        {
            try
            {
                return Ok(await this._studentService.GetsAsNoTracking());
            }
            catch (Exception ex)
            {
                // approccio standard
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }


        [HttpGet("{Id:guid}")]
        public async Task<IActionResult> GetById(Guid Id)
        {
            try
            {
                if (Guid.Empty == Id)
                {
                    return BadRequest();
                }

                Student student = await this._studentService.GetByIdAsNoTracking(Id);

                if (student is null)
                {
                    return BadRequest();
                }
                return Ok(student);
            }
            catch (Exception ex)
            {
                // approccio standard
                return StatusCode(StatusCodes.Status500InternalServerError);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateStudentDto dto)
        {
            // Mappo DTO input a entity
            var student = new Student
            {
                Name = dto.Name,
                LastName = dto.LastName,
                Email = dto.Email,
                StudentProfile = new StudentProfile
                {
                    FirstName = dto.Name,    // puoi duplicare Name in profile
                    LastName = dto.LastName,
                    FiscalCode = dto.FiscalCode,
                    BirthDate = dto.BirthDate
                }
            };

            await _studentService.Create(student);

            // Mappo entity a DTO output
            var response = new StudentResponseDto
            {
                Name = student.Name,
                LastName = student.LastName,
                Email = student.Email,
                StudentProfile = new StudentProfileResponseDto
                {
                    FirstName = student.StudentProfile.FirstName,
                    LastName = student.StudentProfile.LastName,
                    FiscalCode = student.StudentProfile.FiscalCode,
                    BirthDate = student.StudentProfile.BirthDate
                }
            };

            return Ok(response);
        }

        [HttpDelete("Delete:{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            try
            {
                var student = await _context.Student.FindAsync(id);
                if (student == null)
                {
                    return NotFound();
                }

                _context.Student.Remove(student);
                await _context.SaveChangesAsync();
                return Ok();
            }
            catch (Exception)
            {
                return BadRequest();
            }
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateStudentDto updatedStudent)
        {
            try
            {
                var existingStudent = await _context.Student.FindAsync(id);

                if (existingStudent == null)
                {
                    return NotFound();
                }

                // Aggiorna i campi dello studente esistente
                existingStudent.Name = updatedStudent.Name;
                existingStudent.LastName = updatedStudent.LastName;
                existingStudent.Email = updatedStudent.Email;
                if (existingStudent.StudentProfile != null)
                {
                    existingStudent.StudentProfile.FirstName = updatedStudent.FirstName;
                    existingStudent.StudentProfile.LastName = updatedStudent.LastName;
                    existingStudent.StudentProfile.FiscalCode = updatedStudent.FiscalCode;
                    existingStudent.StudentProfile.BirthDate = updatedStudent.BirthDate;
                }


                await _context.SaveChangesAsync();

                return Ok(existingStudent);
            }
            catch (Exception)
            {
                return BadRequest();
            }


        }
    }
}