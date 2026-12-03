using DSWI_T2_JoKen.Data;
using DSWI_T2_JoKen.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DSWI_T2_JoKen.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CoursesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CoursesController(AppDbContext context)
        {
            _context = context;
        }

        // 1. Obtener la lista de todos los cursos (GET: api/Courses)
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
        {
            var courses = await _context.Courses.ToListAsync();
            return Ok(courses);
        }

        // 2. Obtener un curso específico por su ID (GET: api/Courses/5)
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var course = await _context.Courses.FindAsync(id);

            if (course == null)
            {
                return NotFound(new { mensaje = $"No se encontró el curso con ID {id}." });
            }

            return Ok(course);
        }

        // 3. Crear un nuevo curso (POST: api/Courses)
        [HttpPost]
        public async Task<ActionResult<Course>> PostCourse([FromBody] Course course)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            course.Id = 0;

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetCourse), new { id = course.Id }, course);
        }

        // 4. Actualizar un curso existente (PUT: api/Courses/5)
        [HttpPut("{id}")]
        public async Task<IActionResult> PutCourse(int id, [FromBody] Course course)
        {
            if (id != course.Id)
            {
                return BadRequest(new { mensaje = "El ID de la URL no coincide con el ID del curso enviado." });
            }

            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null)
            {
                return NotFound(new { mensaje = $"No se encontró el curso con ID {id} para actualizar." });
            }

            existingCourse.Name = course.Name;
            existingCourse.Credit = course.Credit;
            existingCourse.Description = course.Description;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CourseExists(id))
                {
                    return NotFound();
                }
                throw;
            }

            return Ok(new { mensaje = "Curso actualizado correctamente.", curso = existingCourse });
        }

        private bool CourseExists(int id)
        {
            return _context.Courses.Any(e => e.Id == id);
        }
    }
}