using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BOCore;
using FacadeCore;
using DALCore;
using DALCore.Query;
using DALCore.Models;
using ServiceCore.Translators;
using System.Text.RegularExpressions;
using Microsoft.EntityFrameworkCore;
using ServiceCore.Helpers;
//using System.Data.Entity;

namespace ServiceCore
{
    public class ProjectService : IProjectService
    {
        private readonly UnitOfWorkCore _uow;
        private readonly IRouteService _routeService;

        public ProjectService(UnitOfWorkCore uow, IRouteService routeService)
        {
            _uow          = uow;
            _routeService = routeService;
        }

        public GetResponse<ProjectBO> GetProjectByID(int id)
        {
            var response = new GetResponse<ProjectBO>();

            var entity = _uow.Projects.GetNoTracking()
                .Where(m => m.ProjectId == id)
                .Include(m => m.PostalCode)
                    .ThenInclude(m => m.Country)
                .Include(m => m.PostalCode)
                    .ThenInclude(m => m.Provincie)
                .Include(m => m.Developer)
                .Include(m => m.Builder)
                .Include(m => m.Architect)
                .Include(m => m.Engineer)
                .Include(m => m.EpbReporter)
                .Include(m => m.SecurityCoordinator)
                .Include(m => m.NotaryCompany)
                .Include(m => m.WheaterStation)
                .Include(m => m.DefaultPicture)
                .Include(m => m.ProjectDocs)
                .Include(m => m.ProjectPictures)
                .Include(m => m.Status)
                .SingleOrDefault();

            var project = new ProjectBO();
            var err = ProjectTranslator.TranslateEntityToBO(entity, project);
            if (err == ErrorCode.Success) response.Value = project;
            else response.AddError(err.ToString());

            return response;
        }

        public GetResponse<ProjectBO> GetProjectBySlug(string slug)
        {
            var response = new GetResponse<ProjectBO>();

            // Zelfde includes als GetProjectByID: de oude (EF6) service haalde de navigaties via lazy loading op.
            var entity = _uow.Projects.GetNoTracking()
                .Where(m => m.Slug == slug)
                .Include(m => m.PostalCode).ThenInclude(m => m.Country)
                .Include(m => m.PostalCode).ThenInclude(m => m.Provincie)
                .Include(m => m.Developer)
                .Include(m => m.Builder)
                .Include(m => m.Architect)
                .Include(m => m.Engineer)
                .Include(m => m.EpbReporter)
                .Include(m => m.SecurityCoordinator)
                .Include(m => m.NotaryCompany)
                .Include(m => m.WheaterStation)
                .Include(m => m.DefaultPicture)
                .Include(m => m.ProjectDocs)
                .Include(m => m.ProjectPictures)
                .Include(m => m.Status)
                .FirstOrDefault();

            var project = new ProjectBO();
            var err = ProjectTranslator.TranslateEntityToBO(entity, project);
            if (err == ErrorCode.Success) response.Value = project;
            else response.AddError(err.ToString());

            return response;
        }

        private sealed class ProjectListItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public int Status { get; set; }
            public string StatusName { get; set; }
            public string Location { get; set; }
            public string DefaultPic { get; set; }
            public string DefaultPicCaption { get; set; }
            public int DefaultPicMediaType { get; set; }
            public string StandardFotoName { get; set; }
            public DateOnly? DeliveryDate { get; set; }
            public DateOnly? StartDateConstruction { get; set; }
            public string CommercialTitleNl { get; set; }
            public string CommercialTextNl { get; set; }
            public string Slug { get; set; }
            public string UserId { get; set; }
            public int? BuilderId { get; set; }
            public int ProjectType { get; set; }
            public int ClientCount { get; set; }
            public bool IsPublished { get; set; }
            public string Street { get; set; }
            public string Number { get; set; }
        }

        public GetResponse<ProjectBO> GetProjectsForList(
            ProjectType Type = 0, int StatusId = 0, string UserId = null, int BuilderId = 0, bool TrimCommercialText = false, IEnumerable<int> ProjectIds = null)
        {
            var response = new GetResponse<ProjectBO>();

            IQueryable<ProjectListItem> q = _uow.Projects.GetNoTracking()
                .Select(m => new ProjectListItem
                {
                    Id = m.ProjectId,
                    Name = m.ProjectName,
                    Status = m.Status.StatusId,
                    StatusName = m.Status.StatusName,
                    Location = m.PostalCode.Gemeente,
                    DefaultPic = m.DefaultPicture.Name,
                    DefaultPicCaption = m.DefaultPicture.Caption,
                    DefaultPicMediaType = (int?)m.DefaultPicture.MediaType ?? 0,
                    StandardFotoName = m.StandardFotoName,
                    DeliveryDate = m.DeliveryDate,
                    StartDateConstruction = m.StartDateConstruction,
                    CommercialTitleNl = m.CommercialTitleNl,
                    CommercialTextNl = m.CommercialTextNl,
                    Slug = m.Slug,
                    UserId = m.AspNetUserId,
                    BuilderId = m.BuilderId,
                    ProjectType = m.ProjectType,
                    ClientCount = m.Units.Count(u => u.ClientAccountId != null),
                    IsPublished = m.IsPublished,
                    Street = m.Street,
                    Number = m.Number
                });

            if (Type != 0) q = q.Where(m => m.ProjectType == (int)Type);
            if (StatusId != 0) q = q.Where(m => m.Status == StatusId);
            if (UserId != null) q = q.Where(m => m.UserId == UserId);
            if (BuilderId != 0) q = q.Where(m => m.BuilderId == BuilderId);
            if (ProjectIds != null) q = q.Where(m => ProjectIds.Contains(m.Id));

            foreach (var e in q)
            {
                var bo = new ProjectBO
                {
                    Id = e.Id,
                    CommercialTitleNL = e.CommercialTitleNl,
                    Name = e.Name,
                    Slug = e.Slug,
                    ProjectType = (ProjectType)e.ProjectType
                };
                bo.Status.Id = e.Status;
                bo.Status.Name = e.StatusName;
                bo.Postalcode.Gemeente = e.Location;
                bo.StartDateConstruction = e.StartDateConstruction;
                bo.ClientCount = e.ClientCount;
                // De publieke website toont enkel gepubliceerde projecten (zoals de oude service); CPMCore negeert de vlag.
                bo.IsPublished = e.IsPublished;
                bo.Street = e.Street;
                bo.HouseNumber = e.Number;

                if (TrimCommercialText && (e.CommercialTextNl?.Length ?? 0) > 150)
                    bo.CommercialTextNL = e.CommercialTextNl.Substring(0, 150) + " ...";
                else
                    bo.CommercialTextNL = e.CommercialTextNl;

                if (e.DeliveryDate != null) bo.DeliveryDate = e.DeliveryDate;

                if (!string.IsNullOrEmpty(e.DefaultPic))
                {
                    bo.DefaultPicture.Name = e.DefaultPic;
                    bo.DefaultPicture.Caption = e.DefaultPicCaption;
                    bo.DefaultPicture.MediaType = e.DefaultPicMediaType;
                }
                else
                {
                    bo.DefaultPicture.Name = null;
                }
                bo.StandardFotoName = e.StandardFotoName;

                response.AddValue(bo);
            }

            return response;
        }
        public HashSet<int> GetPinnedProjectIds(int userId)
            => _uow.PinnedProjects.GetNoTracking()
                .Where(p => p.UserId == userId)
                .Select(p => p.ProjectId)
                .ToHashSet();

        public Response PinProject(int userId, int projectId)
        {
            var response = new Response();

            var alreadyPinned = _uow.PinnedProjects.GetNoTracking()
                .Any(p => p.UserId == userId && p.ProjectId == projectId);
            if (alreadyPinned)
            {
                response.AddInfo("Project stond al vastgezet");
                return response;
            }

            var pin = _uow.PinnedProjects.GetNew();
            pin.UserId = userId;
            pin.ProjectId = projectId;
            pin.PinnedAt = DateTime.Now;

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Project vastgezet", "Vastzetten van project mislukt");

            return response;
        }

        public Response UnpinProject(int userId, int projectId)
        {
            var response = new Response();

            var pin = _uow.PinnedProjects.GetNormal()
                .FirstOrDefault(p => p.UserId == userId && p.ProjectId == projectId);
            if (pin == null)
            {
                response.AddInfo("Project was niet vastgezet");
                return response;
            }

            _uow.PinnedProjects.Remove(pin);
            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Project losgemaakt", "Losmaken van project mislukt");

            return response;
        }

        public Dictionary<int, int> GetProjectOrder(int userId)
            => _uow.ProjectSortOrders.GetNoTracking()
                .Where(o => o.UserId == userId)
                .ToDictionary(o => o.ProjectId, o => o.SortOrder);

