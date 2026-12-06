using System.Net;
using GameVault.WebClient.Models;
using GameVault.WebClient.Services;
using Microsoft.AspNetCore.Mvc;

namespace GameVault.WebClient.Controllers;

/// <summary>
/// Web Page 5: list studios, Admin create / edit / delete.
/// </summary>
public class StudiosController : GameVaultControllerBase
{
    private readonly IGameVaultApiService _api;

    public StudiosController(IGameVaultApiService api) => _api = api;

    /// <summary>Lists all studios.</summary>
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var result = await _api.GetStudiosAsync();
        if (!result.Success)
        {
            return HandleFailure(result, RedirectToAction("Index", "Home"));
        }

        return View((result.Data ?? new List<StudioDto>()).OrderBy(s => s.Name).ToList());
    }

    /// <summary>Shows the Create form.</summary>
    [HttpGet]
    public IActionResult Create() => View(new StudioDto());

    /// <summary>Posts to POST /api/studios (Admin).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudioDto studio)
    {
        if (!ModelState.IsValid)
        {
            return View(studio);
        }

        var result = await _api.CreateStudioAsync(studio);
        if (result.Success)
        {
            TempData["Success"] = $"Created studio \"{studio.Name}\".";
            return RedirectToAction(nameof(Index));
        }

        if (result.StatusCode == HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "400 Bad Request: the API rejected this studio.");
            return View(studio);
        }

        return HandleFailure(result, RedirectToAction(nameof(Index)));
    }

    /// <summary>Shows the Edit form.</summary>
    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var result = await _api.GetStudioAsync(id);
        if (!result.Success || result.Data is null)
        {
            return HandleFailure(result, RedirectToAction(nameof(Index)));
        }

        return View(result.Data);
    }

    /// <summary>Posts to PUT /api/studios/{id} (Admin).</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, StudioDto studio)
    {
        studio.Id = id;

        if (!ModelState.IsValid)
        {
            return View(studio);
        }

        var result = await _api.UpdateStudioAsync(id, studio);
        if (result.Success)
        {
            TempData["Success"] = $"Updated studio \"{studio.Name}\".";
            return RedirectToAction(nameof(Index));
        }

        if (result.StatusCode == HttpStatusCode.BadRequest)
        {
            ModelState.AddModelError(string.Empty, result.Error ?? "400 Bad Request: the API rejected this update.");
            return View(studio);
        }

        return HandleFailure(result, RedirectToAction(nameof(Index)));
    }

    /// <summary>Posts to DELETE /api/studios/{id} (Admin). Cascades to its games and reviews.</summary>
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var result = await _api.DeleteStudioAsync(id);
        if (result.Success)
        {
            TempData["Success"] = "Studio deleted, along with its games and reviews.";
            return RedirectToAction(nameof(Index));
        }

        return HandleFailure(result, RedirectToAction(nameof(Index)));
    }
}