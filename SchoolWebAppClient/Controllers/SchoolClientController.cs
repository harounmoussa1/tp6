using Microsoft.AspNetCore.Mvc;
using SchoolWebAppClient.Models;
using System.Text;
using System.Text.Json;

namespace SchoolWebAppClient.Controllers;

public class SchoolClientController : Controller
{
    private readonly HttpClient _httpClient;
    private static readonly JsonSerializerOptions _json = new() { PropertyNameCaseInsensitive = true };

    public SchoolClientController(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    private IActionResult ApiError() =>
        View("Error", new ErrorViewModel { RequestId = HttpContext.TraceIdentifier });

    // GET: SchoolClient/GetAllSchools
    public async Task<IActionResult> GetAllSchools()
    {
        var response = await _httpClient.GetAsync("api/SchoolsRepo/get-all-schools");
        if (!response.IsSuccessStatusCode)
            return ApiError();

        var json = await response.Content.ReadAsStringAsync();
        var schools = JsonSerializer.Deserialize<List<SchoolClient>>(json, _json) ?? [];
        return View("List", schools);
    }

    // GET: SchoolClient/GetSchoolById/5
    public async Task<IActionResult> GetSchoolById(int id)
    {
        var response = await _httpClient.GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return NotFound();
        if (!response.IsSuccessStatusCode)
            return ApiError();

        var json = await response.Content.ReadAsStringAsync();
        var school = JsonSerializer.Deserialize<SchoolClient>(json, _json);
        return View("Details", school);
    }

    // GET: SchoolClient/GetSchoolByName?name=...
    public async Task<IActionResult> GetSchoolByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            return RedirectToAction(nameof(GetAllSchools));

        var response = await _httpClient.GetAsync($"api/SchoolsRepo/search-by-name/{Uri.EscapeDataString(name)}");
        if (!response.IsSuccessStatusCode)
            return ApiError();

        var json = await response.Content.ReadAsStringAsync();
        var schools = JsonSerializer.Deserialize<List<SchoolClient>>(json, _json) ?? [];
        ViewBag.SearchTerm = name;
        return View("List", schools);
    }

    // GET: SchoolClient/CreateSchool
    [HttpGet]
    public IActionResult CreateSchool()
    {
        return View("Create");
    }

    // POST: SchoolClient/CreateSchool
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateSchool(SchoolClient school)
    {
        if (!ModelState.IsValid)
            return View("Create", school);

        var content = new StringContent(JsonSerializer.Serialize(school), Encoding.UTF8, "application/json");
        var response = await _httpClient.PostAsync("api/SchoolsRepo/create-school", content);

        if (!response.IsSuccessStatusCode)
            return ApiError();

        return RedirectToAction(nameof(GetAllSchools));
    }

    // GET: SchoolClient/EditSchool/5
    [HttpGet]
    public async Task<IActionResult> EditSchool(int id)
    {
        var response = await _httpClient.GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return NotFound();
        if (!response.IsSuccessStatusCode)
            return ApiError();

        var json = await response.Content.ReadAsStringAsync();
        var school = JsonSerializer.Deserialize<SchoolClient>(json, _json);
        return View("Edit", school);
    }

    // POST: SchoolClient/EditSchool/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditSchool(int id, SchoolClient school)
    {
        if (!ModelState.IsValid)
            return View("Edit", school);

        school.Id = id;
        var content = new StringContent(JsonSerializer.Serialize(school), Encoding.UTF8, "application/json");
        var response = await _httpClient.PutAsync($"api/SchoolsRepo/edit-school/{id}", content);

        if (!response.IsSuccessStatusCode)
            return ApiError();

        return RedirectToAction(nameof(GetAllSchools));
    }

    // GET: SchoolClient/DeleteSchool/5
    [HttpGet]
    public async Task<IActionResult> DeleteSchool(int id)
    {
        var response = await _httpClient.GetAsync($"api/SchoolsRepo/get-school-by-id/{id}");
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return NotFound();
        if (!response.IsSuccessStatusCode)
            return ApiError();

        var json = await response.Content.ReadAsStringAsync();
        var school = JsonSerializer.Deserialize<SchoolClient>(json, _json);
        return View("Delete", school);
    }

    // POST: SchoolClient/DeleteSchool/5
    [HttpPost, ActionName("DeleteSchool")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteSchoolConfirmed(int id)
    {
        var response = await _httpClient.DeleteAsync($"api/SchoolsRepo/delete-school/{id}");

        if (!response.IsSuccessStatusCode)
            return ApiError();

        return RedirectToAction(nameof(GetAllSchools));
    }
}
