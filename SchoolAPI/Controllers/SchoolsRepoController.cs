using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SchoolAPI.DTOs;
using SchoolAPI.Models;
using SchoolAPI.Repositories;

namespace SchoolAPI.Controllers;

[Route("api/[controller]")]
[ApiController]
public class SchoolsRepoController : ControllerBase
{
    private readonly IUniversityRepository _repository;
    private readonly IMapper _mapper;

    public SchoolsRepoController(IUniversityRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    [HttpGet("get-all-schools")]
    public ActionResult<IEnumerable<School>> GetSchools()
        => Ok(_repository.GetSchools());

    [HttpGet("get-school-by-id/{id}")]
    public ActionResult<School> GetSchool(int id)
    {
        var school = _repository.GetSchoolById(id);
        if (school == null)
            return NotFound();
        return Ok(school);
    }

    [HttpGet("search-by-name/{name}")]
    public ActionResult<IEnumerable<School>> SearchByName(string name)
        => Ok(_repository.GetSchoolsByName(name));

    [HttpPost("create-school")]
    public ActionResult<School> PostSchool(School school)
    {
        _repository.AddSchool(school);
        return CreatedAtAction(nameof(GetSchool), new { id = school.Id }, school);
    }

    [HttpPut("edit-school/{id}")]
    public IActionResult PutSchool(int id, School school)
    {
        if (id != school.Id)
            return BadRequest();

        var existing = _repository.GetSchoolById(id);
        if (existing == null)
            return NotFound();

        // Detach the tracked entity before updating the disconnected one
        _repository.UpdateSchool(school);
        return NoContent();
    }

    [HttpDelete("delete-school/{id}")]
    public IActionResult DeleteSchool(int id)
    {
        var school = _repository.GetSchoolById(id);
        if (school == null)
            return NotFound();

        _repository.DeleteSchool(id);
        return NoContent();
    }

    [HttpGet("list-schools")]
    public ActionResult<IEnumerable<SchoolDto>> ListSchools()
        => Ok(_mapper.Map<IEnumerable<SchoolDto>>(_repository.GetSchools()));

    [HttpPost("add-new-school")]
    public ActionResult<SchoolDto> AddSchool(SchoolDto newschool)
    {
        var school = _mapper.Map<School>(newschool);
        _repository.AddSchool(school);
        return CreatedAtAction(nameof(ListSchools), _mapper.Map<SchoolDto>(school));
    }
}