        public Response SetProjectOrder(int userId, List<int> orderedProjectIds)
        {
            var response = new Response();

            // Volledige set voor deze gebruiker vervangen: eenvoudiger en robuuster
            // dan een diff, en de rangschik-modus stuurt sowieso steeds de complete
            // volgorde van "Mijn Werven" mee bij het klikken op "Klaar".
            var existing = _uow.ProjectSortOrders.GetNormal()
                .Where(o => o.UserId == userId)
                .ToList();
            foreach (var row in existing)
                _uow.ProjectSortOrders.Remove(row);

            for (int i = 0; i < orderedProjectIds.Count; i++)
            {
                var order = _uow.ProjectSortOrders.GetNew();
                order.UserId = userId;
                order.ProjectId = orderedProjectIds[i];
                order.SortOrder = i;
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Volgorde opgeslagen", "Opslaan van volgorde mislukt");

            return response;
        }

        public string GetProjectNameById(int id)
            => _uow.Projects.GetById(id)?.ProjectName ?? string.Empty;

        public string GetProjectCityById(int id)
            => _uow.Projects.GetById(id)?.PostalCode?.Gemeente ?? string.Empty;

        public string GetProjectSlugById(int id)
            => _uow.Projects.GetById(id)?.Slug ?? string.Empty;

        public decimal GetProjectLandshareById(int id)
        {
            var e = _uow.Projects.GetById(id);
            return e?.TotalLandShare ?? 0m;
        }

        public int GetProjectWeatherstation(int projectid)
        {
            var e = _uow.Projects.GetById(projectid);
            return e?.WheaterStationId ?? 0;
        }

        public GetResponse<SelectBO> GetProjectsForSearchList(string searchterm)
        {
            var response = new GetResponse<SelectBO>();

            response.Values = _uow.Projects.GetNoTracking()
                .Where(ProjectQuery.GetNameQuery(searchterm))
                .OrderBy(m => m.ProjectName)
                .Select(m => new SelectBO { id = m.ProjectId, text = m.ProjectName, extra = "Project" })
                .ToList();

            return response;
        }

        public GetResponse<IdNameBO> GetProjectsWithAvailableUnits()
        {
            var response = new GetResponse<IdNameBO>();

            var entities = _uow.Projects.GetNoTracking()
                .Where(m => m.Units.Any(i => i.ClientAccountId != null | i.ClientAccountId != 0)); // (ongewijzigd)

            foreach (var e in entities)
                response.AddValue(e.GetIdName());

            return response;
        }

        public DateOnly GetProjectStartDateConstruction(int projectid)
        {
            var e = _uow.Projects.GetById(projectid);
            return e?.StartDateConstruction ?? DateOnly.MinValue;
        }

        public int GetProjectExecutionDays(int projectid)
        {
            var e = _uow.Projects.GetById(projectid);
            return (int)(e?.ExecutionDays ?? 0);
        }

        public int GetWorkingDaysLeft(DateOnly finalconstructiondate, int projectid)
        {
            if (finalconstructiondate == DateOnly.MinValue) return -9999;

            // Verlet telt hier niet mee (zoals voorheen): enkel weekends, feestdagen en bouwverlof.
            return LaadWerkKalender(projectid).Tel(DateOnly.FromDateTime(DateTime.Now), finalconstructiondate, metVerlet: false);
        }

        public DateOnly GetFinalConstructionDay(int projectid, DateOnly startdate, int executiondays)
        {
            // Zonder weerstation rekenen we zonder verlet (de pagina's tonen daar een waarschuwing bij).
            return LaadWerkKalender(projectid).Voeg(startdate, executiondays);
        }

        /// <summary>Gedeelde werkkalender (zie <see cref="Planning.WerkKalender"/>): feestdagen/bouwverlof van bedrijf + project en het verlet van het weerstation.</summary>
        public Planning.WerkKalender LaadWerkKalender(int projectid)
        {
            var verlof = _uow.VacationDays.GetNoTracking()
                .Where(m => m.ProjectId == null || m.ProjectId == projectid)
                .Select(m => m.VacationDay)
                .ToArray();

            var weatherstationid = GetProjectWeatherstation(projectid);
            var verlet = weatherstationid == 0
                ? Array.Empty<DateOnly>()
                : _uow.BadWeatherDays.GetNoTracking()
                    .Where(m => m.WeatherstationId == weatherstationid)
                    .Select(m => m.Date)
                    .Distinct()
                    .ToArray();

            return new Planning.WerkKalender(verlof, verlet);
        }

        public string GetProjectFolderById(int id)
        {
            return _uow.Projects.GetNoTracking()
                .Where(m => m.ProjectId == id)
                .Select(m => m.ProjectFolder)
                .FirstOrDefault();
        }

        public GetResponse<WarningBO> CheckProjectFinished(string userid = "")
        {
            var response = new GetResponse<WarningBO>();

            var query = _uow.Projects.GetNoTracking()
                .Where(m => m.Status.StatusId == 1);

            if (!string.IsNullOrEmpty(userid))
                query = query.Where(m => m.AspNetUserId == userid);

            foreach (var e in query.Include(m => m.ProjectDocs))
            {
                if (e.DeliveryDate == null && e.DocDelivery == true)
                {
                    response.AddValue(new WarningBO
                    {
                        ID = e.ProjectId,
                        ProjectId = e.ProjectId,
                        Display = $"De voorlopige opleverdatum van project {e.ProjectName} is niet ingevuld.",
                        Type = "danger",
                        Category = "oplevering"
                    });
                }
                else
                {
                    var docWarn = CheckProjectDocs(e);
                    if (!string.IsNullOrEmpty(docWarn.Display))
                        response.AddValue(docWarn);

                    if (e.DeliveryDateDef == null && e.DocDefDelivery == true &&
                        e.DeliveryDate.HasValue &&
                        e.DeliveryDate.Value.AddYears(10).CompareTo(DateOnly.FromDateTime(DateTime.Today)) > 0)
                    {
                        var today = DateOnly.FromDateTime(DateTime.Today);
                        if (e.DeliveryDate.Value.AddMonths(12) <= today)
                        {
                            response.AddValue(new WarningBO
                            {
                                ID = e.ProjectId,
                                ProjectId = e.ProjectId,
                                Display = $"De definitieve oplevering van project {e.ProjectName} is nog niet gebeurd, gelieve deze aan te vragen!",
                                Type = "danger",
                                Category = "oplevering"
                            });
                        }
                        else if (e.DeliveryDate.Value.AddMonths(11) <= today)
                        {
                            response.AddValue(new WarningBO
                            {
                                ID = e.ProjectId,
                                ProjectId = e.ProjectId,
                                Display = $"De definitieve oplevering van project {e.ProjectName} kan gebeuren vanaf {e.DeliveryDate.Value.AddMonths(11)} , gelieve deze aan te vragen!",
                                Type = "warning",
                                Category = "oplevering"
                            });
                        }
                    }
                }
            }

            return response;
        }

        public WarningBO CheckProjectDocs(Project e)
        {
            var boDocs = new WarningBO();

            if (e.DeliveryDate.HasValue &&
                e.DeliveryDate.Value.AddYears(10).CompareTo(DateOnly.FromDateTime(DateTime.Today)) > 0)
            {
                boDocs.ID = e.ProjectId;
                boDocs.ProjectId = e.ProjectId;
                boDocs.Type = "warning";
                boDocs.Category = "documenten";

                void NeedDoc(bool required, ProjectDocType type, string label)
                {
                    if (!required) return;
                    if (e.ProjectDocs.Count(d => d.Type == (int)type) == 0)
                    {
                        boDocs.Display = string.IsNullOrEmpty(boDocs.Display)
                            ? $"Het project {e.ProjectName} ontbreekt volgende documenten : {label}"
                            : $"{boDocs.Display} , {label}";
                    }
                }

                NeedDoc(e.DocElectricalInspection == true, ProjectDocType.Electrical_inspection, "Elektrische keuring");
                NeedDoc(e.DocWaterInspection == true, ProjectDocType.Water_inspection, "Waterkeuring");
                NeedDoc(e.DocSewerInspection == true, ProjectDocType.Sewer_inspection, "Rioolkeuring");
                NeedDoc(e.DocFireInspection == true, ProjectDocType.Fire_inspection, "Brandkeuring");
                NeedDoc(e.DocDelivery == true, ProjectDocType.Delivery, "Voorlopige oplevering");
                NeedDoc(e.DocPid == true, ProjectDocType.PID, "PID");
            }

            return boDocs;
        }

        public Response InsertUpdate(ProjectBO project)
        {
            var response = new Response();
            if (string.IsNullOrWhiteSpace(project.Name))
            {
                response.AddError("Projectnaam is verplicht");
                return response;
            }

            Project entity = project.Id == 0
                ? _uow.Projects.GetNew()
                : _uow.Projects.GetById(project.Id);

            if (entity != null)
            {
                var err = ProjectTranslator.TranslateBOToEntity(entity, project, /* let op: oude uow param */ null);
                if (err != ErrorCode.Success)
                    response.AddError(err.ToString());
            }
            else
            {
                response.AddError("project not found");
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Project aangepast of toegevoegd", "Project niet aangepast of toegevoegd");

            return response;
        }

        public Response Delete(List<int> ids)
        {
            var response = new Response();

            foreach (var id in ids)
                _uow.Projects.DeleteObject(id);

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Record(s) verwijderd", "Geen records verwijderd");

            return response;
        }

        public Response Delete(List<ProjectBO> bos)
            => Delete(bos.Select(s => s.Id).ToList());

        public GetResponse<CompanyInvoiceSummaryBO> GetProjectIncommingInvoiceCompanySummaries(int projectid)
        {
            var response = new GetResponse<CompanyInvoiceSummaryBO>();
            var entities = _uow.IncommingInvoices.GetNoTracking()
                .Where(i => i.ProjectId == projectid)
                .Include(i => i.Contract).ThenInclude(c => c.Company)
                .Include(i => i.Company)
                .ToList();

            var grouped = entities
                .Select(i =>
                {
                    var company = i.Company ?? i.Contract?.Company;
                    return new
                    {
                        Company = company,
                        Total = i.Price
                    };
                })
                .Where(x => x.Company != null)
                .GroupBy(x => new { x.Company.CompanyId, x.Company.BedrijfsNaam })
                .Select(group => new CompanyInvoiceSummaryBO
                {
                    Company = new IdNameBO
                    {
                        ID = group.Key.CompanyId,
                        Display = group.Key.BedrijfsNaam
                    },
                    TotalInvoiced = group.Sum(x => x.Total)
                })
                .ToList();

            foreach (var summary in grouped)
            {
                response.AddValue(summary);
            }

            return response;
        }

        // Wheaterstations
        //public GetResponse<WheaterStationBO> GetWheaterstations()
        //{
        //}

        public GetResponse<IdNameBO> GetWheaterstationsSelect()
        {
            var response = new GetResponse<IdNameBO>();
            var entities = _uow.WheaterStations.GetNoTracking()
                .OrderBy(m => m.Name)
                .AsNoTracking()
                .ToList();

                    foreach (var e in entities)
                response.AddValue(e.GetIdName());

            return response;
        }

        public GetResponse<WheaterStationBO> GetWheaterstations(string searchterm)
        {
            var response = new GetResponse<WheaterStationBO>();
            var entities = _uow.WheaterStations.GetNoTracking()
                .Where(m => m.Name.Contains(searchterm))
                .OrderBy(m => m.Name)
                .ToList();

                    foreach (var e in entities)
            {
                var bo = new WheaterStationBO();
                var err = WheaterstationTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }


        // Badweatherdays
        public GetResponse<BadWeatherDayBO> GetBadWeatherDays(int weatherstationid, int type)
        {
            var response = new GetResponse<BadWeatherDayBO>();

            var entities = _uow.BadWeatherDays.GetNoTracking()
                .Where(m => m.WeatherstationId == weatherstationid && m.Type == type )
                .ToList();

            foreach (var e in entities)
            {
                var bo = new BadWeatherDayBO();
                var err = BadWeatherDayTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
            }
            return response;
        }

        public GetResponse<BadWeatherDayBO> GetBadWeatherDays(int weatherstationid, int type, int year)
        {
            var response = new GetResponse<BadWeatherDayBO>();
            var q = _uow.BadWeatherDays.GetNoTracking()
                .Where(m => m.WeatherstationId == weatherstationid && m.Type == type && m.Date.Year == year)
                   .ToList();

            foreach (var e in q)
            {
                var bo = new BadWeatherDayBO();
                var err = BadWeatherDayTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
            }
            return response;
        }

        public GetResponse<BadWeatherDayBO> GetClientWeatherDays(int weatherstationid, DateTime startdate, DateTime enddate)
        {
            var response = new GetResponse<BadWeatherDayBO>();
            var q = _uow.BadWeatherDays.GetNoTracking()
                .Where(m => m.WeatherstationId == weatherstationid
                         && m.Date >= DateOnly.FromDateTime(startdate)
                         && m.Date <= DateOnly.FromDateTime(enddate))
                   .ToList();

            foreach (var e in q)
            {
                var bo = new BadWeatherDayBO();
                var err = BadWeatherDayTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
            }
            return response;
        }

        public Response InsertUpdateBadWeatherDay(BadWeatherDayBO bwd)
        {
            var response = new Response();
            if (bwd.BWDate == DateOnly.MinValue) response.AddError("Datum is verplicht");
            if (!response.Success) return response;

            BadWeatherDays entity = bwd.Id == 0
                ? _uow.BadWeatherDays.GetNew()
                : _uow.BadWeatherDays.GetById(bwd.Id);

            if (entity is null)
            {
                response.AddError("Badweatherday not found");
                return response;
            }

            var err = BadWeatherDayTranslator.TranslateBOToEntity(entity, bwd);
            if (err != ErrorCode.Success) response.AddError(err.ToString());

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Slechtweerdag opgeslagen", "Slechtweerdag niet opgeslagen");

            response.Messages.Add(new Message { Type = MessageType.Value, Message = entity.Id.ToString() });
            return response;
        }

        public Response DeleteBadWeatherDays(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids)
                _uow.BadWeatherDays.DeleteObject(id);

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }
        public Response DeleteBadWeatherDays(List<BadWeatherDayBO> bos)
        {
            var ids = bos?.Select(s => s.Id).ToList() ?? new List<int>();
            return DeleteBadWeatherDays(ids);
        }


        // Vacationdays
        public GetResponse<VacationDayBO> GetVacationDays()
        {
            var response = new GetResponse<VacationDayBO>();
            var entities = _uow.VacationDays.GetNoTracking()
                   .Where(m => m.ProjectId == null)
                   .ToList();

            foreach (var e in entities)
            {
                var bo = new VacationDayBO();
                var err = VacationDayTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
            }
            return response;
        }

        public GetResponse<VacationDayBO> GetProjectVacationDays(int projectid)
        {
            var response = new GetResponse<VacationDayBO>();
            var q = _uow.VacationDays.GetNoTracking()
                .Where(m => m.ProjectId == projectid)
                   .ToList();

            foreach (var e in q)
            {
                var bo = new VacationDayBO();
                var err = VacationDayTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
            }
            return response;
        }

        public GetResponse<VacationDayBO> GetVacationDaysGeneral()
        {
            var response = new GetResponse<VacationDayBO>();
            var q = _uow.VacationDays.GetNoTracking()
                .Where(m => m.ProjectId == null || m.ProjectId == 0)
                   .ToList();

            foreach (var e in q)
            {
                var bo = new VacationDayBO();
                var err = VacationDayTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
            }
            return response;
        }

        public Response InsertUpdateVacationDay(VacationDayBO vacationday)
        {
            var response = new Response();
            if (vacationday is null || vacationday.VacationDay == default)
            {
                response.AddError("Datum is verplicht");
                return response;
            }

            // Alleen bij nieuwe invoer (Id == 0): bestond deze datum al?
            if (vacationday.Id == 0)
            {

                // Voeg hier extra keys toe indien per gebruiker/medewerker/project uniek moet zijn
                // Uniek per datum én per bereik: een algemene verlofdag (ProjectId leeg) botst niet met een verlofdag van een project.
                var scopeProjectId = vacationday.ProjectId ?? 0;
                var existing = _uow.VacationDays.Query()
                        .FirstOrDefault(x => x.VacationDay == vacationday.VacationDay
                                          && (scopeProjectId == 0 ? (x.ProjectId == null || x.ProjectId == 0) : x.ProjectId == scopeProjectId));

                if (existing != null)
                {
                    // Idempotent: geen nieuw record, gewoon het bestaande ID teruggeven (Success = true)
                    response.Messages.Add(new Message { Type = MessageType.Value, Message = existing.Id.ToString() });
                    return response;
                }
            }

            // Nieuw of update pad
            VacationDays entity = vacationday.Id == 0
                ? _uow.VacationDays.GetNew()
                : _uow.VacationDays.GetById(vacationday.Id);

            if (entity is null)
            {
                response.AddError("Vacationday not found");
                return response;
            }

            var err = VacationDayTranslator.TranslateBOToEntity(entity, vacationday);
            if (err != ErrorCode.Success)
            {
                response.AddError(err.ToString());
                return response;
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Verlofdag opgeslagen", "Verlofdag niet opgeslagen");

            response.Messages.Add(new Message { Type = MessageType.Value, Message = entity.Id.ToString() });
            return response;
        }


        public Response DeleteVacationDays(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids)
                _uow.VacationDays.DeleteObject(id);

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }
        public Response DeleteVacationDays(List<VacationDayBO> bos)
        {
            var ids = bos?.Select(s => s.Id).ToList() ?? new List<int>();
            return DeleteVacationDays(ids);
        }

        // ===== Statuses =====
        public GetResponse<ProjectStatusBO> GetStatuses()
        {
            var response = new GetResponse<ProjectStatusBO>();

            var entities = _uow.ProjectStatuses
                .GetNoTracking(); // AsNoTracking()

            foreach (var e in entities)
            {
                var bo = new ProjectStatusBO();
                var err = StatusTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<IdNameBO> GetStatusesForSelect()
        {
            var response = new GetResponse<IdNameBO>();
            var entities = _uow.ProjectStatuses.GetNoTracking();
            foreach (var e in entities) response.AddValue(e.GetIdName());
            return response;
        }

        // ===== Pictures =====
        public GetResponse<ProjectPictureBO> GetPictureById(int id)
        {
            var response = new GetResponse<ProjectPictureBO>();
            var entity = _uow.ProjectPictures.GetById(id);
            var bo = new ProjectPictureBO();

            var err = ProjectPictureTranslator.TranslateEntityToBO(entity, bo);
            if (err == ErrorCode.Success) response.Value = bo;
            else response.AddError(err.ToString());
            return response;
        }

        public GetResponse<ProjectPictureBO> GetPicturesByProjectId(int id)
        {
            var response = new GetResponse<ProjectPictureBO>();
            var entities = _uow.ProjectPictures
                .GetNoTracking()
                .Where(m => m.ProjectId == id);

            foreach (var e in entities)
            {
                var bo = new ProjectPictureBO();
                var err = ProjectPictureTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectPictureBO> GetPicturesByProjectSlug(string slug)
        {
            var response = new GetResponse<ProjectPictureBO>();
            var entities = _uow.ProjectPictures
                .GetNoTracking()
                .Where(m => m.ProjectNavigation.Slug == slug);

            foreach (var e in entities)
            {
                var bo = new ProjectPictureBO();
                var err = ProjectPictureTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectPictureBO> GetLatestPictures(int number)
        {
            var response = new GetResponse<ProjectPictureBO>();
            var entities = _uow.ProjectPictures
                .GetNoTracking()
                .OrderByDescending(m => m.Datetimeuploaded)
                .Take(number);

            foreach (var e in entities)
            {
                var bo = new ProjectPictureBO();
                var err = ProjectPictureTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectPictureBO> GetLatestProjectPictures(int number, int projectid)
        {
            var response = new GetResponse<ProjectPictureBO>();
            var entities = _uow.ProjectPictures
                .GetNoTracking()
                .Where(m => m.ProjectId == projectid && m.Type != 3)
                .OrderByDescending(m => m.Datetimeuploaded)
                .Take(number);

            foreach (var e in entities)
            {
                var bo = new ProjectPictureBO();
                var err = ProjectPictureTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public Response InsertUpdatePicture(ProjectPictureBO picture)
        {
            var response = new Response();
            if (picture == null) { response.AddError("Ongeldige invoer."); return response; }
            if (string.IsNullOrWhiteSpace(picture.Name)) response.AddError("Bestandsnaam is verplicht.");
            if (picture.ProjectId <= 0) response.AddError("ProjectId ontbreekt of is ongeldig.");
            if (!response.Success) return response;

            // 1) Bestaat project in DZÉLFD context/DB?
            var ctx = _uow.Context;
            var exists = ctx.Set<Project>().AsNoTracking().Any(p => p.ProjectId == picture.ProjectId);
            if (!exists) { response.AddError($"Project (id={picture.ProjectId}) bestaat niet."); return response; }

            // 2) Entity ophalen/aanmaken
            ProjectPictures? entity;
            if (picture.Id == 0)
            {
                entity = new ProjectPictures();
                ctx.Set<ProjectPictures>().Add(entity);
            }
            else
            {
                entity = _uow.ProjectPictures.GetById(picture.Id);
                if (entity == null) { response.AddError("Afbeelding niet gevonden."); return response; }
                // (optioneel) ProjectId niet wijzigen bij update:
                picture.ProjectId = entity.ProjectId ?? picture.ProjectId;
                ctx.Entry(entity).State = EntityState.Modified;
            }

            // 3) Project-relatie expliciet vastleggen (belangrijk)
            entity.ProjectId = picture.ProjectId; // FK-waarde
            if (ctx.Set<Project>().Local.All(p => p.ProjectId != picture.ProjectId))
                ctx.Attach(new Project { ProjectId = picture.ProjectId });
            // Als je een referentienavigatie hebt (bvb ProjectNavigation of Project), zet die dan:
            // entity.ProjectNavigation = proj;    // gebruik de juiste propertynaam

            // 4) Overige velden mappen
            entity.Name            = picture.Name;
            entity.Caption         = picture.Caption;
            entity.Type            = (int)picture.Type;
            entity.Datetimeuploaded = picture.DateTimeUploaded == default ? DateTime.Now : picture.DateTimeUploaded;
            entity.FacebookIdCopro = picture.FacebookIdCopro;
            entity.SectionId       = picture.SectionId;
            entity.IsPublic        = picture.IsPublic;
            entity.SortOrder       = picture.SortOrder;
            entity.MediaType       = picture.MediaType;
            entity.FileSizeBytes   = picture.FileSizeBytes;
            entity.WidthPx         = picture.WidthPx;
            entity.HeightPx        = picture.HeightPx;
            if (picture.HasVariants) entity.HasVariants = true; // nooit terugzetten via een BO dat de vlag niet kent
            entity.DurationSeconds = picture.DurationSeconds;

            // 5) Opslaan
            try
            {
                var saved = _uow.SaveChanges();
                if (saved <= 0) response.AddError("Geen wijzigingen opgeslagen.");
            }
            catch (Exception ex)
            {
                response.AddError($"Databasefout bij opslaan: {ex.Message}");
            }

            if (response.Success)
                response.Messages.Add(new Message { Type = MessageType.Value, Message = entity.Id.ToString() });

            return response;
        }



        public Response DeletePicture(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids)
                _uow.ProjectPictures.DeleteObject(id);

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        public Response SetDefaultProjectPicture(int projectid, int pictureid)
        {
            var response = new Response();
            if (projectid == 0)
            {
                response.AddError("Er moet een project of foto geselecteerd zijn.");
                return response;
            }

            var project = _uow.Projects.GetById(projectid);
            if (project == null)
            {
                response.AddError("project not found");
                return response;
            }

            if (pictureid == 0)
            {
                if (project.DefaultPicture != null) project.DefaultPictureId = null;
                var saved0 = _uow.SaveChanges();
                response.AddSaveChangesResult(saved0, "Hoofdfoto verwijderd", "Hoofdfoto niet aangepast");
                return response;
            }

            // reset bestaande hoofdfoto's naar nevenfoto
            foreach (var pic in project.ProjectPictures)
                if (pic.Type == (int)PictureType.Hoofdfoto)
                    pic.Type = (int)PictureType.Nevenfoto;

            if (project.DefaultPicture != null)
            {
                var old = _uow.ProjectPictures.GetById(project.DefaultPictureId ?? 0);
                if (old != null) old.Type = (int)PictureType.Nevenfoto;
            }

            project.DefaultPictureId = pictureid;
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Hoofdfoto ingesteld", "Hoofdfoto niet aangepast");
            return response;
        }

        public string GetFacebookAlbumIdCoproByProjectId(int id)
        {
            var p = _uow.Projects.GetById(id);
            return p?.FacebookAlbumId?.ToString() ?? string.Empty;
        }

        // ===== News =====
        public GetResponse<ProjectNewsBO> GetNewsById(int id)
        {
            var response = new GetResponse<ProjectNewsBO>();
            var entity = _uow.ProjectNews.GetNoTracking()
                .Where(m => m.Id == id)
                .Include(m => m.Picture)
                .FirstOrDefault();
            var bo = new ProjectNewsBO();

            var err = ProjectNewsTranslator.TranslateEntityToBO(entity, bo);
            if (err == ErrorCode.Success) response.Value = bo;
            else response.AddError(err.ToString());
            return response;
        }

        public GetResponse<ProjectNewsBO> GetNewsByProjectId(int id)
        {
            var response = new GetResponse<ProjectNewsBO>();
            var entities = _uow.ProjectNews
                .GetNoTracking()
                .Where(m => m.ProjectId == id)
                .Include(m => m.Picture)
                .OrderByDescending(m => m.Date);

            foreach (var e in entities)
            {
                var bo = new ProjectNewsBO();
                var err = ProjectNewsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectNewsBO> GetNewsByProjectSlug(string slug)
        {
            var response = new GetResponse<ProjectNewsBO>();
            var entities = _uow.ProjectNews
                .GetNoTracking()
                .Where(m => m.Project.Slug == slug)
                .OrderByDescending(m => m.Date);

            foreach (var e in entities)
            {
                var bo = new ProjectNewsBO();
                var err = ProjectNewsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectNewsBO> GetLatestNews(int number, int builderId = 0)
        {
            var response = new GetResponse<ProjectNewsBO>();
            var q = _uow.ProjectNews.GetNoTracking();

            if (builderId != 0)
                q = q.Where(m => m.Project.BuilderId == builderId);

            var entities = q.OrderByDescending(m => m.Date).Take(number);

            foreach (var e in entities)
            {
                var bo = new ProjectNewsBO();
                var err = ProjectNewsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectNewsBO> GetLatestProjectNews(int number, int projectid)
        {
            var response = new GetResponse<ProjectNewsBO>();
            var entities = _uow.ProjectNews
                .GetNoTracking()
                .Where(m => m.ProjectId == projectid)
                .OrderByDescending(m => m.Date)
                .Take(number)
                .Include(m => m.Picture);

            foreach (var e in entities)
            {
                var bo = new ProjectNewsBO();
                var err = ProjectNewsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public Response InsertUpdateNews(ProjectNewsBO newsItem)
        {
            var response = new Response();
            if (string.IsNullOrWhiteSpace(newsItem.TitleNL))
                response.AddError("Titel is verplicht");
            if (!response.Success) return response;

            ProjectNews entity;
            if (newsItem.Id == 0)
            {
                entity = _uow.ProjectNews.GetNew();
                if (newsItem.Picture is not null)
                    entity.Picture = _uow.ProjectPictures.GetNew();
            }
            else
            {
                entity = _uow.ProjectNews.GetById(newsItem.Id);
                if (newsItem.Picture is not null && newsItem.Picture.Id == 0)
                    entity.Picture = _uow.ProjectPictures.GetNew();
                else if (newsItem.Picture is not null)
                {
                    var errPic = ProjectPictureTranslator
                        .TranslateEntityToBO(_uow.ProjectPictures.GetById(newsItem.Picture.Id), newsItem.Picture);
                    if (errPic != ErrorCode.Success) response.AddError(errPic.ToString());
                }
            }

            if (entity != null)
            {
                var err = ProjectNewsTranslator.TranslateBOToEntity(entity, newsItem, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("Newsitem not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Nieuws aangepast/toegevoegd", "Nieuws niet aangepast/toegevoegd");
            return response;
        }

        public Response DeleteNews(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids)
                _uow.ProjectNews.DeleteObject(id);

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }


        // Levels
        public GetResponse<ProjectLevelBO> GetLevelsByProjectId(int id)
        {
            var response = new GetResponse<ProjectLevelBO>();
            var entities = _uow.ProjectLevels.GetNoTracking().Where(x => x.ProjectId == id);

            foreach (var e in entities)
            {
                var bo = new ProjectLevelBO();
                var err = ProjectLevelTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public Response InsertUpdateLevel(ProjectLevelBO level)
        {
            var response = new Response();
            if (string.IsNullOrWhiteSpace(level.Name)) response.AddError("Naam is verplicht");
            if (!response.Success) return response;

            ProjectLevels entity = level.Id == 0
                ? _uow.ProjectLevels.GetNew()
                : _uow.ProjectLevels.GetById(level.Id);

            if (entity != null)
            {
                var err = ProjectLevelTranslator.TranslateBOToEntity(entity, level, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("Level not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Level opgeslagen", "Level niet opgeslagen");
            return response;
        }

        // Sales settings
        public GetResponse<ProjectSalesSettingsBO> GetSalesSettings(int projectid)
        {
            var response = new GetResponse<ProjectSalesSettingsBO>();
            var entity = _uow.ProjectSalesSettings
                .GetNoTracking()
                .FirstOrDefault(m => m.Projectid == projectid);

            var bo = new ProjectSalesSettingsBO();
            var err = ProjectSalesSettingsTranslator.TranslateEntityToBO(entity, bo);
            if (err == ErrorCode.Success) response.Value = bo;
            else response.AddError(err.ToString());
            return response;
        }

        public GetResponse<ProjectSalesSettingsBO> GetSalesSettings(List<int> ids)
        {
            var response = new GetResponse<ProjectSalesSettingsBO>();
            var q = _uow.ProjectSalesSettings.GetNoTracking().Where(m => ids.Contains(m.Projectid));
            foreach (var e in q)
            {
                var bo = new ProjectSalesSettingsBO();
                var err = ProjectSalesSettingsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectSalesDataBO> GetProjectSalesData(List<int> ids)
        {
            var response = new GetResponse<ProjectSalesDataBO>();

            // Haal alle units van de betrokken projecten in één query
            var projectIds = ids.ToArray(); // belangrijk: local array

            var units = _uow.Units.GetNoTracking()
                .Where(u => projectIds.Contains(u.ProjectId))
                .Select(u => new
                {
                    u.Id,
                    u.ProjectId,
                    u.ClientAccountId,
                    u.AttachedUnit,
                    u.LinkedUnit,
                    u.Type,
                    u.LandValue,
                    u.LandValueSold,
                    DefaultOptionId = u.UnitFinishingOption.Where(o => o.IsDefault).Select(o => (int?)o.Id).FirstOrDefault(),
                    UnitConstructionValues = u.UnitConstructionValue
                        .Select(v => new
                        {
                            v.Value,
                            v.ValueSold,
                            v.FinishingOptionId
                        })
                })
                .ToList(); // ⬅️ materialiseer HIER


            foreach (var pid in ids)
            {
                // Filter 1x per project
                var u = units
                    .Where(m => m.ProjectId == pid && m.AttachedUnit == null && m.LinkedUnit == null)
                    .ToList();

                var living = u.Where(i => i.Type.GroupId == 1 || i.Type.GroupId == 4).ToList();
                var livingCount = living.Count;
                var livingSold = living.Count(i => i.ClientAccountId != null);

                // 💰 Totale waarde te koop (grond + bouwsom)
                decimal valueForSale = u
                    .Where(m => m.ClientAccountId == null)
                    .Select(m =>
                        (m.LandValue ?? 0m) +
                        // Eén rekenregel voor de constructieprijs (zie ServiceCore.Helpers.UnitPricing): met
                        // afwerkingen de STANDAARDafwerking (zoals de budgetten rekenen) i.p.v. ze allemaal op
                        // te tellen; zonder aangeduide standaard de goedkoopste.
                        UnitPricing.Compute(m.UnitConstructionValues.Select(x => (x.FinishingOptionId, x.Value ?? 0m)), m.DefaultOptionId).Standard)
                    .Sum();
                //

                // 💰 Totale waarde verkocht (grond + bouwsom verkocht)
                decimal valueSold = u
                    .Select(m =>
                        (m.LandValueSold ?? 0m) +
                        (m.UnitConstructionValues.Sum(x => (decimal?)x.ValueSold) ?? 0m))
                    .Sum();
                //

                // 📊 Percentages
                decimal percentageLiving = livingCount != 0
                    ? (decimal)(livingSold / (double)livingCount * 100)
                    : 100;

                decimal percentageSold = (valueSold + valueForSale) != 0
                    ? (decimal)(valueSold / (valueSold + valueForSale) * 100)
                    : 100;

                // 🏘️ Aantallen
                int numApts = u.Count(m => m.Type.Id == 1);
                int numHouses = u.Count(m => m.Type.Id == 2);
                int numCommercial = u.Count(m => m.Type.Id == 10);

                // 💶 Startprijs (minimale som van grond + bouw)
                decimal startingPrice = u
                    .Where(i => i.ClientAccountId == null && (i.Type.GroupId == 1 || i.Type.GroupId == 4))
                    .Select(i =>
                        UnitPricing.Compute(i.UnitConstructionValues.Select(v => (v.FinishingOptionId, v.Value ?? 0m))).From
                        + (i.LandValue ?? 0m))
                    .DefaultIfEmpty(0m)
                    .Min();

                //

                response.AddValue(new ProjectSalesDataBO
                {
                    ProjectId = pid,
                    LivingUnits = livingCount,
                    LivingUnitsSold = livingSold,
                    PercentageLivingUnitsSold = percentageLiving,
                    ValueForSale = valueForSale,
                    ValueSold = valueSold,
                    PercentageSold = percentageSold,
                    NumberAppartments = numApts,
                    NumberHouses = numHouses,
                    NumberCommercial = numCommercial,
                    StartingPrice = startingPrice
                });
            }

            return response;
        }



        public Response InsertUpdateSalesSettings(ProjectSalesSettingsBO salessettings)
        {
            var response = new Response();
            if (salessettings.ProjectId <= 0) response.AddError("ProjectID is verplicht");
            if (!response.Success) return response;

            ProjectSalesSettings entity = salessettings.SettingsId == 0
                ? _uow.ProjectSalesSettings.GetNew()
                : _uow.ProjectSalesSettings.GetById(salessettings.SettingsId);

            if (entity != null)
            {
                var err = ProjectSalesSettingsTranslator.TranslateBOToEntity(entity, salessettings, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("SalesSettings not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Sales settings opgeslagen", "Sales settings niet opgeslagen");
            return response;
        }
        public Response InsertUpdateSalesText(ProjectBO project)
        {
            var response = new Response();
            if (project.Id <= 0) response.AddError("ProjectID is verplicht");
            if (!response.Success) return response;

            Project entity =  _uow.Projects.GetById(project.Id);

            if (entity != null)
            {
                entity.CommercialTextNl = project.CommercialTextNL;
                entity.CommercialTitleNl = project.CommercialTitleNL;
            }
            else response.AddError("Project not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Project websitedata opgeslagen", "roject websitedata niet opgeslagen");
            return response;
        }

        public Response DeleteSalesSettings(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids) _uow.ProjectSalesSettings.DeleteObject(id);
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        public Response DeleteSalesSettings(List<ProjectSalesSettingsBO> bos)
            => DeleteSalesSettings(bos.Select(s => s.SettingsId).ToList());

        public decimal GetProjectVatPercentage(int projectid)
        {
            return (decimal)(_uow.ProjectSalesSettings
                .GetNoTracking()
                .Where(m => m.Projectid == projectid)
                .Select(m => m.Vatpercentage)
                .FirstOrDefault() ?? 0m);
        }

        // Docs
        public GetResponse<ProjectDocBO> GetProjectDocs(int projectid, ProjectDocType type = 0)
        {
            var response = new GetResponse<ProjectDocBO>();
            var q = _uow.ProjectDocs.GetNoTracking()
                .Where(m => m.ProjectId == projectid && m.ClientAccountId == null);

            if (type != 0) q = q.Where(m => m.Type == (int)type);

            foreach (var e in q.OrderByDescending(m => m.Name))
            {
                var bo = new ProjectDocBO();
                var err = ProjectDocsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<IdNameBO> GetProjectDocsForSelect(int projectid, ProjectDocType type = ProjectDocType.Sales)
        {
            var response = new GetResponse<IdNameBO>();
            var entities = _uow.ProjectDocs.GetNoTracking()
                .Where(m => m.ProjectId == projectid && m.Type == (int)type && m.ClientAccountId == null)
                .OrderByDescending(m => m.Name);

            foreach (var e in entities) response.AddValue(e.GetIdName());
            return response;
        }

        public GetResponse<ProjectDocBO> GetProjectDoc(int docid)
        {
            var response = new GetResponse<ProjectDocBO>();
            var entity = _uow.ProjectDocs.GetNoTracking().FirstOrDefault(m => m.Id == docid);

            var bo = new ProjectDocBO();
            var err = ProjectDocsTranslator.TranslateEntityToBO(entity, bo);
            if (err == ErrorCode.Success) response.AddValue(bo);
            else response.AddError(err.ToString());
            return response;
        }

        public GetResponse<ProjectDocBO> GetClientDocs(int clientaccountid)
        {
            var response = new GetResponse<ProjectDocBO>();
            var entities = _uow.ProjectDocs.GetNoTracking()
                .Where(m => m.ClientAccountId == clientaccountid)
                .OrderByDescending(m => m.Name);

            foreach (var e in entities)
            {
                var bo = new ProjectDocBO();
                var err = ProjectDocsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectDocBO> GetLatestProjectDocs(int number, int projectid)
        {
            var response = new GetResponse<ProjectDocBO>();
            var entities = _uow.ProjectDocs.GetNoTracking()
                .Where(m => m.ProjectId == projectid && m.ClientAccountId == null)
                .OrderByDescending(m => m.Date)
                .Take(number);

            foreach (var e in entities)
            {
                var bo = new ProjectDocBO();
                var err = ProjectDocsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ProjectDocBO> GetLatestClientDocs(int number, int clientaccountid)
        {
            var response = new GetResponse<ProjectDocBO>();
            var entities = _uow.ProjectDocs.GetNoTracking()
                .Where(m => m.ClientAccountId == clientaccountid)
                .OrderByDescending(m => m.Date)
                .Take(number);

            foreach (var e in entities)
            {
                var bo = new ProjectDocBO();
                var err = ProjectDocsTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }


        public Response InsertUpdateProjectDoc(ProjectDocBO projectDoc)
        {
            var response = new Response();

            if (projectDoc.ProjectId <= 0)
                response.AddError("ProjectID is verplicht");

            // Bestandsnaam enkel verplicht bij NIEUW document
            if (projectDoc.Docid == 0 && string.IsNullOrWhiteSpace(projectDoc.Filename))
                response.AddError("Bestandsnaam is verplicht");

            if (!response.Success) return response;

            ProjectDocs entity;
            IdNameBO toDelete = null;

            if (projectDoc.Docid == 0)
            {
                // unicity voor keycombinationcertificate
                if (projectDoc.Type == ProjectDocType.keycombinationcertificate)
                    toDelete = GetProjectDocsForSelect(projectDoc.ProjectId, ProjectDocType.keycombinationcertificate)
                               .Values.FirstOrDefault();

                entity = _uow.ProjectDocs.GetNew();

                // sortorder veilig berekenen (server-side translatable)
                var maxSort = _uow.ProjectDocs.GetNoTracking()
                    .Where(m => m.ProjectId == projectDoc.ProjectId)
                    .Select(m => (int?)m.SortOrder)
                    .Max() ?? 0;
                projectDoc.SortOrder = maxSort + 1;

            }
            else
            {
                entity = _uow.ProjectDocs.GetById(projectDoc.Docid);
                if (entity == null)
                {
                    response.AddError("ProjectDoc not found");
                    return response;
                }
            }

            var err = ProjectDocsTranslator.TranslateBOToEntity(entity, projectDoc, _uow);
            if (err != ErrorCode.Success)
            {
                response.AddError(err.ToString());
                return response;
            }

            if (toDelete != null)
                _uow.ProjectDocs.DeleteObject(toDelete.ID);

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Document opgeslagen", "Document niet opgeslagen");
            return response;
        }


        public Response DeleteProjectDoc(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids) _uow.ProjectDocs.DeleteObject(id);
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        public Response DeleteProjectDoc(List<ProjectDocBO> bos)
            => DeleteProjectDoc(bos.Select(s => s.Docid).ToList());

        // ===== Contact Requests =====
        public Response InsertProjectContactRequest(ContactRequestBO request)
        {
            var response = new Response();
            if (request == null)
            {
                response.AddError("Contactaanvraag is leeg");
                return response;
            }

            var entity = _uow.ContactRequests.GetNew();
            var err = ContactRequestTranslator.TranslateBOToEntity(entity, request);
            if (err != ErrorCode.Success)
            {
                response.AddError(err.ToString());
                return response;
            }

            var saved = _uow.SaveChanges();
            response.InsertedId = entity.Id;
            response.AddSaveChangesResult(saved, "Contactaanvraag opgeslagen", "Contactaanvraag niet opgeslagen");
            return response;
        }

        public GetResponse<ContactRequestBO> GetProjectContactRequests(int projectid)
        {
            var response = new GetResponse<ContactRequestBO>();
            var query = _uow.ContactRequests.GetNoTracking();

            if (projectid > 0)
                query = query.Where(c => c.ProjectId == projectid);

            var entities = query.OrderByDescending(c => c.CreatedAt).ToList();

            foreach (var e in entities)
            {
                var bo = new ContactRequestBO();
                var err = ContactRequestTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }

            return response;
        }

        public Response UpdateContactRequestGroup(int projectid, string email, string fullname, string phone, ContactRequestBO updatedValues)
        {
            var response = new Response();

            if (updatedValues == null)
            {
                response.AddError("Contactgegevens ontbreken");
                return response;
            }

            var query = _uow.ContactRequests.GetNormal();

            if (projectid > 0)
                query = query.Where(c => c.ProjectId == projectid);

            var normalizedEmail = NormalizeContactValue(email);
            var normalizedName = NormalizeContactValue(fullname);
            var normalizedPhone = NormalizeContactValue(phone);

            var matches = query.ToList()
                .Where(c => MatchesContactGroup(c, normalizedEmail, normalizedName, normalizedPhone))
                .ToList();

            if (!matches.Any())
            {
                response.AddError("Geen contact gevonden om bij te werken");
                return response;
            }

            foreach (var contact in matches)
            {
                contact.Firstname = updatedValues.Firstname;
                contact.Lastname = updatedValues.Lastname;
                contact.Fullname = !string.IsNullOrWhiteSpace(updatedValues.Fullname)
                    ? updatedValues.Fullname
                    : $"{updatedValues.Firstname} {updatedValues.Lastname}".Trim();
                contact.Email = updatedValues.Email;
                contact.Phone = updatedValues.Phone;
                if (updatedValues.CreatedAt != default)
                    contact.CreatedAt = updatedValues.CreatedAt;
                if (!string.IsNullOrWhiteSpace(updatedValues.SourceSite))
                    contact.SourceSite = updatedValues.SourceSite;
            }

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Contact bijgewerkt", "Contact niet bijgewerkt");
            return response;
        }

        public Response DeleteContactRequestGroup(int projectid, string email, string fullname, string phone)
        {
            var response = new Response();
            var query = _uow.ContactRequests.GetNormal();

            if (projectid > 0)
                query = query.Where(c => c.ProjectId == projectid);

            var normalizedEmail = NormalizeContactValue(email);
            var normalizedName = NormalizeContactValue(fullname);
            var normalizedPhone = NormalizeContactValue(phone);

            var matches = query.ToList()
                .Where(c => MatchesContactGroup(c, normalizedEmail, normalizedName, normalizedPhone))
                .ToList();

            if (!matches.Any())
            {
                response.AddError("Geen contact gevonden om te verwijderen");
                return response;
            }

            foreach (var contact in matches)
            {
                _uow.ContactRequests.Remove(contact);
            }

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Contact verwijderd", "Contact niet verwijderd");
            return response;
        }

        private static bool MatchesContactGroup(ContactRequests contact, string normalizedEmail, string normalizedName, string normalizedPhone)
        {
            var contactEmail = NormalizeContactValue(contact.Email);
            var contactName = NormalizeContactValue(GetContactName(contact));
            var contactPhone = NormalizeContactValue(contact.Phone);

            if (!string.IsNullOrWhiteSpace(normalizedEmail))
            {
                return contactEmail == normalizedEmail;
            }

            return contactName == normalizedName && contactPhone == normalizedPhone;
        }

        private static string GetContactName(ContactRequests contact)
        {
            if (!string.IsNullOrWhiteSpace(contact.Fullname))
                return contact.Fullname;

            return $"{contact.Firstname} {contact.Lastname}".Trim();
        }

        private static string NormalizeContactValue(string value)
            => string.IsNullOrWhiteSpace(value) ? string.Empty : value.Trim().ToLowerInvariant();


        // ===== PaymentGroups =====
        public GetResponse<ProjectPaymentGroupBO> GetProjectPaymentGroups(int projectid)
        {
            var response = new GetResponse<ProjectPaymentGroupBO>();
            var entities = _uow.PaymentGroups
                .GetNormal()
                .Include(m => m.VatType)
                .Include(m => m.InvoicingPaymentStages)
                    .ThenInclude(s => s.Doc)
                .Include(m => m.InvoicingPaymentStages)
                    .ThenInclude(s => s.InvoicesDetails)
                .Where(m => m.ProjectId == projectid)
                .OrderByDescending(m => m.Name);

            foreach (var e in entities)
            {
                var bo = new ProjectPaymentGroupBO();
                var err = ProjectPaymentGroupTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }

            response.Values = response.Values.OrderBy(m => m.Name).ToList();
            return response;
        }

        public GetResponse<ProjectPaymentGroupBO> GetProjectPaymentGroup(int groupid)
        {
            var response = new GetResponse<ProjectPaymentGroupBO>();
            var e = _uow.PaymentGroups
                .GetNormal()
                .Include(g => g.VatType)
                .Include(g => g.InvoicingPaymentStages)
                    .ThenInclude(s => s.Doc)
                .Include(g => g.InvoicingPaymentStages)
                    .ThenInclude(s => s.InvoicesDetails)
                .FirstOrDefault(m => m.Id == groupid);

            var bo = new ProjectPaymentGroupBO();
            var err = ProjectPaymentGroupTranslator.TranslateEntityToBO(e, bo);
            if (err == ErrorCode.Success) response.AddValue(bo);
            else response.AddError(err.ToString());
            return response;
        }


        public GetResponse<IdNameBO> GetProjectPaymentGroupsForSelect(int projectid)
        {
            var response = new GetResponse<IdNameBO>();
            var entities = _uow.PaymentGroups.GetNoTracking().Where(m => m.ProjectId == projectid);
            foreach (var e in entities) response.AddValue(e.GetIdName());
            response.Values = response.Values.OrderBy(m => m.Display).ToList();
            return response;
        }

        public Response InsertUpdateProjectPaymentGroup(ProjectPaymentGroupBO groupBo)
        {
            var response = new Response();
            if (groupBo.ProjectId <= 0) response.AddError("ProjectID is verplicht");
            if (string.IsNullOrWhiteSpace(groupBo.Name)) response.AddError("Naam is verplicht");
            if (!response.Success) return response;

            InvoicingPaymentGroup entity = groupBo.Id == 0
                ? _uow.PaymentGroups.GetNew()
                : _uow.PaymentGroups.GetById(groupBo.Id);

            if (entity != null)
            {
                var err = ProjectPaymentGroupTranslator.TranslateBOToEntity(entity, groupBo, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("ProjectPaymentGroup not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Betalingsgroep opgeslagen", "Betalingsgroep niet opgeslagen");
            return response;
        }

        public void LinkPaymentGroupToUnit(int unitid, int paymentgroupid)
        {
            var unit = _uow.Units.GetById(unitid);
            if (unit != null)
            {
                unit.PaymentGroupId = paymentgroupid;
                _uow.SaveChanges();
            }
        }

        public Response DeleteProjectPaymentGroup(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids) _uow.PaymentGroups.DeleteObject(id);
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        public Response DeleteProjectPaymentGroup(List<ProjectPaymentGroupBO> bos)
            => DeleteProjectPaymentGroup(bos.Select(s => s.Id).ToList());


        // ===== PaymentStages =====
        public GetResponse<ProjectPaymentStageBO> GetProjectPaymentStage(int stageid)
        {
            var response = new GetResponse<ProjectPaymentStageBO>();
            var e = _uow.PaymentStages
                .GetNoTracking()
                .Include(m => m.Group)
                .FirstOrDefault(m => m.Id == stageid);

            var bo = new ProjectPaymentStageBO();
            var err = ProjectPaymentStageTranslator.TranslateEntityToBO(e, bo);
            if (err == ErrorCode.Success) response.AddValue(bo);
            else response.AddError(err.ToString());
            return response;
        }

        public GetResponse<UnitWithStagesBO> GetProjectInvoicableUnits(int projectid)
        {
            var response = new GetResponse<UnitWithStagesBO>();

            // 1) Units materialiseren (enkel klanten met akte-datum t.e.m. morgen)
            var cutoffDate = DateOnly.FromDateTime(DateTime.Today).AddDays(1);
            var units = _uow.Units.GetNoTracking()
                .Where(u =>
                    u.ProjectId == projectid &&
                    u.ClientAccountId > 0 &&
                    u.ClientAccount.DateDeedOfSale != null &&
                    u.ClientAccount.DateDeedOfSale.Value <= cutoffDate)
                .Include(m => m.PaymentGroup)
                .Include(m => m.ClientAccount)
                // Nodig voor UnitTranslator's UnitBO.ConstructionValues (InvoicingV2, 2026-09-29):
                // zonder deze Include komt UnitConstructionValue leeg mee en berekent elke schijf €0.
                // De oude Invoicing-pagina toonde nooit een bedrag per schijf en miste dit dus nooit.
                .Include(m => m.UnitConstructionValue)
                .ToList();

            if (units.Count == 0) return response;

            var unitIds = units.Select(u => u.Id).ToList();

            // 2) Payment groups per unit (direct en via UnitConstructionValue)
            var groupMap = units
                .ToDictionary(u => u.Id, u => new HashSet<int>());

            foreach (var unit in units)
            {
                if (unit.PaymentGroupId.HasValue)
                    groupMap[unit.Id].Add(unit.PaymentGroupId.Value);
            }

            var cvGroups = _uow.UnitConstructionValues.GetNoTracking()
                .Where(cv => cv.PaymentGroupId != null && unitIds.Contains(cv.UnitId))
                .Select(cv => new { cv.UnitId, GroupId = cv.PaymentGroupId!.Value })
                .ToList();

            foreach (var cv in cvGroups)
                groupMap[cv.UnitId].Add(cv.GroupId);

            // 3) Stages ophalen voor alle relevante groepen
            var groupIds = groupMap.Values.SelectMany(g => g).Distinct().ToList();
            if (groupIds.Count == 0) return response;

            // Alle schijven van de relevante groepen (niet enkel Invoicable==true) — een schijf kan ook
            // per eenheid apart "bereikt" zijn (UnitPaymentStageReached, migratie 062/PaymentStagesV2)
            // zonder dat de groep-brede vlag aanstaat. Zie stap 5 hieronder voor de eigenlijke OR-check.
            var stages = _uow.PaymentStages.GetNoTracking()
                .Include(s => s.Group)
                .Include(s => s.InvoicesDetails)
                .Where(s => groupIds.Contains(s.GroupId))
                .ToList();

            if (stages.Count == 0) return response;

            var stageIds = stages.Select(s => s.Id).Distinct().ToList();

            // 4) Gefactureerde combinaties (StageId × UnitId) uitsluiten
            var invoicedPairs = _uow.InvoiceDetails.GetNoTracking()
                .Where(d => d.PaymentStageId != null && stageIds.Contains(d.PaymentStageId.Value)
                            && d.UnitId != null && unitIds.Contains(d.UnitId.Value))
                .Select(d => new { d.PaymentStageId, d.UnitId })
                .ToList() // tuple literals can’t be translated in EF expressions
                .Select(d => (StageId: d.PaymentStageId!.Value, UnitId: d.UnitId!.Value))
                .Distinct()
                .ToHashSet();

            // Per-eenheid "bereikt" (migratie 062, PaymentStagesV2/21h) — een schijf×eenheid is
            // factureerbaar zodra ÓF de groep-brede Invoicable-vlag aanstaat ÓF hier een rij voor
            // bestaat. Zelfde OR-logica als ProjectenController.PaymentStagesV2.cs se IsReached; zonder
            // deze check kwam een via Betalingsschijven "bereikt aangeduide" schijf hier nooit door
            // (Niels 2026-09-30, gemelde bug: schijf stond op "bereikt" maar verscheen niet in Facturatie).
            var reachedPairs = _uow.UnitPaymentStageReached.GetNoTracking()
                .Where(r => stageIds.Contains(r.PaymentStageId) && unitIds.Contains(r.UnitId))
                .Select(r => new { r.PaymentStageId, r.UnitId })
                .ToList()
                .Select(r => (StageId: r.PaymentStageId, UnitId: r.UnitId))
                .ToHashSet();

            // 5) Units + bijhorende stages materialiseren
            foreach (var unit in units)
            {
                if (!groupMap.TryGetValue(unit.Id, out var unitGroupIds) || unitGroupIds.Count == 0)
                    continue;

                var unitStages = stages
                    .Where(s => unitGroupIds.Contains(s.GroupId) && !invoicedPairs.Contains((s.Id, unit.Id))
                                && (s.Invoicable || reachedPairs.Contains((s.Id, unit.Id))))
                    .ToList();

                if (unitStages.Count == 0) continue;

                var bo = new UnitWithStagesBO();
                var unitBo = new UnitBO();

                foreach (var stage in unitStages)
                {
                    var stageBo = new ProjectPaymentStageBO();
                    var err2 = ProjectPaymentStageTranslator.TranslateEntityToBO(stage, stageBo);
                    if (err2 == ErrorCode.Success) bo.PaymentStages.Add(stageBo);
                    else response.AddError(err2.ToString());
                }

                var err = UnitTranslator.TranslateEntityToBO(unit, unitBo);
                if (err == ErrorCode.Success)
                {
                    bo.Unit = unitBo;
                    response.AddValue(bo);
                }
                else response.AddError(err.ToString());
            }

            return response;
        }

        public Response InsertUpdateProjectPaymentStage(ProjectPaymentStageBO stageBo)
        {
            var response = new Response();
            if (stageBo.GroupId <= 0) response.AddError("GroupID is verplicht");
            if (string.IsNullOrWhiteSpace(stageBo.Name)) response.AddError("Naam is verplicht");
            if (!response.Success) return response;

            InvoicingPaymentStages entity = stageBo.Id == 0
                ? _uow.PaymentStages.GetNew()
                : _uow.PaymentStages.GetById(stageBo.Id);

            if (entity != null)
            {
                var err = ProjectPaymentStageTranslator.TranslateBOToEntity(entity, stageBo, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("ProjectPaymentStage not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Betalingsfase opgeslagen", "Betalingsfase niet opgeslagen");
            return response;
        }

        public Response UpdateProjectPaymentStageInvoicable(int stageid, bool invoicable)
        {
            var response = new Response();
            if (stageid <= 0) response.AddError("StageId is verplicht");
            if (!response.Success) return response;

            var entity = _uow.PaymentStages.GetById(stageid);
            if (entity != null) entity.Invoicable = invoicable;
            else response.AddError("ProjectPaymentStage not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Invoicable vlag aangepast", "Invoicable vlag niet aangepast");
            return response;
        }

        public bool CheckProjectPaymentStageDocInUse(int docid)
        {
            var count = _uow.PaymentStages.GetNoTracking().Count(m => m.DocId == docid);
            return count != 0;
        }


        // ===== Invoicing =====
        public GetResponse<ChangeOrderBO> GetProjectInvoicableChangeOrders(int projectid)
        {
            var response = new GetResponse<ChangeOrderBO>();
            var entities = _uow.ChangeOrders.GetNoTracking()
                .Where(m =>
                   m.ProjectId == projectid &&
                    m.Invoiceable &&
                    m.DateAgreement != null &&
                    m.ChangeOrderDetail.Any(i => i.Invoicable != false && i.Invoiced != true) &&
                    m.ClientAccountId > 0 &&
                    m.ChangeOrderDetail.Count(i => i.Invoiced == true) < m.ChangeOrderDetail.Count())
                .Include(m => m.ClientAccount )
                .Include(m => m.ContractActivity)
                .ThenInclude (m => m.Contract)
                .ThenInclude(m => m.Company)
                .Include(m => m.ChangeOrderDetail);
            foreach (var e in entities)
            {
                var bo = new ChangeOrderBO();
                var err = ChangeOrderTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<InvoiceBO> GetInvoicesByUnitIds(List<int> unitIds)
        {
            var response = new GetResponse<InvoiceBO>();
            var entities = _uow.Invoices.GetNoTracking().Where(InvoicesQuery.GetUnitsQuery(unitIds));

            foreach (var e in entities)
            {
                var bo = new InvoiceBO();
                var err = InvoiceTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<UtilityCostBO> GetProjectUtilityCost(int projectid, int clientid)
        {
            var response = new GetResponse<UtilityCostBO>();

            var udao = _uow.Units;
            var numberOfUnits = udao.GetNoTracking()
                .Count(m => m.ProjectId == projectid && (m.Type.GroupId == 1 || m.Type.GroupId == 4));

            // Contractlijnen nuts
            var contractActs = _uow.ContractActivities.GetNoTracking()
                .Where(m => m.Contract.ProjectId == projectid && m.ActivityId == 280);

            foreach (var act in contractActs)
            {
                decimal paid = _uow.IncommingInvoiceDetails.GetNoTracking()
                    .Where(m =>
                        m.ContractAct.ActivityId == 280 &&
                        m.Type == (decimal)IncommingInvoiceType.Contract &&
                        m.IncommingInvoice.ContractId == act.ContractId)
                    .Select(m => (decimal?)m.Price).Sum() ?? 0m;

                if (paid <= (act.Price ?? 0m))
                {
                    // percentages
                    var util = _uow.UtilityPercentages.GetNoTracking();
                    decimal pClient = util.Where(m => m.ContractId == act.ContractId && m.ClientAccountId == clientid)
                                          .Select(s => (decimal?)s.Percentage).Sum() ?? 0m;
                    decimal pOther = util.Where(m => m.ContractId == act.ContractId)
                                          .Select(s => (decimal?)s.Percentage).Sum() ?? 0m;
                    int otherUnits = util.Count(m => m.ContractId == act.ContractId);

                    decimal clientPct = pClient == 0
                        ? (100 - pOther) / (decimal)(Math.Max(1, numberOfUnits - otherUnits))
                        : pClient;

                    response.AddValue(new UtilityCostBO
                    {
                        ProjectId = projectid,
                        Price = (act.Price ?? 0m) - paid,
                        Description = "- NOG TE FACTUREREN -",
                        CompanyName = act.Contract.Company.BedrijfsNaam,
                        Percentage = clientPct
                    });
                }
            }

            // Inkomende facturen (los)
            var details = _uow.IncommingInvoiceDetails.GetNoTracking()
                .Where(m => m.IncommingInvoice.ProjectId == projectid &&
                           (m.ActId == 280 || m.ContractAct.ActivityId == 280));

            foreach (var d in details)
            {
                var util = _uow.UtilityPercentages.GetNoTracking();
                decimal pClient = util.Where(m => m.IncommingInvoiceDetailId == d.Id && m.ClientAccountId == clientid)
                                      .Select(s => (decimal?)s.Percentage).Sum() ?? 0m;
                decimal pOther = util.Where(m => m.IncommingInvoiceDetailId == d.Id)
                                      .Select(s => (decimal?)s.Percentage).Sum() ?? 0m;
                int otherUnits = util.Count(m => m.IncommingInvoiceDetailId == d.Id);

                decimal clientPct = pClient == 0
                    ? (100 - pOther) / (decimal)(Math.Max(1, numberOfUnits - otherUnits))
                    : pClient;

                response.AddValue(new UtilityCostBO
                {
                    ProjectId = projectid,
                    Price = (decimal)(d.Price ?? 0m),
                    Description = d.Description,
                    CompanyName = d.IncommingInvoice.CompanyId == null
                                  ? d.IncommingInvoice.Contract.Company.BedrijfsNaam
                                  : d.IncommingInvoice.Company.BedrijfsNaam,
                    Percentage = clientPct
                });
            }

            return response;
        }

        public Response InsertUpdateProjectInvoice(InvoiceBO invoiceBo)
        {
            var response = new Response();

            if (string.IsNullOrWhiteSpace(invoiceBo.Filename)) response.AddError("Bestandsnaam is verplicht");
            if (invoiceBo.Rows.Count == 0) response.AddError("Er is minstens één detailrij nodig");
            if (!response.Success) return response;

            Invoices entity = invoiceBo.Id == 0
                ? _uow.Invoices.GetNew()
                : _uow.Invoices.GetById(invoiceBo.Id);

            if (entity != null)
            {
                var err = InvoiceTranslator.TranslateBOToEntity(entity, invoiceBo, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("Invoice not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Factuur opgeslagen", "Factuur niet opgeslagen");
            return response;
        }

        public Response InsertUpdateProjectInvoices(List<InvoiceBO> invoices)
        {
            var response = new Response();

            foreach (var inv in invoices)
            {
                if (string.IsNullOrWhiteSpace(inv.Filename)) response.AddError("Bestandsnaam is verplicht");
                if (inv.Rows.Count == 0) response.AddError("Er is minstens één detailrij nodig");
                if (!response.Success) return response;

                Invoices entity = inv.Id == 0
                    ? _uow.Invoices.GetNew()
                    : _uow.Invoices.GetById(inv.Id);

                if (entity != null)
                {
                    var err = InvoiceTranslator.TranslateBOToEntity(entity, inv, _uow);
                    if (err != ErrorCode.Success) response.AddError(err.ToString());
                }
                else response.AddError("Invoice not found");

                var saved = _uow.SaveChanges();
                response.AddSaveChangesResult(saved, "Factuur opgeslagen", "Factuur niet opgeslagen");
            }

            return response;
        }


        // Contracts
        public GetResponse<ContractBO> GetProjectContracts(int projectid)
        {
            var response = new GetResponse<ContractBO>();
            var entities = _uow.Contracts.GetNoTracking()
                .Where(m => m.ProjectId == projectid)
                .Include(m => m.ContractActivity)
                    .ThenInclude(m => m.Activity)
                        .ThenInclude(m => m.Group)
                .Include(m => m.ContractActivity)
                    .ThenInclude(m => m.ContractAdditionalOrder)
                .Include(m => m.Company);

            foreach (var e in entities)
            {
                var bo = new ContractBO();
                var err = ContractTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<IdNameBO> GetProjectContractsForSelect(int projectid)
        {
            var response = new GetResponse<IdNameBO>();
            var entities = _uow.Contracts.GetNoTracking()
                .Where(m => m.ProjectId == projectid)
                .Include(m => m.Company)
                .Include(m => m.ContractActivity)
                    .ThenInclude(m => m.Activity);

            foreach (var e in entities) response.AddValue(e.GetIdName());
            return response;
        }

        public GetResponse<IdNameBO> GetProjectContractActivitiesForSelect(int projectid)
        {
            var response = new GetResponse<IdNameBO>();

            var contracts = _uow.Contracts.GetNoTracking().Where(m => m.ProjectId == projectid)
                .Include(m => m.Company)
                .Include(m => m.ContractActivity)
                .ThenInclude(m => m.Activity);

            foreach (var c in contracts)
                foreach (var act in c.ContractActivity)
                {
                    IdNameBO bo = new IdNameBO();
                    bo.ID = act.Id;
                    bo.Display = act.Activity.Omschrijving + " - " + c.Company.BedrijfsNaam;
                    response.AddValue(bo);
                }

                    

            return response;
        }

        public Response InsertUpdateProjectContract(ContractBO contractBo)
        {
            var response = new Response();
            if (contractBo.ProjectId <= 0) response.AddError("Er is geen geldig project geselecteerd voor dit contract.");
            if (contractBo.Company.ID == 0) response.AddError("Bedrijf selecteren is verplicht");
            if (contractBo.Activities.Count == 0) response.AddError("Er is minstens één lot nodig");
            if (!response.Success) return response;

            Contract entity =
                contractBo.Id == 0
                    ? _uow.Contracts.GetNew()
                    : _uow.Contracts.GetNormal()
                        .Where(m => m.Id == contractBo.Id)
                        .Include(m => m.ContractActivity)
                            .ThenInclude(m => m.Activity)
                        .Include(m => m.ContractActivity)
                            .ThenInclude(m => m.ContractAdditionalOrder)
                        .SingleOrDefault();

            if (entity != null)
            {
                var err = ContractTranslator.TranslateBOToEntity(entity, contractBo, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("Contract not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Contract opgeslagen", "Contract niet opgeslagen");
            return response;
        }

        public GetResponse<ContractBO> GetContract(int contractid)
        {
            var response = new GetResponse<ContractBO>();
            var e = _uow.Contracts.GetNormal()
                .Where(m => m.Id == contractid)
                .Include(m => m.Company)
                .Include(m => m.ContractActivity).ThenInclude(m => m.Activity)
                .Include(m => m.ContractActivity).ThenInclude(m => m.ChangeOrder)
                .Include(m => m.ContractActivity).ThenInclude(m => m.ContractAdditionalOrder)
                .FirstOrDefault();

            var bo = new ContractBO();
            var err = ContractTranslator.TranslateEntityToBO(e, bo);
            if (err == ErrorCode.Success) response.AddValue(bo);
            else response.AddError(err.ToString());
            return response;
        }

        public bool ContractHasLinkedData(int contractId)
        {
            return _uow.Contracts.GetNoTracking()
                .Where(c => c.Id == contractId)
                .Any(c => c.IncommingInvoices.Any() ||
                          c.ContractActivity.Any(ca => ca.ChangeOrder.Any() || ca.IncommingInvoiceDetail.Any()));
        }

        public Response DeleteContracts(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids)
            {
                if (ContractHasLinkedData(id))
                {
                    response.AddError("Het contract heeft gekoppelde facturen of wijzigingsopdrachten en kan niet worden verwijderd.");
                    return response;
                }
                _uow.Contracts.DeleteObject(id);
            }
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        public GetResponse<IdNameBO> GetContractChangeOrdersForSelect(int contractid)
        {
            var response = new GetResponse<IdNameBO>();
            var entities = _uow.ChangeOrders.GetNoTracking()
                .Where(m => m.ContractActivity.ContractId == contractid);
            foreach (var e in entities) response.AddValue(e.GetIdName());
            return response;
        }

        public GetResponse<ContractBO> GetProjectContractsWithoutInvoices(int projectid, int activityid = 0)
        {
            var response = new GetResponse<ContractBO>();
            IEnumerable<Contract> entities;

            if (activityid == 0)
            {
                entities = _uow.Contracts.GetNoTracking()
                    .Where(m => m.ProjectId == projectid && m.IncommingInvoices.Count == 0)
                    .Include(m => m.ContractActivity).ThenInclude(m => m.Activity).ThenInclude(m => m.Group)
                    .Include(m => m.ContractActivity).ThenInclude(m => m.ContractAdditionalOrder)
                    .Include(m => m.Company);
            }
            else
            {
                entities = _uow.Contracts.GetNoTracking()
                    .Where(m =>
                        m.ProjectId == projectid &&
                        m.ContractActivity.Any(s => s.ActivityId == activityid) &&
                        m.IncommingInvoices.Count(l => l.IncommingInvoiceDetail.Any(i => i.ContractAct.ActivityId == activityid)) == 0)
                    .Include(m => m.ContractActivity).ThenInclude(m => m.Activity).ThenInclude(m => m.Group)
                    .Include(m => m.ContractActivity).ThenInclude(m => m.ContractAdditionalOrder)
                    .Include(m => m.Company);
            }

            foreach (var e in entities)
            {
                var bo = new ContractBO();
                var err = ContractTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public decimal GetContractActivityPrice(int contractactid)
        {
            var ca = _uow.ContractActivities.GetNoTracking()
                .Where(m => m.Id == contractactid)
                .Include(m => m.ContractAdditionalOrder)
                .FirstOrDefault();
            if (ca == null) return 0m;
            return (ca.Price ?? 0m) + ca.ContractAdditionalOrder.Sum(o => o.Price);
        }

        /// <summary>
        /// Zoekt het lot (ContractActivity) voor deze activiteit op het contract; bestaat het nog
        /// niet, dan wordt het aangemaakt (zonder basisprijs). Zo kan een bijbestelling ook op een
        /// lot dat nog niet in het contract zat. Geeft 0 terug bij een ongeldig contract/activiteit.
        /// </summary>
        public int GetOrCreateContractActivity(int contractId, int activityId)
        {
            if (contractId <= 0 || activityId <= 0) return 0;
            if (_uow.Contracts.GetById(contractId) == null) return 0;
            if (_uow.Activities.GetById(activityId) == null) return 0;

            var existing = _uow.ContractActivities.GetNoTracking()
                .FirstOrDefault(m => m.ContractId == contractId && m.ActivityId == activityId);
            if (existing != null) return existing.Id;

            var entity = _uow.ContractActivities.GetNew();
            entity.ContractId = contractId;
            entity.ActivityId = activityId;
            entity.Price = null;
            _uow.SaveChanges();
            return entity.Id;
        }

        // Verzekeringsactiviteit in de activiteitencatalogus (lot "Verzekeringen").
        private const int InsuranceActivityId = 142;

        /// <summary>
        /// Maakt een verse ContractActivity (activiteit 142 "Verzekeringen") aan om een nieuwe
        /// verzekering op te hangen. Het contract met de makelaar wordt hergebruikt als het bestaat,
        /// anders aangemaakt. Elke verzekering krijgt een eigen ContractActivity (1-op-1, unieke
        /// constraint op Insurances.ContractActivityId). Geeft 0 bij een ongeldig project/makelaar.
        /// </summary>
        public int CreateInsuranceContractActivity(int projectId, int brokerCompanyId)
        {
            if (projectId <= 0 || brokerCompanyId <= 0) return 0;
            if (_uow.Projects.GetById(projectId) == null) return 0;
            if (_uow.CompanyInfo.GetById(brokerCompanyId) == null) return 0;

            var contract = _uow.Contracts.GetNormal()
                .FirstOrDefault(c => c.ProjectId == projectId && c.CompanyId == brokerCompanyId);
            if (contract == null)
            {
                contract = _uow.Contracts.GetNew();
                contract.ProjectId = projectId;
                contract.CompanyId = brokerCompanyId;
                contract.GuaranteeType = (int)ContractGuaranteeType.NoGuarantee;
                _uow.SaveChanges();
            }

            var activity = _uow.ContractActivities.GetNew();
            activity.ContractId = contract.Id;
            activity.ActivityId = InsuranceActivityId;
            activity.Price = null;
            _uow.SaveChanges();
            return activity.Id;
        }

        public Response AddContractAdditionalOrder(int contractActivityId, string description, decimal price)
        {
            var response = new Response();
            if (contractActivityId <= 0) { response.AddError("Geen geldig lot geselecteerd."); return response; }
            if (_uow.ContractActivities.GetById(contractActivityId) == null) { response.AddError("Lot niet gevonden."); return response; }

            var entity = _uow.ContractAdditionalOrders.GetNew();
            entity.ContractActivityId = contractActivityId;
            entity.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            entity.Price = price;
            entity.CreatedAt = DateTime.UtcNow;

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Bijbestelling toegevoegd", "Bijbestelling niet toegevoegd");
            return response;
        }

        public Response UpdateContractAdditionalOrder(int id, string description, decimal price)
        {
            var response = new Response();
            var entity = _uow.ContractAdditionalOrders.GetById(id);
            if (entity == null) { response.AddError("Bijbestelling niet gevonden."); return response; }

            entity.Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim();
            entity.Price = price;

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Bijbestelling bijgewerkt", "Bijbestelling niet bijgewerkt");
            return response;
        }

        public Response DeleteContractAdditionalOrder(int id)
        {
            var response = new Response();
            var entity = _uow.ContractAdditionalOrders.GetById(id);
            if (entity == null) { response.AddError("Bijbestelling niet gevonden."); return response; }

            _uow.ContractAdditionalOrders.DeleteObject(entity);
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Bijbestelling verwijderd", "Bijbestelling niet verwijderd");
            return response;
        }

        public GetResponse<ContractActivityBO> GetProjectContractActivitiesByActivityId(int projectid, int activityid)
        {
            var response = new GetResponse<ContractActivityBO>();
            var entities = _uow.ContractActivities.GetNormal()
                .Where(m => m.Contract.ProjectId == projectid && m.ActivityId == activityid)
                .Include(m => m.Activity).ThenInclude(m => m.Group)
                .Include(m => m.ContractAdditionalOrder)
                .Include(m => m.Insurances).ThenInclude(m => m.InsuranceCompany);

            foreach (var e in entities)
            {
                var bo = new ContractActivityBO();
                var err = ContractActivityTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        // Budget
        public GetResponse<BudgetActivityBO> GetProjectBudget(int projectid)
        {
            var response = new GetResponse<BudgetActivityBO>();
            var entities = _uow.Budgets.GetNoTracking()
                .Where(m => m.ProjectId == projectid)
                .Include(m => m.Activity).ThenInclude(m => m.Group);

            foreach (var e in entities)
            {
                var bo = new BudgetActivityBO();
                var err = BudgetTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public Response InsertUpdateProjectBudgetActivity(BudgetActivityBO budgetBo)
        {
            var response = new Response();
            if (budgetBo.ProjectId == 0) response.AddError("Project is niet geselecteerd");
            if (budgetBo.Activity.ID == 0) response.AddError("Er is geen activiteit geselecteerd");
            if (!response.Success) return response;

            ProjectBudget entity = budgetBo.Id == 0
                ? _uow.Budgets.GetNew()
                : _uow.Budgets.GetById(budgetBo.Id);

            if (entity != null)
            {
                var err = BudgetTranslator.TranslateBOToEntity(entity, budgetBo, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("BudgetActivity not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Budget-activiteit opgeslagen", "Budget-activiteit niet opgeslagen");
            return response;
        }

        public Response InsertUpdateProjectBudgetActivities(List<BudgetActivityBO> budgetActivities, int projectid)
        {
            var response = new Response();

            foreach (var ba in budgetActivities)
            {
                if (ba.ProjectId == 0) response.AddError("Project is niet geselecteerd");
                if (ba.Activity.ID == 0) response.AddError("Er is geen activiteit geselecteerd");
                if (!response.Success) return response;

                ProjectBudget entity = ba.Id == 0 ? _uow.Budgets.GetNew() : _uow.Budgets.GetById(ba.Id);
                if (entity != null)
                {
                    var err = BudgetTranslator.TranslateBOToEntity(entity, ba, _uow);
                    if (err != ErrorCode.Success) response.AddError(err.ToString());
                }
                else response.AddError("BudgetActivity not found");

                var savedInner = _uow.SaveChanges();
                response.AddSaveChangesResult(savedInner, "Budget-activiteit opgeslagen", "Budget-activiteit niet opgeslagen");
            }

            // oude loten verwijderen die niet meer in de lijst zitten
            var existing = _uow.Budgets.GetNoTracking().Where(m => m.ProjectId == projectid).ToList();
            var toDelete = existing.Where(x => !budgetActivities.Any(f => f.Id == x.Id) && !budgetActivities.Any(f => f.Id == 0)).ToList();
            foreach (var x in toDelete) _uow.Budgets.DeleteObject(x.Id);

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Verwijderingen doorgevoerd", "Geen verwijderingen doorgevoerd");
            return response;
        }

        // ChangeOrders
        public GetResponse<ChangeOrderBO> GetProjectChangeOrders(int projectid)
        {
            var response = new GetResponse<ChangeOrderBO>();
            var entities = _uow.ChangeOrders.GetNoTracking()
                .Where(m => m.ProjectId == projectid)
                .Include(m => m.ClientAccount)
                .Include(m => m.ContractActivity)
                    .ThenInclude(m => m.Contract)
                    .ThenInclude(m => m.Company)
                .Include(m => m.ChangeOrderDetail);

            foreach (var e in entities)
            {
                var bo = new ChangeOrderBO();
                var err = ChangeOrderTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ChangeOrderBO> GetClientChangeOrders(int number, int clientaccountid)
        {
            var response = new GetResponse<ChangeOrderBO>();


            IQueryable<ChangeOrder> query = _uow.ChangeOrders.GetNoTracking()
                .Where(m => m.ClientAccountId == clientaccountid)
                .Include(m => m.ClientAccount)
                .Include(m => m.ContractActivity).ThenInclude(m => m.Contract)
                .Include(m => m.ChangeOrderDetail);

            // eerst ordenen...
            query = query.OrderByDescending(m => m.Date);

            // ...dan enkel Take toepassen als number > 0
            if (number > 0)
                query = query.Take(number);

            var entities = query.ToList();

            foreach (var e in entities)
            {
                var bo = new ChangeOrderBO();
                var err = ChangeOrderTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<ChangeOrderBO> GetChangeOrder(int changeorderid)
        {
            var response = new GetResponse<ChangeOrderBO>();
            var e = _uow.ChangeOrders.GetNormal()
                .Where(m => m.Id == changeorderid)
                .Include(m => m.ClientAccount)
                .Include(m => m.ContractActivity).ThenInclude(m => m.Contract)
                .Include(m => m.ChangeOrderDetail)
                .FirstOrDefault();

            var bo = new ChangeOrderBO();
            var err = ChangeOrderTranslator.TranslateEntityToBO(e, bo);
            if (err == ErrorCode.Success) response.AddValue(bo);
            else response.AddError(err.ToString());
            return response;
        }

        public Response InsertUpdateProjectChangeOrder(ChangeOrderBO changeorder)
        {
            var response = new Response();
            if (changeorder.ClientAccountID == 0) response.AddError("ClientAccount is niet geselecteerd");
            if (changeorder.ContractActivityID == 0) response.AddError("Er is geen activiteit geselecteerd");
            if (!response.Success) return response;

            ChangeOrder entity = changeorder.Id == 0
                ? _uow.ChangeOrders.GetNew()
                : _uow.ChangeOrders.GetNormal()
                .Where(m => m.Id == changeorder.Id)
                .Include(m => m.ChangeOrderDetail)
                .FirstOrDefault();

            if (entity != null)
            {
                var err = ChangeOrderTranslator.TranslateBOToEntity(entity, changeorder, _uow);
                if (err != ErrorCode.Success) response.AddError(err.ToString());
            }
            else response.AddError("Change Order not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Meerwerk opgeslagen", "Meerwerk niet opgeslagen");
            return response;
        }

        public Response DeleteChangeOrders(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids) _uow.ChangeOrders.DeleteObject(id);
            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        public Response UpdateProjectChangeOrderInvoicable(int COid, bool invoicable)
        {
            var response = new Response();
            if (COid <= 0) response.AddError("COid is verplicht");
            if (!response.Success) return response;

            var details = _uow.ChangeOrderDetails.GetNormal().Where(m => m.ChangeOrderId == COid);
            foreach (var d in details) d.Invoicable = invoicable;

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Invoicable vlag(-gen) aangepast", "Niets aangepast");
            return response;
        }

        public Response UpdateProjectChangeOrderDetailInvoicable(int CODetailid, bool invoicable)
        {
            var response = new Response();
            if (CODetailid <= 0) response.AddError("CODetailid is verplicht");
            if (!response.Success) return response;

            var entity = _uow.ChangeOrderDetails.GetById(CODetailid);
            if (entity != null) entity.Invoicable = invoicable;
            else response.AddError("ChangeOrderDetail not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Detail invoicable aangepast", "Detail niet aangepast");
            return response;
        }

        public Response SetChangeOrderDetailInvoiced(int codid)
        {
            var response = new Response();
            if (codid == 0) response.AddError("Geen OrderDetail ingegeven");
            if (!response.Success) return response;

            var e = _uow.ChangeOrderDetails.GetById(codid);
            if (e != null) e.Invoiced = true;
            else response.AddError("Change Order not found");

            var saved = _uow.SaveChanges();
            response.AddSaveChangesResult(saved, "Detail gemarkeerd als gefactureerd", "Detail niet aangepast");
            return response;
        }


        // Incomming Invoices
        public GetResponse<IncommingInvoiceBO> GetIncommingInvoice(int invoiceid)
        {
            var response = new GetResponse<IncommingInvoiceBO>();

            var entity = _uow.IncommingInvoices.GetNoTracking()
                .Where(m => m.Id == invoiceid)
                .Include(m => m.Company)
                .Include(m => m.Project)
                .Include(m => m.IncommingInvoiceDetail)
                    .ThenInclude(d => d.Act)
                        .ThenInclude(a => a.Group)
                .Include(m => m.IncommingInvoiceDetail)
                    .ThenInclude(d => d.ContractAct)
                        .ThenInclude(ca => ca.Activity)
                            .ThenInclude(a => a.Group)
                .Include(m => m.IncommingInvoiceDetail)
                    .ThenInclude(d => d.ChangeOrder)
                        .ThenInclude(co => co.ChangeOrderDetail)
                .Include(m => m.Contract)
                    .ThenInclude(c => c.Company)
                .Include(m => m.Inhoudingen).ThenInclude(i => i.Afhandelingen)
                .SingleOrDefault();

            var bo = new IncommingInvoiceBO();
            var err = IncommingInvoiceTranslator.TranslateEntityToBO(entity, bo);
            if (err == ErrorCode.Success) response.AddValue(bo);
            else response.AddError(err.ToString());

            return response;
        }
        public GetResponse<IncommingInvoiceBO> GetProjectIncommingInvoicesByCompany(int projectid, int companyid)
        {
            var response = new GetResponse<IncommingInvoiceBO>();

            var entities = _uow.IncommingInvoices.GetNoTracking()
                .Where(m => m.ProjectId == projectid &&
                    ((m.CompanyId.HasValue && m.CompanyId.Value == companyid) ||
                     (m.ContractId.HasValue && m.Contract.CompanyId == companyid)))
                .Include(m => m.Company)
                .Include(m => m.Project)
                .Include(m => m.Contract)
                    .ThenInclude(c => c.Company);

            foreach (var entity in entities)
            {
                var bo = new IncommingInvoiceBO();
                var err = IncommingInvoiceTranslator.TranslateEntityToBO(entity, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }

            return response;
        }

        public Response InsertUpdateProjectIncommingInvoice(IncommingInvoiceBO invoice)
        {
            var response = new Response();
            if (invoice.ContractID == 0 && invoice.CompanyId == 0)
                response.AddError("De leverancier is niet geselecteerd");
            if (!response.Success) return response;

            IncommingInvoices entity;
            if (invoice.Id == 0)
            {
                entity = _uow.IncommingInvoices.GetNew();
            }
            else
            {
                entity = _uow.IncommingInvoices.GetNormal()
                    .Where(m => m.Id == invoice.Id)
                    .Include(m => m.IncommingInvoiceDetail)
                    .Include(m => m.Inhoudingen).ThenInclude(i => i.Afhandelingen)
                    .SingleOrDefault();
            }

            if (entity is null)
            {
                response.AddError("Incomming Invoice not found");
                return response;
            }

            var err = IncommingInvoiceTranslator.TranslateBOToEntity(entity, invoice, _uow);
            if (err != ErrorCode.Success) response.AddError(err.ToString());

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Inkomende factuur opgeslagen", "Inkomende factuur niet opgeslagen");
            return response;
        }

        public GetResponse<IncommingInvoiceActivityBO> GetProjectIncommingInvoicesForRecalculation(int projectid)
        {
            var response = new GetResponse<IncommingInvoiceActivityBO>();

            var entities = _uow.IncommingInvoiceDetails.GetNoTracking()
                .Where(m => m.IncommingInvoice.ProjectId == projectid)
                .Include(m => m.IncommingInvoice).ThenInclude(i => i.Contract).ThenInclude(c => c.Company)
                .Include(m => m.IncommingInvoice).ThenInclude(i => i.Company)
                .Include(m => m.ContractAct).ThenInclude(ca => ca.Contract).ThenInclude(c => c.Company)
                .Include(m => m.ContractAct).ThenInclude(ca => ca.Activity).ThenInclude(a => a.Group)
                .Include(m => m.Act).ThenInclude(a => a.Group)
                .Include(m => m.ChangeOrder);

            foreach (var e in entities)
            {
                var bo = new IncommingInvoiceActivityBO();
                var err = IncommingInvoiceActivityTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<IncommingInvoiceActivityBO> GetProjectIncommingInvoicesByActivity(int projectid, int activityid)
        {
            var response = new GetResponse<IncommingInvoiceActivityBO>();

            var entities = _uow.IncommingInvoiceDetails.GetNoTracking()
                .Where(m =>
                    (m.ActId == activityid && m.IncommingInvoice.ProjectId == projectid) ||
                    (m.ContractAct.ActivityId == activityid && m.IncommingInvoice.ProjectId == projectid))
                .Include(m => m.ContractAct).ThenInclude(ca => ca.Contract).ThenInclude(c => c.Company)
                .Include(m => m.ContractAct).ThenInclude(ca => ca.Activity).ThenInclude(a => a.Group)
                .Include(m => m.Act).ThenInclude(a => a.Group)
                .Include(m => m.IncommingInvoice).ThenInclude(i => i.Company);

            foreach (var e in entities)
            {
                var bo = new IncommingInvoiceActivityBO();
                var err = IncommingInvoiceActivityTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public GetResponse<IncommingInvoiceActivityBO> GetProjectIncommingInvoicesByGroup(int projectid, int groupid)
        {
            var response = new GetResponse<IncommingInvoiceActivityBO>();

            var entities = _uow.IncommingInvoiceDetails.GetNoTracking()
                .Where(m =>
                    (m.Act.GroupId == groupid && m.IncommingInvoice.ProjectId == projectid) ||
                    (m.ContractAct.Activity.GroupId == groupid && m.IncommingInvoice.ProjectId == projectid))
                .Include(m => m.ContractAct).ThenInclude(ca => ca.Contract).ThenInclude(c => c.Company)
                .Include(m => m.ContractAct).ThenInclude(ca => ca.Activity).ThenInclude(a => a.Group)
                .Include(m => m.Act).ThenInclude(a => a.Group)
                .Include(m => m.IncommingInvoice).ThenInclude(i => i.Company);

            foreach (var e in entities)
            {
                var bo = new IncommingInvoiceActivityBO();
                var err = IncommingInvoiceActivityTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }

        public Response DeleteIncommingInvoices(List<int> ids)
        {
            var response = new Response();
            foreach (var id in ids)
                _uow.IncommingInvoices.DeleteObject(id);

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Record(s) verwijderd", "Geen records verwijderd");
            return response;
        }

        // Insurances
        public GetResponse<InsuranceBO> GetProjectInsurances(int projectid)
        {
            var response = new GetResponse<InsuranceBO>();

            var entities = _uow.Insurances.GetNoTracking()
                .Where(m => m.ProjectId == projectid || (m.ContractActivity != null && m.ContractActivity.Contract.ProjectId == projectid))
                .Include(m => m.ContractActivity)
                .ThenInclude(m => m.Contract)
                .ThenInclude(m => m.Company)
                .Include(m => m.InsuranceCompany);

            foreach (var e in entities)
            {
                var bo = new InsuranceBO();
                var err = InsuranceTranslator.TranslateEntityToBO(e, bo);
                if (err == ErrorCode.Success) response.AddValue(bo);
                else response.AddError(err.ToString());
            }
            return response;
        }


        // HELPERS

        public string GenerateSlug(string phrase)
        {
            string str = RemoveAccent(phrase).ToLower();
            str = Regex.Replace(str, @"[^a-z0-9\s-]", "");
            str = Regex.Replace(str, @"\s+", " ").Trim();
            str = str.Substring(0, str.Length <= 45 ? str.Length : 45).Trim(); // <- toewijzen!
            str = Regex.Replace(str, @"\s", "-");
            return str;
        }

        public string RemoveAccent(string txt)
        {
            var bytes = Encoding.GetEncoding("Cyrillic").GetBytes(txt);
            return Encoding.ASCII.GetString(bytes);
        }

        public DateOnly AddWorkDays(DateOnly date, int workingDays, Array BWDS, Array VDS)
            => new Planning.WerkKalender(VDS.Cast<DateOnly>(), BWDS.Cast<DateOnly>()).Voeg(date, workingDays);

        public int BusinessDaysUntil(DateOnly start, DateOnly end, Array VDS)
            => new Planning.WerkKalender(VDS.Cast<DateOnly>()).Tel(start, end);

        public Response Copyids()
        {
            var response = new Response();

            var details = _uow.InvoiceDetails.GetNormal(); // tracking
            foreach (var det in details)
            {
                var cv = _uow.UnitConstructionValues.GetNoTracking()
                    .FirstOrDefault(m => m.UnitId == det.UnitId &&
                                         m.PaymentGroupId == det.PaymentStage.GroupId);
                if (cv is not null)
                    det.ConstructionValueId = cv.Id;
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "IDs gekopieerd", "IDs niet gekopieerd");
            return response;
        }

        // ── Coordinatieproject: contract schijven ─────────────────────────────

        public GetResponse<ProjectContractSliceBO> GetContractSlices(int projectId)
        {
            var response = new GetResponse<ProjectContractSliceBO>();
            var slices = _uow.ProjectContractSlices.GetNoTracking()
                .Include(s => s.Invoice)
                .Where(s => s.ProjectId == projectId)
                .OrderBy(s => s.SortOrder)
                .ThenBy(s => s.Id)
                .ToList();

            foreach (var s in slices)
            {
                response.AddValue(new ProjectContractSliceBO
                {
                    Id = s.Id,
                    ProjectId = s.ProjectId,
                    Description = s.Description,
                    Percentage = s.Percentage,
                    SortOrder = s.SortOrder,
                    // Een koppeling naar een factuur die niet meer bestaat (verwijderd vóór InvoiceCommandService.DeleteAsync
                    // de koppelingen losmaakte) telt niet: de schijf is dan gewoon weer te factureren.
                    InvoiceId = s.Invoice != null ? s.InvoiceId : null,
                    InvoicePublicId = s.Invoice?.PublicId
                });
            }
            return response;
        }

        public Response SaveContractSlices(int projectId, List<ProjectContractSliceBO> slices)
        {
            var response = new Response();

            var existing = _uow.ProjectContractSlices.GetNormal()
                .Where(s => s.ProjectId == projectId)
                .ToList();

            var incomingIds = slices.Where(s => s.Id > 0).Select(s => s.Id).ToHashSet();

            // Verwijder schijven die niet langer in de lijst staan — behalve gefactureerde: die hangen aan
            // een factuur en horen nooit stilletjes te verdwijnen omdat een formulier ze niet meepost.
            foreach (var e in existing.Where(e => !incomingIds.Contains(e.Id) && e.InvoiceId == null))
                _uow.ProjectContractSlices.DeleteObject(e);

            int order = 0;
            foreach (var bo in slices)
            {
                if (bo.Id > 0)
                {
                    // Update bestaande schijf – Progress blijft behouden
                    var entity = existing.FirstOrDefault(e => e.Id == bo.Id);
                    if (entity != null)
                    {
                        entity.Description = bo.Description;
                        entity.Percentage  = bo.Percentage;
                        entity.SortOrder   = order;
                    }
                }
                else
                {
                    // Nieuwe schijf
                    _uow.ProjectContractSlices.Add(new ProjectContractSlice
                    {
                        ProjectId   = projectId,
                        Description = bo.Description,
                        Percentage  = bo.Percentage,
                        SortOrder   = order
                        
                    });
                }
                order++;
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Schijven opgeslagen", "Schijven niet opgeslagen");
            return response;
        }

        // ── Coordinatieproject: uurtarieven regie ─────────────────────────────

        public GetResponse<ProjectHourlyRateBO> GetProjectHourlyRates(int projectId)
        {
            var response = new GetResponse<ProjectHourlyRateBO>();
            var rates = _uow.ProjectHourlyRates.GetNoTracking()
                .Where(r => r.ProjectId == projectId)
                .Include(r => r.User)
                .ToList();

            foreach (var r in rates)
            {
                response.AddValue(new ProjectHourlyRateBO
                {
                    Id = r.Id,
                    ProjectId = r.ProjectId,
                    UserId = r.UserId,
                    UserFullName = r.User != null ? $"{r.User.Voornaam} {r.User.Familienaam}".Trim() : r.UserId,
                    HourlyRate = r.HourlyRate
                });
            }
            return response;
        }

        public Response SaveProjectHourlyRates(int projectId, List<ProjectHourlyRateBO> rates)
        {
            var response = new Response();

            // Verwijder bestaande tarieven voor dit project
            var existing = _uow.ProjectHourlyRates.GetNormal()
                .Where(r => r.ProjectId == projectId)
                .ToList();
            foreach (var e in existing)
                _uow.ProjectHourlyRates.DeleteObject(e);

            // Voeg nieuwe tarieven toe
            foreach (var bo in rates.Where(r => !string.IsNullOrWhiteSpace(r.UserId)))
            {
                var entity = new ProjectHourlyRate
                {
                    ProjectId = projectId,
                    UserId = bo.UserId,
                    HourlyRate = bo.HourlyRate
                };
                _uow.ProjectHourlyRates.Add(entity);
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Uurtarieven opgeslagen", "Uurtarieven niet opgeslagen");
            return response;
        }

        // ── Website-inhoud per project ─────────────────────────────────────────

        public GetResponse<ProjectWebsiteDto> GetProjectWebsite(int projectId)
        {
            var response = new GetResponse<ProjectWebsiteDto>();
            var web = _uow.ProjectWebsites.GetNoTracking().FirstOrDefault(w => w.ProjectId == projectId);
            var dto = new ProjectWebsiteDto
            {
                ProjectId = projectId,
                Location = web?.Location,
                Title = web?.Title,
                Subtitle = web?.Subtitle,
                IntroText = web?.IntroText,
                AerialImageName = web?.AerialImageName,
                HomesTitle = web?.HomesTitle,
                HomesIntro = web?.HomesIntro,
                ShowBrochure = web?.ShowBrochure ?? false,
                StoryTitle = web?.StoryTitle,
                StoryText = web?.StoryText,
                ArchEyebrow = web?.ArchEyebrow,
                ArchTitle = web?.ArchTitle,
                ArchText = web?.ArchText,
                ComfortTitle = web?.ComfortTitle,
                ComfortSubtitle = web?.ComfortSubtitle,
                BuyTitle = web?.BuyTitle,
                ContactTitle = web?.ContactTitle,
                ContactText = web?.ContactText,
                LocationTitle = web?.LocationTitle,
                LocationText = web?.LocationText,
                LocationMunicipality = web?.LocationMunicipality,
                LocationLat = web?.LocationLat?.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture),
                LocationLng = web?.LocationLng?.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture),
                PromoActive = web?.PromoActive ?? false,
                PromoFrom = web?.PromoFrom is DateTime pf ? DateOnly.FromDateTime(pf) : null,
                PromoUntil = web?.PromoUntil is DateTime pu ? DateOnly.FromDateTime(pu) : null,
                PromoTone = NormalizePromoTone(web?.PromoTone),
                PromoTilt = web?.PromoTilt ?? true,
                PromoValue = web?.PromoValue,
                PromoShort = web?.PromoShort,
                PromoTitle = web?.PromoTitle,
                PromoSubtitle = web?.PromoSubtitle,
                PromoInfoTitle = web?.PromoInfoTitle,
                PromoInfoText = web?.PromoInfoText,
                PromoInfoLinkText = web?.PromoInfoLinkText,
                PromoPriceNote = web?.PromoPriceNote,
                PromoExplainTitle = web?.PromoExplainTitle,
                PromoExplainText = web?.PromoExplainText,
                PromoExplainNote = web?.PromoExplainNote,
                PromoExplainCta = web?.PromoExplainCta,
                Present = true
            };
            var promoPlaces = ParsePromoPlaces(web?.PromoPlacesJson);
            dto.PromoListSeal = promoPlaces.ListSeal;
            dto.PromoListText = promoPlaces.ListText;
            dto.PromoDetailSeal = promoPlaces.DetailSeal;
            dto.PromoDetailRibbon = promoPlaces.DetailRibbon;
            dto.PromoDetailPriceList = promoPlaces.DetailPriceList;
            dto.PromoConditions = _uow.ProjectWebsitePromoConditions.GetNoTracking()
                .Where(c => c.ProjectId == projectId).OrderBy(c => c.SortOrder).ThenBy(c => c.Id)
                .Select(c => new ProjectWebsitePromoConditionDto { Title = c.Title, Text = c.Text }).ToList();
            dto.LotShapes = _uow.ProjectWebsiteLots.GetNoTracking()
                .Where(l => l.ProjectId == projectId)
                .OrderBy(l => l.UnitId)
                .Select(l => new ProjectWebsiteLotDto { UnitId = l.UnitId, Polygon = l.Polygon, LabelX = l.LabelX, LabelY = l.LabelY })
                .ToList();
            dto.StoryItems = _uow.ProjectWebsiteStoryItems.GetNoTracking()
                .Where(i => i.ProjectId == projectId).OrderBy(i => i.SortOrder).ThenBy(i => i.Id)
                .Select(i => new ProjectWebsiteStoryItemDto { ImageName = i.ImageName, Text = i.Text }).ToList();
            dto.Quotes = _uow.ProjectWebsiteQuotes.GetNoTracking()
                .Where(q => q.ProjectId == projectId).OrderBy(q => q.SortOrder).ThenBy(q => q.Id)
                .Select(q => new ProjectWebsiteQuoteDto { Text = q.Text, Person = q.Person }).ToList();
            dto.Details = _uow.ProjectWebsiteDetails.GetNoTracking()
                .Where(d => d.ProjectId == projectId).OrderBy(d => d.SortOrder).ThenBy(d => d.Id)
                .Select(d => new ProjectWebsiteDetailDto { ImageName = d.ImageName, Title = d.Title, Text = d.Text }).ToList();
            dto.ComfortItems = _uow.ProjectWebsiteComfortItems.GetNoTracking()
                .Where(c => c.ProjectId == projectId).OrderBy(c => c.SortOrder).ThenBy(c => c.Id)
                .Select(c => new ProjectWebsiteComfortItemDto { Title = c.Title, Text = c.Text }).ToList();
            dto.FaqItems = _uow.ProjectWebsiteFaqs.GetNoTracking()
                .Where(f => f.ProjectId == projectId).OrderBy(f => f.SortOrder).ThenBy(f => f.Id)
                .Select(f => new ProjectWebsiteFaqItemDto { Question = f.Question, Answer = f.Answer }).ToList();
            var hasFaq = dto.FaqItems.Count > 0;
            dto.GuideItems = _uow.ProjectWebsiteGuideItems.GetNoTracking().Where(g => g.ProjectId == projectId).OrderBy(g => g.SortOrder).ThenBy(g => g.Id)
                .Select(g => new ProjectWebsiteGuideItemDto { Title = g.Title, Text = g.Text }).ToList();
            dto.Pois = _uow.ProjectWebsitePois.GetNoTracking().Where(o => o.ProjectId == projectId).OrderBy(o => o.SortOrder).ThenBy(o => o.Id).ToList()
                .Select(o => new ProjectWebsitePoiDto { Category = o.Category, Name = o.Name, Lat = o.Lat.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture), Lng = o.Lng.ToString("0.######", System.Globalization.CultureInfo.InvariantCulture), Distance = o.Distance, Time = o.TimeText }).ToList();
            dto.TravelTimes = _uow.ProjectWebsiteTravels.GetNoTracking().Where(t => t.ProjectId == projectId).OrderBy(t => t.SortOrder).ThenBy(t => t.Id)
                .Select(t => new ProjectWebsiteTravelDto { Place = t.Place, Duration = t.Duration }).ToList();
            var hasLocation = !string.IsNullOrWhiteSpace(dto.LocationTitle) || !string.IsNullOrWhiteSpace(dto.LocationText) || dto.GuideItems.Count > 0 || dto.Pois.Count > 0 || dto.TravelTimes.Count > 0 || !string.IsNullOrWhiteSpace(dto.LocationLat);
            dto.BuySteps = _uow.ProjectWebsiteBuySteps.GetNoTracking()
                .Where(b => b.ProjectId == projectId).OrderBy(b => b.SortOrder).ThenBy(b => b.Id)
                .Select(b => new ProjectWebsiteBuyStepDto { Title = b.Title, Text = b.Text }).ToList();
            // Nog niets bewaard: het formulier toont de standaardtitel en -stappen, zodat ze meteen aanpasbaar zijn
            if (dto.BuySteps.Count == 0 && string.IsNullOrWhiteSpace(dto.BuyTitle))
            {
                dto.BuyTitle = DefaultBuyTitle;
                dto.BuySteps = DefaultBuySteps.Select(x => new ProjectWebsiteBuyStepDto { Title = x.Title, Text = x.Text }).ToList();
            }
            var hasComfort = !string.IsNullOrWhiteSpace(dto.ComfortTitle) || !string.IsNullOrWhiteSpace(dto.ComfortSubtitle) || dto.ComfortItems.Count > 0;
            var hasStory = !string.IsNullOrWhiteSpace(dto.StoryTitle) || !string.IsNullOrWhiteSpace(dto.StoryText) || dto.StoryItems.Count > 0;
            var hasArch = !string.IsNullOrWhiteSpace(dto.ArchTitle) || !string.IsNullOrWhiteSpace(dto.ArchText) || dto.Quotes.Count > 0 || dto.Details.Count > 0;
            dto.Blocks = NormalizeBlocks(web?.BlocksJson, hasStory, hasArch, hasComfort, hasFaq, hasLocation);
            dto.Kpis = _uow.ProjectWebsiteKpis.GetNoTracking()
                .Where(k => k.ProjectId == projectId)
                .OrderBy(k => k.SortOrder).ThenBy(k => k.Id)
                .Select(k => new ProjectWebsiteKpiDto { Id = k.Id, Title = k.Title, Text = k.Text })
                .ToList();
            response.AddValue(dto);
            return response;
        }

        // ── BCO-website per project (bouwenconstructie.be) ─────────────────────

        public GetResponse<ProjectBcoWebsiteDto> GetProjectBcoWebsite(int projectId)
        {
            var response = new GetResponse<ProjectBcoWebsiteDto>();
            // Enkel de eigen kolommen ophalen: zo wordt het gekoppelde Project (en zijn auto-includes) niet mee geladen.
            var w = _uow.ProjectBcoWebsites.GetNoTracking().Where(x => x.ProjectId == projectId)
                .Select(x => new ProjectBcoWebsite
                {
                    ProjectId = x.ProjectId, BcoType = x.BcoType, Omvang = x.Omvang, KorteZin = x.KorteZin,
                    SeoTitle = x.SeoTitle, SeoDescription = x.SeoDescription, Fase = x.Fase, StartWerken = x.StartWerken,
                    Opdracht = x.Opdracht, VerhaalTitel = x.VerhaalTitel, VerhaalTekst = x.VerhaalTekst, BcoTekst = x.BcoTekst,
                    VerkoopLink = x.VerkoopLink, HomeVolgorde = x.HomeVolgorde, UitgelichteFoto = x.UitgelichteFoto, UpdatedOn = x.UpdatedOn
                }).FirstOrDefault();
            var dto = new ProjectBcoWebsiteDto
            {
                ProjectId = projectId,
                BcoType = w?.BcoType, Omvang = w?.Omvang, KorteZin = w?.KorteZin, SeoTitle = w?.SeoTitle, SeoDescription = w?.SeoDescription,
                Fase = w?.Fase, StartWerken = w?.StartWerken is DateTime sd ? DateOnly.FromDateTime(sd) : null,
                Opdracht = w?.Opdracht, VerhaalTitel = w?.VerhaalTitel, VerhaalTekst = w?.VerhaalTekst, BcoTekst = w?.BcoTekst,
                VerkoopLink = w?.VerkoopLink, HomeVolgorde = w?.HomeVolgorde, UitgelichteFoto = w?.UitgelichteFoto
            };
            dto.Verloop = _uow.ProjectBcoVerlopen.GetNoTracking().Where(v => v.ProjectId == projectId).OrderBy(v => v.Fase)
                .Select(v => new ProjectBcoVerloopDto { Fase = v.Fase, Periode = v.Periode, Tekst = v.Tekst, Foto1 = v.Foto1, Foto2 = v.Foto2 }).ToList();
            dto.Fotos = _uow.ProjectPictures.GetNoTracking().Where(p => p.ProjectId == projectId && p.IsPublic && p.MediaType == 0)
                .OrderBy(p => p.SortOrder).ThenBy(p => p.Id).Select(p => p.Name).ToList();
            response.AddValue(dto);
            return response;
        }

        public Response SaveProjectBcoWebsite(int projectId, ProjectBcoWebsiteDto bco)
        {
            var response = new Response();
            if (bco == null) return response;
            string Clean(string v, int max) { v = v?.Trim(); if (string.IsNullOrEmpty(v)) return null; return v.Length > max ? v.Substring(0, max) : v; }
            string Long(string v) => string.IsNullOrWhiteSpace(v) ? null : v.Trim();

            var w = _uow.ProjectBcoWebsites.GetNormal().FirstOrDefault(x => x.ProjectId == projectId);
            if (w == null) { w = new ProjectBcoWebsite { ProjectId = projectId }; _uow.ProjectBcoWebsites.Add(w); }
            var type = (bco.BcoType ?? "").Trim().ToLowerInvariant();
            w.BcoType = type is "nieuwbouw" or "meergezins" or "verkaveling" or "verbouwing" ? type : null;
            w.Omvang = Clean(bco.Omvang, 100);
            w.KorteZin = Clean(bco.KorteZin, 200);
            w.SeoTitle = Clean(bco.SeoTitle, 120);
            w.SeoDescription = Clean(bco.SeoDescription, 300);
            w.Fase = bco.Fase is >= 1 and <= 6 ? (byte?)bco.Fase : null;
            w.StartWerken = bco.StartWerken?.ToDateTime(TimeOnly.MinValue);
            w.Opdracht = Long(bco.Opdracht);
            w.VerhaalTitel = Clean(bco.VerhaalTitel, 200);
            w.VerhaalTekst = Long(bco.VerhaalTekst);
            w.BcoTekst = Long(bco.BcoTekst);
            w.VerkoopLink = Clean(bco.VerkoopLink, 300);
            w.HomeVolgorde = bco.HomeVolgorde is > 0 ? bco.HomeVolgorde : null;
            w.UitgelichteFoto = Clean(bco.UitgelichteFoto, 260);
            w.UpdatedOn = DateTime.Now;

            var bestaand = _uow.ProjectBcoVerlopen.GetNormal().Where(v => v.ProjectId == projectId).ToList();
            foreach (var b in bestaand) _uow.ProjectBcoVerlopen.Remove(b);
            foreach (var v in (bco.Verloop ?? new List<ProjectBcoVerloopDto>()).Where(v => v.Fase is >= 1 and <= 6).GroupBy(v => v.Fase).Select(g => g.First()))
            {
                var periode = Clean(v.Periode, 100); var tekst = Long(v.Tekst); var f1 = Clean(v.Foto1, 260); var f2 = Clean(v.Foto2, 260);
                if (periode == null && tekst == null && f1 == null && f2 == null) continue;
                _uow.ProjectBcoVerlopen.Add(new ProjectBcoVerloop { ProjectId = projectId, Fase = (byte)v.Fase, Periode = periode, Tekst = tekst, Foto1 = f1, Foto2 = f2 });
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "BCO-website opgeslagen", "BCO-website niet opgeslagen");
            return response;
        }

        public Response SaveProjectWebsite(int projectId, ProjectWebsiteDto website)
        {
            var response = new Response();
            if (website == null) return response;

            string Clean(string v, int max)
            {
                v = v?.Trim();
                if (string.IsNullOrEmpty(v)) return null;
                return v.Length > max ? v.Substring(0, max) : v;
            }

            var web = _uow.ProjectWebsites.GetNormal().FirstOrDefault(w => w.ProjectId == projectId);
            if (web == null)
            {
                web = new ProjectWebsite { ProjectId = projectId };
                _uow.ProjectWebsites.Add(web);
            }
            web.Location = Clean(website.Location, 200);
            web.Title = Clean(website.Title, 200);
            web.Subtitle = Clean(website.Subtitle, 250);
            web.IntroText = string.IsNullOrWhiteSpace(website.IntroText) ? null : website.IntroText.Trim();
            web.AerialImageName = Clean(website.AerialImageName, 260);
            web.HomesTitle = Clean(website.HomesTitle, 200);
            web.HomesIntro = string.IsNullOrWhiteSpace(website.HomesIntro) ? null : website.HomesIntro.Trim();
            web.ShowBrochure = website.ShowBrochure;
            web.StoryTitle = Clean(website.StoryTitle, 250);
            web.StoryText = string.IsNullOrWhiteSpace(website.StoryText) ? null : website.StoryText.Trim();
            web.ArchEyebrow = Clean(website.ArchEyebrow, 200);
            web.ArchTitle = Clean(website.ArchTitle, 250);
            web.ArchText = string.IsNullOrWhiteSpace(website.ArchText) ? null : website.ArchText.Trim();
            web.ComfortTitle = Clean(website.ComfortTitle, 250);
            web.ComfortSubtitle = Clean(website.ComfortSubtitle, 600);
            web.BuyTitle = Clean(website.BuyTitle, 250);
            web.ContactTitle = Clean(website.ContactTitle, 250);
            web.ContactText = Clean(website.ContactText, 600);
            web.LocationTitle = Clean(website.LocationTitle, 250);
            web.LocationText = string.IsNullOrWhiteSpace(website.LocationText) ? null : website.LocationText.Trim();
            web.LocationMunicipality = Clean(website.LocationMunicipality, 120);
            web.LocationLat = ParseCoordinate(website.LocationLat, 90m);
            web.LocationLng = ParseCoordinate(website.LocationLng, 180m);
            web.PromoActive = website.PromoActive;
            web.PromoFrom = website.PromoFrom?.ToDateTime(TimeOnly.MinValue);
            web.PromoUntil = website.PromoUntil?.ToDateTime(TimeOnly.MinValue);
            web.PromoTone = NormalizePromoTone(website.PromoTone);
            web.PromoTilt = website.PromoTilt;
            web.PromoValue = Clean(website.PromoValue, 12);
            web.PromoShort = Clean(website.PromoShort, 30);
            web.PromoTitle = Clean(website.PromoTitle, 60);
            web.PromoSubtitle = Clean(website.PromoSubtitle, 80);
            web.PromoInfoTitle = Clean(website.PromoInfoTitle, 120);
            web.PromoInfoText = Clean(website.PromoInfoText, 1500);
            web.PromoInfoLinkText = Clean(website.PromoInfoLinkText, 60);
            web.PromoPriceNote = Clean(website.PromoPriceNote, 250);
            web.PromoPlacesJson = System.Text.Json.JsonSerializer.Serialize(new
            {
                listSeal = website.PromoListSeal,
                listText = website.PromoListText,
                detailSeal = website.PromoDetailSeal,
                detailRibbon = website.PromoDetailRibbon,
                detailPriceList = website.PromoDetailPriceList
            });
            web.PromoExplainTitle = Clean(website.PromoExplainTitle, 200);
            web.PromoExplainText = Clean(website.PromoExplainText, 1500);
            web.PromoExplainNote = Clean(website.PromoExplainNote, 400);
            web.PromoExplainCta = Clean(website.PromoExplainCta, 60);
            if (website.BlocksJson != null)
            {
                var blocks = ParseBlocks(website.BlocksJson);
                web.BlocksJson = System.Text.Json.JsonSerializer.Serialize(
                    NormalizeBlocks(System.Text.Json.JsonSerializer.Serialize(blocks.Select(b => new { key = b.Key, visible = b.Visible })), true, true, true, true, true)
                        .Select(b => new { key = b.Key, visible = b.Visible }));
            }
            web.UpdatedOn = DateTime.Now;

            // Verhaal, quotes en details: volledig vervangen door de lijsten uit het formulier (positie = volgorde).
            foreach (var e in _uow.ProjectWebsiteStoryItems.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteStoryItems.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteQuotes.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteQuotes.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteDetails.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteDetails.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteComfortItems.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteComfortItems.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteFaqs.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteFaqs.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteBuySteps.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteBuySteps.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteGuideItems.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteGuideItems.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsitePois.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsitePois.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsiteTravels.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsiteTravels.DeleteObject(e);
            foreach (var e in _uow.ProjectWebsitePromoConditions.GetNormal().Where(i => i.ProjectId == projectId).ToList()) _uow.ProjectWebsitePromoConditions.DeleteObject(e);
            var pco = 0;
            foreach (var pc in website.PromoConditions ?? new List<ProjectWebsitePromoConditionDto>())
            {
                var ptitle = Clean(pc.Title, 120);
                if (ptitle == null) continue;
                _uow.ProjectWebsitePromoConditions.Add(new ProjectWebsitePromoCondition { ProjectId = projectId, Title = ptitle, Text = Clean(pc.Text, 500), SortOrder = pco++ });
            }
            var go = 0;
            foreach (var gi in website.GuideItems ?? new List<ProjectWebsiteGuideItemDto>())
            {
                var gtitle = Clean(gi.Title, 120);
                if (gtitle == null) continue;
                _uow.ProjectWebsiteGuideItems.Add(new ProjectWebsiteGuideItem { ProjectId = projectId, Title = gtitle, Text = Clean(gi.Text, 600), SortOrder = go++ });
            }
            var po = 0;
            var validCategories = new HashSet<string> { "school", "shop", "ov", "groen", "sport" };
            foreach (var pi in website.Pois ?? new List<ProjectWebsitePoiDto>())
            {
                var pname = Clean(pi.Name, 150);
                var pcat = (pi.Category ?? string.Empty).Trim().ToLowerInvariant();
                var plat = ParseCoordinate(pi.Lat, 90m);
                var plng = ParseCoordinate(pi.Lng, 180m);
                if (pname == null || !validCategories.Contains(pcat) || plat == null || plng == null) continue; // een voorziening heeft categorie, naam en positie nodig
                _uow.ProjectWebsitePois.Add(new ProjectWebsitePoi { ProjectId = projectId, Category = pcat, Name = pname, Lat = plat.Value, Lng = plng.Value, Distance = Clean(pi.Distance, 30), TimeText = Clean(pi.Time, 40), SortOrder = po++ });
            }
            var to = 0;
            foreach (var tr in website.TravelTimes ?? new List<ProjectWebsiteTravelDto>())
            {
                var place = Clean(tr.Place, 80);
                var duration = Clean(tr.Duration, 40);
                if (place == null || duration == null) continue;
                _uow.ProjectWebsiteTravels.Add(new ProjectWebsiteTravel { ProjectId = projectId, Place = place, Duration = duration, SortOrder = to++ });
            }
            var bo = 0;
            foreach (var bs in website.BuySteps ?? new List<ProjectWebsiteBuyStepDto>())
            {
                var btitle = Clean(bs.Title, 120);
                if (btitle == null) continue;
                _uow.ProjectWebsiteBuySteps.Add(new ProjectWebsiteBuyStep { ProjectId = projectId, Title = btitle, Text = Clean(bs.Text, 400), SortOrder = bo++ });
            }
            var fo = 0;
            foreach (var fq in website.FaqItems ?? new List<ProjectWebsiteFaqItemDto>())
            {
                var question = Clean(fq.Question, 300);
                var answer = ServiceCore.Helpers.HtmlSanitizer.Clean(fq.Answer);
                if (question == null || answer.Length == 0) continue; // vraag en antwoord zijn allebei nodig
                _uow.ProjectWebsiteFaqs.Add(new ProjectWebsiteFaq { ProjectId = projectId, Question = question, Answer = answer, SortOrder = fo++ });
            }
            var co = 0;
            foreach (var ci in website.ComfortItems ?? new List<ProjectWebsiteComfortItemDto>())
            {
                var ctitle = Clean(ci.Title, 120);
                if (ctitle == null) continue;
                _uow.ProjectWebsiteComfortItems.Add(new ProjectWebsiteComfortItem { ProjectId = projectId, Title = ctitle, Text = Clean(ci.Text, 500), SortOrder = co++ });
            }
            var so = 0;
            foreach (var i in website.StoryItems ?? new List<ProjectWebsiteStoryItemDto>())
            {
                var img = Clean(i.ImageName, 260); var txt = Clean(i.Text, 1000);
                if (img == null && txt == null) continue;
                _uow.ProjectWebsiteStoryItems.Add(new ProjectWebsiteStoryItem { ProjectId = projectId, ImageName = img, Text = txt, SortOrder = so++ });
            }
            so = 0;
            foreach (var q in website.Quotes ?? new List<ProjectWebsiteQuoteDto>())
            {
                var txt = Clean(q.Text, 600);
                if (txt == null) continue;
                _uow.ProjectWebsiteQuotes.Add(new ProjectWebsiteQuote { ProjectId = projectId, Text = txt, Person = Clean(q.Person, 200), SortOrder = so++ });
            }
            so = 0;
            foreach (var d in website.Details ?? new List<ProjectWebsiteDetailDto>())
            {
                var title = Clean(d.Title, 200);
                if (title == null) continue;
                _uow.ProjectWebsiteDetails.Add(new ProjectWebsiteDetail { ProjectId = projectId, ImageName = Clean(d.ImageName, 260), Title = title, Text = Clean(d.Text, 1000), SortOrder = so++ });
            }

            // Foto's die op de website gekozen zijn (verhaal, architectuur, projectkaart) moeten publiek zijn. Enkel de publiek-vlag wordt
            // gezet: de sectie blijft zoals ze is, dus een foto belandt hierdoor niet in de sectie "Galerij" (de beelden links op de pagina).
            var chosenPhotos = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (!string.IsNullOrWhiteSpace(web.AerialImageName)) chosenPhotos.Add(web.AerialImageName);
            foreach (var si in website.StoryItems ?? new List<ProjectWebsiteStoryItemDto>()) { var n = Clean(si.ImageName, 260); if (n != null) chosenPhotos.Add(n); }
            foreach (var dt in website.Details ?? new List<ProjectWebsiteDetailDto>()) { var n = Clean(dt.ImageName, 260); if (n != null) chosenPhotos.Add(n); }
            if (chosenPhotos.Count > 0)
            {
                var names = chosenPhotos.ToList();
                foreach (var pic in _uow.ProjectPictures.GetNormal().Where(x => x.ProjectId == projectId && names.Contains(x.Name) && !x.IsPublic).ToList())
                    pic.IsPublic = true;
            }

            // Projectkaart: omtrekken per eenheid vervangen door de lijst uit het formulier.
            if (website.LotShapesJson != null)
            {
                var shapes = ParseLotShapes(website.LotShapesJson);
                var validUnitIds = _uow.Units.GetNoTracking().Where(u => u.ProjectId == projectId).Select(u => u.Id).ToHashSet();
                var existingLots = _uow.ProjectWebsiteLots.GetNormal().Where(l => l.ProjectId == projectId).ToList();
                foreach (var l in existingLots)
                    _uow.ProjectWebsiteLots.DeleteObject(l);
                // Eerst verwijderingen wegschrijven: UnitId is uniek en dezelfde eenheid wordt opnieuw toegevoegd.
                _uow.SaveChanges();
                foreach (var sh in shapes.Where(x => validUnitIds.Contains(x.UnitId)).GroupBy(x => x.UnitId).Select(g => g.First()))
                {
                    _uow.ProjectWebsiteLots.Add(new ProjectWebsiteLot
                    {
                        ProjectId = projectId,
                        UnitId = sh.UnitId,
                        Polygon = sh.Polygon,
                        LabelX = sh.LabelX,
                        LabelY = sh.LabelY
                    });
                }
            }

            // Kerncijfers: volledig vervangen door de lijst uit het formulier (positie = volgorde).
            var existing = _uow.ProjectWebsiteKpis.GetNormal().Where(k => k.ProjectId == projectId).ToList();
            foreach (var e in existing)
                _uow.ProjectWebsiteKpis.DeleteObject(e);

            var order = 0;
            foreach (var k in (website.Kpis ?? new List<ProjectWebsiteKpiDto>()))
            {
                var title = Clean(k.Title, 80);
                var text = Clean(k.Text, 200);
                if (title == null || text == null) continue; // onvolledige rijen overslaan
                _uow.ProjectWebsiteKpis.Add(new ProjectWebsiteKpi
                {
                    ProjectId = projectId,
                    Title = title,
                    Text = text,
                    SortOrder = order++
                });
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Website-inhoud opgeslagen", "Website-inhoud niet opgeslagen");
            return response;
        }

        // Coördinaat uit tekst met punt of komma ("50,9155"); buiten het bereik of onleesbaar = null
        private static decimal? ParseCoordinate(string? text, decimal limit)
        {
            if (string.IsNullOrWhiteSpace(text)) return null;
            if (!decimal.TryParse(text.Trim().Replace(',', '.'), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)) return null;
            return Math.Abs(v) <= limit ? Math.Round(v, 6) : null;
        }

        // Standaardinhoud van het blok "Zo verloopt de aankoop" (zelfde als op de publieke pagina tot een project eigen stappen bewaart)
        private const string DefaultBuyTitle = "Zo verloopt de aankoop";
        private static readonly (string Title, string Text)[] DefaultBuySteps =
        {
            ("Kennismaking", "Een gesprek over je wensen, budget en timing."),
            ("Plannen & keuze", "Samen overlopen we plannen, lastenboek en prijs."),
            ("Reservatie", "We houden je woning vrij terwijl je financiering rond raakt."),
            ("Compromis & akte", "Wij begeleiden je tot bij de notaris."),
            ("Afwerking kiezen", "Keuken, sanitair en vloeren bij onze partners."),
            ("Sleutels", "Samen lopen we alles na. Welkom thuis."),
        };

        // Sorteerbare blokken van de projectpagina (intro en contact staan vast en komen hier niet in voor).
        private static readonly (string Key, string Label)[] WebsiteBlockKeys =
        {
            ("story", "Verhaal"),
            ("architecture", "Architectuur"),
            ("comfort", "Comfort en energie"),
            ("homes", "De woningen"),
            ("promo", "Actie (uitleg bij de promobadge)"),
            ("documents", "Documenten"),
            ("location", "Ligging"),
            ("buy", "Zo verloopt de aankoop"),
            ("faq", "Vragen"),
        };

        private static List<ProjectWebsiteBlockDto> ParseBlocks(string json)
        {
            var list = new List<ProjectWebsiteBlockDto>();
            if (string.IsNullOrWhiteSpace(json)) return list;
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) return list;
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (!el.TryGetProperty("key", out var k) || k.ValueKind != System.Text.Json.JsonValueKind.String) continue;
                    var visible = el.TryGetProperty("visible", out var v) && v.ValueKind == System.Text.Json.JsonValueKind.True;
                    list.Add(new ProjectWebsiteBlockDto { Key = k.GetString(), Visible = visible });
                }
            }
            catch (System.Text.Json.JsonException) { }
            return list;
        }

        // Geldige, volledige lijst: enkel bekende sleutels, geen dubbels, ontbrekende blokken achteraan met standaardwaarde
        // (verhaal/architectuur zichtbaar zodra er inhoud is; woningen en aankoop standaard zichtbaar).
        private static List<ProjectWebsiteBlockDto> NormalizeBlocks(string json, bool hasStory, bool hasArch, bool hasComfort, bool hasFaq, bool hasLocation)
        {
            var known = WebsiteBlockKeys.ToDictionary(b => b.Key, b => b.Label);
            var result = new List<ProjectWebsiteBlockDto>();
            foreach (var b in ParseBlocks(json))
            {
                if (!known.ContainsKey(b.Key) || result.Any(r => r.Key == b.Key)) continue;
                result.Add(new ProjectWebsiteBlockDto { Key = b.Key, Label = known[b.Key], Visible = b.Visible });
            }
            foreach (var (key, label) in WebsiteBlockKeys)
            {
                if (result.Any(r => r.Key == key)) continue;
                var visible = key switch { "story" => hasStory, "architecture" => hasArch, "comfort" => hasComfort, "faq" => hasFaq, "location" => hasLocation, _ => true }; // "promo": aan, het blok verschijnt enkel zolang de badge zichtbaar is
                var block = new ProjectWebsiteBlockDto { Key = key, Label = label, Visible = visible };
                // Het uitlegblok van de promobadge hoort vlak na de woningen (prijslijst), ook in een eerder bewaarde volgorde
                var homesAt = key == "promo" ? result.FindIndex(r => r.Key == "homes") : -1;
                if (homesAt >= 0) result.Insert(homesAt + 1, block); else result.Add(block);
            }
            return result;
        }

        private static string NormalizePromoTone(string tone)
        {
            var t = (tone ?? string.Empty).Trim().ToLowerInvariant();
            return t == "groen" || t == "wit" ? t : "goud";
        }

        // Plaatsen van de promobadge; ontbrekende of onleesbare JSON = overal aan
        private static (bool ListSeal, bool ListText, bool DetailSeal, bool DetailRibbon, bool DetailPriceList) ParsePromoPlaces(string json)
        {
            bool ls = true, lt = true, ds = true, dr = true, dp = true;
            if (string.IsNullOrWhiteSpace(json)) return (ls, lt, ds, dr, dp);
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                var root = doc.RootElement;
                if (root.ValueKind != System.Text.Json.JsonValueKind.Object) return (ls, lt, ds, dr, dp);
                bool Read(string name, bool fallback) => root.TryGetProperty(name, out var v) && (v.ValueKind == System.Text.Json.JsonValueKind.True || v.ValueKind == System.Text.Json.JsonValueKind.False) ? v.GetBoolean() : fallback;
                ls = Read("listSeal", ls); lt = Read("listText", lt); ds = Read("detailSeal", ds); dr = Read("detailRibbon", dr); dp = Read("detailPriceList", dp);
            }
            catch (System.Text.Json.JsonException) { }
            return (ls, lt, ds, dr, dp);
        }

        // Zet de JSON van de kaarteditor om naar geldige omtrekken: minstens 3 punten, coördinaten in 0-100,
        // afgerond op 2 decimalen. Ongeldige of onleesbare invoer wordt overgeslagen i.p.v. de hele save te breken.
        private static List<ProjectWebsiteLotDto> ParseLotShapes(string json)
        {
            var result = new List<ProjectWebsiteLotDto>();
            if (string.IsNullOrWhiteSpace(json)) return result;
            try
            {
                using var doc = System.Text.Json.JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != System.Text.Json.JsonValueKind.Array) return result;
                foreach (var el in doc.RootElement.EnumerateArray())
                {
                    if (!el.TryGetProperty("unitId", out var u) || !u.TryGetInt32(out var unitId)) continue;
                    if (!el.TryGetProperty("polygon", out var pEl) || pEl.ValueKind != System.Text.Json.JsonValueKind.String) continue;
                    var pts = new List<(decimal X, decimal Y)>();
                    foreach (var pair in pEl.GetString().Split(' ', StringSplitOptions.RemoveEmptyEntries))
                    {
                        var xy = pair.Split(',');
                        if (xy.Length != 2) continue;
                        if (!decimal.TryParse(xy[0], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var x)) continue;
                        if (!decimal.TryParse(xy[1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var y)) continue;
                        pts.Add((Math.Round(Math.Min(100m, Math.Max(0m, x)), 2), Math.Round(Math.Min(100m, Math.Max(0m, y)), 2)));
                    }
                    if (pts.Count < 3) continue;
                    var poly = string.Join(" ", pts.Select(pt => pt.X.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) + "," + pt.Y.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)));
                    if (poly.Length > 1000) continue;
                    decimal lx = Math.Round(pts.Average(pt => pt.X), 2), ly = Math.Round(pts.Average(pt => pt.Y), 2);
                    if (el.TryGetProperty("labelX", out var lxEl) && lxEl.TryGetDecimal(out var lxv)) lx = Math.Round(Math.Min(100m, Math.Max(0m, lxv)), 2);
                    if (el.TryGetProperty("labelY", out var lyEl) && lyEl.TryGetDecimal(out var lyv)) ly = Math.Round(Math.Min(100m, Math.Max(0m, lyv)), 2);
                    result.Add(new ProjectWebsiteLotDto { UnitId = unitId, Polygon = poly, LabelX = lx, LabelY = ly });
                }
            }
            catch (System.Text.Json.JsonException) { }
            return result;
        }

        // ── Coordinatieproject: regie-uren (tijdregistratie) ──────────────────

        public GetResponse<ProjectRegieUurBO> GetRegieUren(int projectId)
        {
            var response = new GetResponse<ProjectRegieUurBO>();
            var entries = _uow.ProjectRegieUren.GetNoTracking()
                .Where(r => r.ProjectId == projectId)
                .Include(r => r.User)
                .Include(r => r.Invoice)
                .OrderByDescending(r => r.Date)
                .ThenByDescending(r => r.Id)
                .ToList();

            foreach (var r in entries)
            {
                response.AddValue(new ProjectRegieUurBO
                {
                    Id              = r.Id,
                    ProjectId       = r.ProjectId,
                    UserId          = r.UserId,
                    UserFullName    = r.User != null ? $"{r.User.Voornaam} {r.User.Familienaam}".Trim() : r.UserId,
                    Date            = r.Date,
                    Hours           = r.Hours,
                    WithTravel      = r.WithTravel || (r.TravelKm.HasValue && r.TravelKm > 0),
                    TravelKm        = r.TravelKm,
                    Description     = r.Description,
                    InvoiceId       = r.Invoice != null ? r.InvoiceId : null,
                    InvoicePublicId = r.Invoice?.PublicId,
                    HourlyRateInvoiced = r.Invoice != null ? r.HourlyRateInvoiced : null
                });
            }
            return response;
        }

        public GetResponse<ProjectRegieUurBO> AddRegieUur(ProjectRegieUurBO bo)
        {
            var response = new GetResponse<ProjectRegieUurBO>();

            var entity = new DALCore.Models.ProjectRegieUur
            {
                ProjectId   = bo.ProjectId,
                UserId      = bo.UserId,
                Date        = bo.Date,
                Hours       = bo.Hours,
                TravelKm    = bo.TravelKm,
                WithTravel  = bo.TravelKm.HasValue && bo.TravelKm > 0,
                Description = bo.Description,
                CreatedAt   = DateTime.UtcNow
            };
            _uow.ProjectRegieUren.Add(entity);
            var result = _uow.SaveChanges();

            if (result > 0)
            {
                var user = _uow.Users.GetNoTracking().FirstOrDefault(u => u.UserId == bo.UserId);
                response.AddValue(new ProjectRegieUurBO
                {
                    Id           = entity.Id,
                    ProjectId    = entity.ProjectId,
                    UserId       = entity.UserId,
                    UserFullName = user != null ? $"{user.Voornaam} {user.Familienaam}".Trim() : entity.UserId,
                    Date         = entity.Date,
                    Hours        = entity.Hours,
                    WithTravel   = entity.WithTravel,
                    TravelKm     = entity.TravelKm,
                    Description  = entity.Description,
                    InvoiceId    = null
                });
                response.AddSuccess("Regie-uur opgeslagen");
            }
            else
            {
                response.AddError("Regie-uur niet opgeslagen");
            }
            return response;
        }

        public Response DeleteRegieUur(int id)
        {
            var response = new Response();
            var entity = _uow.ProjectRegieUren.GetById(id);
            if (entity == null)
            {
                response.AddError("Regie-uur niet gevonden");
                return response;
            }
            if (entity.InvoiceId.HasValue)
            {
                response.AddError("Dit regie-uur is al gefactureerd en kan niet worden verwijderd");
                return response;
            }
            _uow.ProjectRegieUren.DeleteObject(entity);
            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Regie-uur verwijderd", "Regie-uur niet verwijderd");
            return response;
        }

        public Response MarkRegieUrenAsInvoiced(List<int> regieUurIds, int invoiceId, IDictionary<string, decimal> hourlyRatesByUser = null)
        {
            var response = new Response();
            var entities = _uow.ProjectRegieUren.GetNormal()
                .Where(r => regieUurIds.Contains(r.Id) && r.InvoiceId == null)
                .ToList();

            foreach (var e in entities)
            {
                e.InvoiceId = invoiceId;
                // Het tarief waarmee gefactureerd werd blijft bij de prestatie staan: het projecttarief van
                // een medewerker mag daarna wijzigen zonder dat dit reeds gefactureerde bedragen raakt.
                if (hourlyRatesByUser != null && hourlyRatesByUser.TryGetValue(e.UserId, out var rate))
                    e.HourlyRateInvoiced = rate;
            }

            var result = _uow.SaveChanges();
            response.AddSaveChangesResult(result, "Regie-uren gemarkeerd als gefactureerd", "Markeren mislukt");
            return response;
        }

        // ── Afstandsberekening ────────────────────────────────────────────────

        public async Task<(decimal? distanceKm, int? durationSeconds)> CalculateRouteAsync(int issuerCompanyId, int postalCodeId)
        {
            var company = _uow.IssuerCompanies.GetNoTracking()
                .FirstOrDefault(c => c.Id == issuerCompanyId);
            if (company == null) return (null, null);

            var postalCode = _uow.PostalCodes.GetNoTracking()
                .FirstOrDefault(p => p.PostcodeId == postalCodeId);
            if (postalCode == null) return (null, null);

            var origin      = $"{company.AddressLine1}, {company.PostalCode} {company.City}, Belgium";
            var destination = $"{postalCode.Postcode} {postalCode.Gemeente}, Belgium";

            var result = await _routeService.ComputeRouteAsync(origin, destination);
            if (result == null) return (null, null);

            return (result.DistanceKm, result.DurationSeconds);
        }

    }

    public class ProjectSupplierLookupService : IProjectSupplierLookupService
    {
        private readonly cpmRunningContext _db;
        public ProjectSupplierLookupService(cpmRunningContext db) => _db = db;

        // ---------- helpers ----------
        private static string ToLike(string? s)
        {
            s ??= string.Empty;
            // escape % en _
            return $"%{s.Replace("%", "[%]").Replace("_", "[_]")}%";
        }

        // ---------- Projects ----------
        public async Task<IReadOnlyList<(int Id, string Name)>> SearchProjectsAsync(
            string? term, int? clientId = null, int take = 20, CancellationToken ct = default)
        {
            var like = ToLike(term);

            var q = _db.Project.AsNoTracking().AsQueryable();                     // dbo.Project
            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(p => EF.Functions.Like(p.ProjectName, like));

            if (clientId.HasValue && clientId > 0)
            {
                // filter via Units (indien relevant): toon projecten waar de klant units heeft
                q =
                (from p in q
                 join u in _db.Units.AsNoTracking() on p.ProjectId equals u.ProjectId
                 where u.ClientAccountId == clientId.Value
                 select p).Distinct();
            }

            return await q.OrderBy(p => p.ProjectName)
                          .Take(take)
                          .Select(p => new ValueTuple<int, string>(p.ProjectId, p.ProjectName))
                          .ToListAsync(ct);
        }

        // ---------- Supplier contracts (text = ProjectName) ----------
        public async Task<IReadOnlyList<(int Id, string Name)>> SearchSupplierContractsAsync(
            string? term, int? supplierCompanyId = null, int take = 20, CancellationToken ct = default)
        {
            var like = ToLike(term);

            var q =
                from c in _db.Contract.AsNoTracking()                             // dbo.Contract
                join p in _db.Project.AsNoTracking() on c.ProjectId equals p.ProjectId
                select new { c.Id, c.CompanyId, p.ProjectName };

            if (supplierCompanyId.HasValue && supplierCompanyId > 0)
                q = q.Where(x => x.CompanyId == supplierCompanyId.Value);

            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(x => EF.Functions.Like(x.ProjectName, like));

            return await q.OrderBy(x => x.ProjectName)
                          .Take(take)
                          .Select(x => new ValueTuple<int, string>(x.Id, x.ProjectName))
                          .ToListAsync(ct);
        }

        // ---------- Stage groups for client (via Units -> PaymentGroupId) ----------
        public async Task<IReadOnlyList<(int Id, string Name)>> SearchStageGroupsForClientAsync(
            int clientId, string? term, int take = 20, CancellationToken ct = default)
        {
            if (clientId <= 0) return Array.Empty<(int, string)>();

            // ✅ deed-guard
            var hasDeed = await _db.ClientAccount
                .AsNoTracking()
                .AnyAsync(c => c.Id == clientId && c.DateDeedOfSale != null, ct);
            if (!hasDeed) return Array.Empty<(int, string)>();

            var like = ToLike(term);

            var direct = from g in _db.InvoicingPaymentGroup.AsNoTracking()
                         join u in _db.Units.AsNoTracking() on g.Id equals u.PaymentGroupId
                         where u.ClientAccountId == clientId
                         select new { g.Id, g.Name };

            var viaCv = from g in _db.InvoicingPaymentGroup.AsNoTracking()
                        join u in _db.Units.AsNoTracking() on g.Id equals u.PaymentGroupId into _ignore // niet nodig
                        from _ in _ignore.DefaultIfEmpty()
                        join u2 in _db.Units.AsNoTracking() on 1 equals 1 // dummy
                        join cv in _db.UnitConstructionValue.AsNoTracking() on u2.Id equals cv.UnitId
                        where u2.ClientAccountId == clientId && cv.PaymentGroupId == g.Id
                        select new { g.Id, g.Name };

            var q = direct.Union(viaCv).Distinct();

            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(x => EF.Functions.Like(x.Name, like));

            return await q.OrderBy(x => x.Name)
                          .Take(take)
                          .Select(x => new ValueTuple<int, string>(x.Id, x.Name))
                          .ToListAsync(ct);
        }


        // ---------- Stages in group (only invocable) ----------
        public async Task<IReadOnlyList<(int Id, string Name)>> SearchStagesAsync(
            int groupId, string? term, int take = 50, CancellationToken ct = default)
        {
            if (groupId <= 0) return Array.Empty<(int, string)>();
            var like = ToLike(term);

            var q = _db.InvoicingPaymentStages.AsNoTracking()
                      .Where(s => s.GroupId == groupId && s.Invoicable);

            if (!string.IsNullOrWhiteSpace(term))
                q = q.Where(s => EF.Functions.Like(s.Name, like));

            return await q.OrderBy(s => s.Id)
                          .Take(take)
                          .Select(s => new ValueTuple<int, string>(s.Id, s.Name))
                          .ToListAsync(ct);
        }

        // ---------- Validation: are all stages valid for this client? ----------
        public async Task<bool> AreStagesValidForClientAsync(
            int clientId, IEnumerable<int> stageIds, CancellationToken ct = default)
        {
            var ids = stageIds?.Distinct().ToArray() ?? Array.Empty<int>();
            if (clientId <= 0 || ids.Length == 0) return false;

            // ✅ deed-guard
            var hasDeed = await _db.ClientAccount
                .AsNoTracking()
                .AnyAsync(c => c.Id == clientId && c.DateDeedOfSale != null, ct);
            if (!hasDeed) return false;

            var validIds = await (
                from s in _db.InvoicingPaymentStages.AsNoTracking()
                join g in _db.InvoicingPaymentGroup.AsNoTracking() on s.GroupId equals g.Id
                where s.Invoicable && ids.Contains(s.Id) &&
                      (
                        _db.Units.Any(u => u.ClientAccountId == clientId && u.PaymentGroupId == g.Id) // direct
                        ||
                        (from u in _db.Units.AsNoTracking()
                         join cv in _db.UnitConstructionValue.AsNoTracking() on u.Id equals cv.UnitId
                         where u.ClientAccountId == clientId && cv.PaymentGroupId == g.Id
                         select 1).Any() // indirect
                      )
                select s.Id
            ).Distinct().ToListAsync(ct);

            return validIds.Count == ids.Length;
        }


        public async Task<IReadOnlyList<UnitStageRow>> GetUnitsWithInvocableStagesForClientAsync(
            int clientId,
            bool includeZeroOrNegative = false,           // ← zet op true om ook credit-saldi te tonen
            int? invoiceId = null,
            CancellationToken ct = default)
        {
            if (clientId <= 0) return Array.Empty<UnitStageRow>();

            // Alleen klanten met een akte-datum in het verleden
            var today = DateOnly.FromDateTime(DateTime.Today);
            var deedCutoff = today.AddDays(1);

            var hasDeed = await _db.ClientAccount
                .AsNoTracking()
                .AnyAsync(c =>
                    c.Id == clientId &&
                    c.DateDeedOfSale != null &&
                   c.DateDeedOfSale <= deedCutoff, ct);
            if (!hasDeed) return Array.Empty<UnitStageRow>();

            // 1) Stages ophalen (DIRECT via Unit.PaymentGroupId en INDIRECT via UnitConstructionValue.PaymentGroupId)
            var direct = await (
                from u in _db.Units.AsNoTracking()
                where u.ClientAccountId == clientId && u.PaymentGroupId != null
                join g in _db.InvoicingPaymentGroup.AsNoTracking() on u.PaymentGroupId equals g.Id
                join s in _db.InvoicingPaymentStages.AsNoTracking() on g.Id equals s.GroupId
                where s.Invoicable
                select new { u.Id, u.Name, GroupId = g.Id, GroupName = g.Name, StageId = s.Id, StageName = s.Name, StagePercentage = (decimal?)s.Percentage }
            ).ToListAsync(ct);

            var viaCv = await (
                from u in _db.Units.AsNoTracking()
                where u.ClientAccountId == clientId
                join cv in _db.UnitConstructionValue.AsNoTracking() on u.Id equals cv.UnitId
                join g in _db.InvoicingPaymentGroup.AsNoTracking() on cv.PaymentGroupId equals g.Id
                join s in _db.InvoicingPaymentStages.AsNoTracking() on g.Id equals s.GroupId
                where s.Invoicable
                select new { u.Id, u.Name, GroupId = g.Id, GroupName = g.Name, StageId = s.Id, StageName = s.Name, StagePercentage = (decimal?)s.Percentage }
            ).ToListAsync(ct);

            var stages = direct.Concat(viaCv)
                .GroupBy(x => new { x.Id, x.GroupId, x.StageId })
                .Select(g => g.First())
                .ToList();

            if (stages.Count == 0) return Array.Empty<UnitStageRow>();

            var unitIds  = stages.Select(s => s.Id).Distinct().ToList();
            var groupIds = stages.Select(s => s.GroupId).Distinct().ToList();
            var stageIds = stages.Select(s => s.StageId).Distinct().ToList();

            // 1b) Uitsluiten van stages die al een factuurlijn hebben (zelfde check als ad-hoc SQL)
            var invoicedStageUnits = await (
                from d in _db.InvoicesDetails.AsNoTracking()
                where d.PaymentStageId != null && stageIds.Contains(d.PaymentStageId.Value)
                    && d.UnitId != null && unitIds.Contains(d.UnitId.Value)
                       && (!invoiceId.HasValue || d.InvoiceId != invoiceId.Value)
                select new { StageId = d.PaymentStageId!.Value, UnitId = d.UnitId!.Value }
            ).Distinct().ToListAsync(ct);
            var invoicedStageUnitSet = invoicedStageUnits
                .Select(x => (x.StageId, x.UnitId))
                .ToHashSet();

            // 2) Basis per (Unit,Group): som ValueSold
            var baseRows = await (
                from cv in _db.UnitConstructionValue.AsNoTracking()
                where unitIds.Contains(cv.UnitId) && cv.PaymentGroupId != null && groupIds.Contains(cv.PaymentGroupId.Value)
                group cv by new { cv.UnitId, cv.PaymentGroupId } into g
                select new
                {
                    UnitId = g.Key.UnitId,
                    GroupId = g.Key.PaymentGroupId!.Value,
                    BaseAmount = g.Sum(x => (decimal)(x.ValueSold ?? 0m))
                }
            ).ToListAsync(ct);
            var baseLookup = baseRows.ToDictionary(k => (k.UnitId, k.GroupId), v => v.BaseAmount);

            // Totale bouwwaarde per unit
            var unitTotals = await (
                from cv in _db.UnitConstructionValue.AsNoTracking()
                where unitIds.Contains(cv.UnitId)
                group cv by cv.UnitId into g
                select new { UnitId = g.Key, Total = g.Sum(x => (decimal)(x.ValueSold ?? 0m)) }
            ).ToDictionaryAsync(x => x.UnitId, x => x.Total, ct);

            // 3) Alle CV’s per (Unit,Group) — nodig om expected per (Stage×CV) te berekenen
            var cvRows = await (
                from cv in _db.UnitConstructionValue.AsNoTracking()
                where unitIds.Contains(cv.UnitId) && cv.PaymentGroupId != null && groupIds.Contains(cv.PaymentGroupId.Value)
                select new { cv.Id, cv.UnitId, GroupId = cv.PaymentGroupId!.Value, Amount = (decimal)(cv.ValueSold ?? 0m) }
            ).ToListAsync(ct);

            var cvByUnitGroup = cvRows
                .GroupBy(x => (x.UnitId, x.GroupId))
                .ToDictionary(g => g.Key, g => g.ToList());

            var cvIds = cvRows.Select(x => x.Id).Distinct().ToList();

            // 4) Reeds gefactureerd per (StageId, CV.Id)
            var invoicedPairs = await (
                from d in _db.InvoicesDetails.AsNoTracking()
                where d.PaymentStageId != null && stageIds.Contains(d.PaymentStageId.Value)
                    && d.ConstructionValueId != null && cvIds.Contains(d.ConstructionValueId.Value)
                       && (!invoiceId.HasValue || d.InvoiceId != invoiceId.Value)
                group d by new { StageId = d.PaymentStageId!.Value, CvId = d.ConstructionValueId!.Value } into g
                select new { g.Key.StageId, g.Key.CvId, Invoiced = g.Sum(x => (decimal)(x.Price ?? 0m)) }
            ).ToListAsync(ct);
            var invoicedLookup = invoicedPairs.ToDictionary(k => (k.StageId, k.CvId), v => v.Invoiced);

            // 5) Unit/Project meta (voor headerteksten)
            var unitMetaRows = await (
                from u in _db.Units.AsNoTracking()
                where unitIds.Contains(u.Id)
                join p in _db.Project.AsNoTracking() on u.ProjectId equals p.ProjectId
                select new
                {
                    u.Id,
                    UnitType = u.Type.Name,
                    UnitStreet = u.Street,
                    UnitHouse  = u.Housenumber,
                    ProjectName  = p.ProjectName,
                    ProjectStreet= p.Street,
                    ProjectCity  = p.PostalCode.Gemeente
                }
            ).ToListAsync(ct);
            var unitMeta = unitMetaRows.ToDictionary(x => x.Id, x => x);

            // 6) Remaining per stage (som over CV’s van (expected - invoiced))
            const decimal tol = 0.01m; // 1 cent tolerantie
            var result = new List<UnitStageRow>();

            foreach (var st in stages)
            {
                if (invoicedStageUnitSet.Contains((st.StageId, st.Id)))
                    continue;
                var pct = st.StagePercentage ?? 0m;
                if (pct == 0m) continue;

                baseLookup.TryGetValue((st.Id, st.GroupId), out var baseAmount);
                if (!cvByUnitGroup.TryGetValue((st.Id, st.GroupId), out var cvs) || cvs.Count == 0)
                    continue;

                decimal remainingForStage = 0m;

                foreach (var cv in cvs)
                {
                    var expected = Math.Round(cv.Amount * (pct / 100m), 2, MidpointRounding.AwayFromZero);
                    invoicedLookup.TryGetValue((st.StageId, cv.Id), out var already);
                    var rem = expected - already;      // kan positief (factureren) of negatief (credit) zijn
                    remainingForStage += rem;
                }

                // Filter: standaard enkel “te factureren” > tol; met includeZeroOrNegative tonen we ook 0/negatief
                if (!includeZeroOrNegative)
                {
                    if (remainingForStage <= tol) continue;
                }
                else
                {
                    if (Math.Abs(remainingForStage) <= tol) continue; // exact nul → verstoppen
                }

                unitMeta.TryGetValue(st.Id, out var meta);
                unitTotals.TryGetValue(st.Id, out var unitTotal);

                result.Add(new UnitStageRow(
                    UnitId: st.Id,
                    UnitName: st.Name ?? string.Empty,
                    GroupId: st.GroupId,
                    GroupName: st.GroupName ?? string.Empty,
                    StageId: st.StageId,
                    StageName: st.StageName ?? string.Empty,
                    StagePercentage: pct,
                    BaseAmount: baseAmount,                                               // info
                    CalculatedAmount: Math.Round(remainingForStage, 2, MidpointRounding.AwayFromZero), // + = factuur, − = credit
                    Invoicable: true,                                                     // door filter hierboven
                    UnitType: meta?.UnitType,
                    ProjectName: meta?.ProjectName,
                    ProjectStreet: meta?.ProjectStreet,
                    ProjectHouseNumber: null,                                             // project heeft geen huisnr.
                    ProjectCity: meta?.ProjectCity,
                    UnitStreet: meta?.UnitStreet,
                    UnitHouseNumber: meta?.UnitHouse,
                    UnitConstructionTotal: unitTotal
                ));
            }

            return result
                .OrderBy(r => r.UnitName)
                .ThenBy(r => r.GroupName)
                .ThenBy(r => r.StageId)
                .ToList();
        }

        Task<IReadOnlyList<UnitStageRow>> IProjectSupplierLookupService.GetUnitsWithInvocableStagesForClientAsync(
    int clientId,
    bool includeZeroOrNegative,
    int? invoiceId,
    CancellationToken ct)
    => GetUnitsWithInvocableStagesForClientAsync(clientId, includeZeroOrNegative, invoiceId, ct);


        /// <summary>
        /// Geeft goedgekeurde wijzigingsopdrachten (ApprovedOn != null) terug voor de projecten/units
        /// die gekoppeld zijn aan de opgegeven klant. Filtert optioneel op projectId.
        /// </summary>
        public async Task<IReadOnlyList<ChangeOrderRow>> GetApprovedChangeOrdersForClientAsync(
            int clientOrCoOwnerId, int? projectId, CancellationToken ct = default)
        {
            if (clientOrCoOwnerId <= 0) return Array.Empty<ChangeOrderRow>();

            // 1) Resolve hoofdklant (clientaccount óf co-owner → hoofdklant)
            var mainClientId = await _db.ClientAccount
                .AsNoTracking()
                .Where(c => c.Id == clientOrCoOwnerId)
                .Select(c => (int?)c.Id)
                .FirstOrDefaultAsync(ct);

            if (!mainClientId.HasValue)
            {
                mainClientId = await _db.ClientContacts
                    .AsNoTracking()
                    .Where(cc => cc.Id == clientOrCoOwnerId && cc.IsCoOwner && cc.ClientAccountId != null)
                    .Select(cc => (int?)cc.ClientAccountId!)
                    .FirstOrDefaultAsync(ct);
            }

            if (!mainClientId.HasValue) return Array.Empty<ChangeOrderRow>();
            var clientId = mainClientId.Value;

            // 2) Basisquery CO + detail
            var q =
                from co in _db.ChangeOrder.AsNoTracking()
                where co.ClientAccountId == clientId
                   && co.Invoiceable == true
                   && co.DateAgreement != null
                join d in _db.ChangeOrderDetail.AsNoTracking()
                    on co.Id equals d.ChangeOrderId
                where d.Invoicable != false                        // true of NULL
                   && (d.Invoiced == null || d.Invoiced == false)  // nog niet (volledig) gefactureerd
                                                                   // LEFT JOIN Project (ChangeOrder.ProjectId, los van het optionele contract)
                join p0 in _db.Project.AsNoTracking()
                    on co.ProjectId equals p0.ProjectId into pGrp
                from p in pGrp.DefaultIfEmpty()
                select new
                {
                    co.Id,
                    co.ClientAccountId,
                    CODescription = co.Description,
                    DetailId = d.Id,
                    DetailDescription = d.Description,
                    Price = d.Price,
                    Commission = d.Commission,
                    // NEGATIEF TOEGESTAAN: creditnota's
                    BaseAmountExcl = (d.Invoiced == true ? 0m : ((d.Price * d.Number) + (d.Price * d.Number * d.Commission / 100))),
                    ProjectId = (int?)co.ProjectId,
                    ProjectName = p != null ? p.ProjectName : null,
                    ProjectStreet = p != null ? p.Street : null,
                    ProjectCity = p != null ? p.PostalCode.Gemeente : null,
                    Date = co.Date,
                    DetailNumber = d.Number,
                    DetailUnitPrice = (d.Price) + (d.Price * d.Commission / 100)
                };



            // 6) Optionele filter op ProjectId
            if (projectId.HasValue)
                q = q.Where(x => x.ProjectId == projectId.Value);


            var rowsRaw = await q.ToListAsync(ct);

            // 7) Unitcontext (één unit van deze hoofdklant per project als hint in de UI/header)
            var unitCtx = await _db.Units.AsNoTracking()
                .Where(u => u.ClientAccountId == clientId)
                .Select(u => new
                {
                    u.Id,
                    u.Name,
                    UnitTypeName = u.Type != null ? u.Type.Name : null,  // nav → string
                    u.ProjectId
                })
                .ToListAsync(ct);

            var unitByProject = unitCtx
                .GroupBy(u => u.ProjectId)
                .ToDictionary(g => g.Key, g => g.First()); // pick eerste unit per project

            // 8) Materialiseren + bedragen
            var result = rowsRaw.Select(x => new ChangeOrderRow(
                ChangeOrderId: x.Id,
                ChangeOrderDetailId: x.DetailId,
                ClientAccountId: x.ClientAccountId,
                Title: string.IsNullOrWhiteSpace(x.DetailDescription) ? x.CODescription : $"{x.CODescription} – {x.DetailDescription}",
                BaseAmountExcl: x.BaseAmountExcl,   // kan negatief zijn
                VatPercentage: 21m,                 // pas aan indien nodig
                UnitId: null, UnitName: null, UnitType: null,
                ProjectName: x.ProjectName,
                ProjectStreet: x.ProjectStreet,
                ProjectHouseNumber: null,
                ProjectCity: x.ProjectCity,
                ChangeOrderDescription: x.CODescription,
                Date : x.Date,
                Number : x.DetailNumber,
                UnitPrice : x.DetailUnitPrice
                

            )).ToList();

            return result;
        }

        // rows = geselecteerde CO-lijnen met: ChangeOrderDetailId, StagePercentage (0..100), en client-side berekende Price
        public async Task<(bool ok, string? error)> ValidateChangeOrderSelectionAsync(
            int clientId,
            IEnumerable<(int detailId, decimal percent, decimal postedPrice)> rows,
            CancellationToken ct)
        {
            var ids = rows.Select(r => r.detailId).ToList();
            if (ids.Count == 0) return (false, "Geen wijzigingsopdrachten geselecteerd.");

            var map = await _db.ChangeOrderDetail.AsNoTracking()
                .Where(d => ids.Contains(d.Id))
                .Select(d => new {
                    d.Id,
                    Invoiced = d.Invoiced == true,
                    BaseAmountExcl = (d.Invoiced == true ? 0m : ((d.Price) + (d.Commission)))
                })
                .ToDictionaryAsync(x => x.Id, x => x, ct);

            foreach (var r in rows)
            {
                if (!map.TryGetValue(r.detailId, out var src))
                    return (false, "Onbekende wijzigingsopdracht.");

                if (src.Invoiced || src.BaseAmountExcl == 0m)
                    return (false, "Wijzigingsopdracht is al volledig gefactureerd of heeft geen saldo.");

                // herbereken server-side
                var cappedPct = Math.Min(100m, Math.Max(0m, r.percent));
                var expected = Math.Round(src.BaseAmountExcl * (cappedPct / 100m), 2, MidpointRounding.AwayFromZero);

                // Teken moet overeenkomen (credit blijft credit)
                if (Math.Sign(expected) != Math.Sign(r.postedPrice) && expected != 0m)
                    return (false, "Teken van het bedrag klopt niet met het type (factuur/credit).");

                // Niet meer dan basis in absolute waarde
                if (Math.Abs(r.postedPrice) - Math.Abs(expected) > 0.01m)
                    return (false, "Gevraagd bedrag overschrijdt het resterende saldo.");
            }

            return (true, null);
        }

        public async Task<bool> HasDeedOfSaleAsync(int clientId, CancellationToken ct = default)
        {
            if (clientId <= 0) return false;
            return await _db.ClientAccount
                .AsNoTracking()
                .AnyAsync(c => c.Id == clientId && c.DateDeedOfSale != null, ct);
        }
    }

}
