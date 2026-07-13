using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc;
using Tms.Api.Dtos;
using Tms.Api.Services;
using TmsApi.Data;
using TmsApi.Entities;

namespace Tms.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
[HttpGet("{id:int}", Name = nameof(GetCourseById))]
public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
{

var course = await courseService.GetByIdAsync(id, ct);
return course is not null ? Ok(course) : NotFound();
}
[HttpPost]
public async Task<IActionResult> CreateCourse(CreateCourseRequest request, CancellationToken ct)
    {
        var result = await courseService.CreateAsync(request ct);
        return CreatedAtAction(nameof(GetCourseById), new { id = result.Id }, result);
    }
}
public class CourseService(TmsDbContext context, ILogger<CourseService>logger):ICourseService
{
   public async Task<Course?> GetByIdAsync(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    } 
    public async Task<Course> CreateAsync(Course course, CancellationToken ct)
    {
        throw new NotImplementedException();
    }

}
