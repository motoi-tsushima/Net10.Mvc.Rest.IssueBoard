using Microsoft.AspNetCore.Mvc;
using Net10.Mvc.Rest.IssueBoard.Services;
using Shared.Rest.IssueBoard;

namespace Net10.Mvc.Rest.IssueBoard.Controllers;

public class IssuesController : Controller
{
    private readonly IssueApiService _apiService;

    public IssuesController(IssueApiService apiService)
    {
        _apiService = apiService;
    }

    // LIST: /Issues
    public async Task<IActionResult> Index()
    {
        var issues = await _apiService.GetIssuesAsync();
        return View(issues);
    }

    // DETAIL: /Issues/Detail/5
    public async Task<IActionResult> Detail(int id)
    {
        var issue = await _apiService.GetIssueAsync(id);
        if (issue == null) return NotFound();
        return View(issue);
    }

    // CREATE GET: /Issues/Create
    public IActionResult Create()
    {
        return View(new CreateIssueDto());
    }

    // CREATE POST: /Issues/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateIssueDto dto)
    {
        if (!ModelState.IsValid) return View(dto);

        try
        {
            await _apiService.CreateIssueAsync(dto);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "登録中にエラーが発生しました。");
            return View(dto);
        }
    }

    // EDIT GET: /Issues/Edit/5
    public async Task<IActionResult> Edit(int id)
    {
        var issue = await _apiService.GetIssueAsync(id);
        if (issue == null) return NotFound();

        var dto = new UpdateIssueDto
        {
            Category = issue.Category,
            Title = issue.Title,
            Description = issue.Description,
            Status = issue.Status,
            Resolution = issue.Resolution,
            ResolverName = issue.ResolverName,
        };
        ViewBag.Issue = issue;
        return View(dto);
    }

    // EDIT POST: /Issues/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, UpdateIssueDto dto)
    {
        if (!ModelState.IsValid)
        {
            var issue = await _apiService.GetIssueAsync(id);
            ViewBag.Issue = issue;
            return View(dto);
        }

        try
        {
            await _apiService.UpdateIssueAsync(id, dto);
            return RedirectToAction(nameof(Detail), new { id });
        }
        catch
        {
            ModelState.AddModelError(string.Empty, "更新中にエラーが発生しました。");
            var issue = await _apiService.GetIssueAsync(id);
            ViewBag.Issue = issue;
            return View(dto);
        }
    }

    // DELETE GET: /Issues/Delete/5
    public async Task<IActionResult> Delete(int id)
    {
        var issue = await _apiService.GetIssueAsync(id);
        if (issue == null) return NotFound();
        return View(issue);
    }

    // DELETE POST: /Issues/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        try
        {
            await _apiService.DeleteIssueAsync(id);
            return RedirectToAction(nameof(Index));
        }
        catch
        {
            return RedirectToAction(nameof(Delete), new { id });
        }
    }
}
