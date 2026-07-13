using Microsoft.AspNetCore.Mvc;
using TmsApi.Entities;
using Tms.Api.Services;



namespace Tms.Api.Controllers;
[ApiController]
[Route("api/courses")]
public class CoursesController(ICourseService courseService) : ControllerBase
{
    [HttpGet("{id:int}", Name = nameof(GetCourseById))]
public async Task<IActionResult> GetCourseById(int id, CancellationToken ct)
    {
        throw new NotImplementedException();
    }


public async Task<IActionResult> CreateCourse(Course course, CancellationToken ct)
    {
        throw new NotImplementedException();
    }}