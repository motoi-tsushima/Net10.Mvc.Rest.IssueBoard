using Api.Rest.IssueBoard.Data;
using Api.Rest.IssueBoard.Mapping;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Shared.Rest.IssueBoard;

namespace Api.Rest.IssueBoard.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IssuesController : ControllerBase
{
    private readonly IssuesDbContext _context;

    public IssuesController(IssuesDbContext context)
    {
        _context = context;
    }

    // GET: api/issues
    [HttpGet]
    public async Task<ActionResult<IEnumerable<IssueDto>>> GetIssues()
    {
        var issues = await _context.Issues
            .OrderByDescending(i => i.CreatedAt)
            .Select(i => i.ToDto())
            .ToListAsync();
        return Ok(issues);
    }

    // GET: api/issues/5
    [HttpGet("{id}")]
    public async Task<ActionResult<IssueDto>> GetIssue(int id)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null) return NotFound();
        return Ok(issue.ToDto());
    }

    // POST: api/issues
    [HttpPost]
    public async Task<ActionResult<IssueDto>> CreateIssue(CreateIssueDto dto)
    {
        var issue = dto.ToModel();
        _context.Issues.Add(issue);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetIssue), new { id = issue.Id }, issue.ToDto());
    }

    // PUT: api/issues/5
    [HttpPut("{id}")]
    public async Task<ActionResult<IssueDto>> UpdateIssue(int id, UpdateIssueDto dto)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null) return NotFound();

        issue.ApplyUpdate(dto);
        await _context.SaveChangesAsync();
        return Ok(issue.ToDto());
    }

    // DELETE: api/issues/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteIssue(int id)
    {
        var issue = await _context.Issues.FindAsync(id);
        if (issue == null) return NotFound();

        _context.Issues.Remove(issue);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
