using BOCore;
using CPMCore.Documents;
using CPMCore.Helpers;
using CPMCore.Models;
using CPMCore.Models.Invoicing;
using CPMCore.Models.Klanten;
using CPMCore.Models.Leveranciers;
using CPMCore.Models.Projecten;
using FacadeCore;
using DALCore;
using DALCore.Models;
using FluentFTP;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.CodeAnalysis;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using QuestPDF.Drawing;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using Rotativa.AspNetCore;
using Rotativa.AspNetCore.Options;
using ServiceCore;
using ServiceCore.Budget;
using ServiceCore.Invoicing;
using BOCore.Budget;
using CPMCore.Models.Budget;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Jpeg;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using ClosedXML.Excel;
using SmartBreadcrumbs.Attributes;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Globalization;
using System.Linq;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Security;
using System.Security.Cryptography.X509Certificates;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Web;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CPMCore.Controllers
{
    /// <summary>BCO-website per project (bouwenconstructie.be): type, werffase, teksten en verloop. Tabellen ProjectBcoWebsite/ProjectBcoVerloop (migratie 191).</summary>
    public partial class ProjectenController
    {
        [HttpGet]
        [Breadcrumb("BCO-website")]
        public IActionResult BcoWebsite(int projectid)
        {
            var project = _projectService.GetProjectByID(projectid);
            if (!project.Success || project.Value == null) { AddMessage("error", "Project niet gevonden", "Fout!"); return RedirectToAction("Index"); }
            var dto = _projectService.GetProjectBcoWebsite(projectid).Value ?? new ProjectBcoWebsiteDto { ProjectId = projectid };
            return BcoWebsiteView(project.Value, dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [CPMCore.Filters.PermissionWrite(PermissionCodes.ProjectsDetail)]
        public IActionResult BcoWebsite(int projectid, ProjectBcoWebsiteDto model)
        {
            var project = _projectService.GetProjectByID(projectid);
            if (!project.Success || project.Value == null) { AddMessage("error", "Project niet gevonden", "Fout!"); return RedirectToAction("Index"); }
            model.ProjectId = projectid;
            if (!string.IsNullOrWhiteSpace(model.VerkoopLink) && !Uri.TryCreate(model.VerkoopLink.Trim(), UriKind.Absolute, out _))
                ModelState.AddModelError(nameof(model.VerkoopLink), "Geef een volledige link in, bv. https://www.groupln.be/woonprojecten/...");
            if ((model.SeoTitle ?? "").Trim().Length > 60) ModelState.AddModelError(nameof(model.SeoTitle), "Hoogstens 60 tekens.");
            if ((model.SeoDescription ?? "").Trim().Length > 155) ModelState.AddModelError(nameof(model.SeoDescription), "Hoogstens 155 tekens.");
            if ((model.KorteZin ?? "").Trim().Length > 120) ModelState.AddModelError(nameof(model.KorteZin), "Hoogstens 120 tekens.");
            if (!ModelState.IsValid)
            {
                model.Fotos = _projectService.GetProjectBcoWebsite(projectid).Value?.Fotos ?? new List<string>();
                return BcoWebsiteView(project.Value, model);
            }
            var response = _projectService.SaveProjectBcoWebsite(projectid, model);
            if (response.HasErrors) AddMessage("error", "De BCO-website kon niet opgeslagen worden. Is migratie 191 uitgevoerd?", "Fout!");
            else AddMessage("success", "De BCO-website van dit project is opgeslagen.", "Opgeslagen");
            return RedirectToAction(nameof(BcoWebsite), new { projectid });
        }

        private IActionResult BcoWebsiteView(ProjectBO project, ProjectBcoWebsiteDto dto)
        {
            var bcHome = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Home", "Dashboard");
            var bcProjecten = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Index", "Projecten", "Projecten") { Parent = bcHome };
            ViewData["BreadcrumbNode"] = new SmartBreadcrumbs.Nodes.MvcBreadcrumbNode("Detail", "Projecten", project.Name) { Parent = bcProjecten, RouteValues = new { projectid = project.Id } };
            SetPageHeader("bx bx-buildings", "BCO-website", project.Name);
            ViewData["HelpScreenId"] = "projecten-bco-website";
            ViewData["ProjectName"] = project.Name;
            ViewData["ProjectIsPublished"] = project.IsPublished;
            ViewData["ProjectStatus"] = project.Status?.Name;
            ViewData["ProjectUnitCount"] = _db.Set<DALCore.Models.Units>().Count(u => u.ProjectId == project.Id);
            return View("BcoWebsite", dto);
        }
    }
}
