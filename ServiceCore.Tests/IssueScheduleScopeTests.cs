using DALCore.Models;
using ServiceCore.Issues;
using Xunit;

namespace ServiceCore.Tests;

public class IssueScheduleScopeTests
{
    private static IssueNotificationSchedule Schema(int? supplierId, int? projectId, bool active = true, int frequency = 7)
        => new() { SupplierId = supplierId, ProjectId = projectId, IsActive = active, ReminderFrequencyDays = frequency };

    [Fact]
    public void Algemeen_schema_slaat_aannemer_met_eigen_schema_over()
    {
        var schemas = new[] { Schema(null, null), Schema(1060, null) };

        Assert.True(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, null, null, 1060, 64));
        Assert.False(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, null, null, 555, 64));
    }

    [Fact]
    public void Eigen_schema_stuurt_zelf_wel()
    {
        var schemas = new[] { Schema(null, null), Schema(1060, null) };

        Assert.False(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, 1060, null, 1060, 64));
    }

    [Fact]
    public void Inactief_eigen_schema_telt_niet()
    {
        var schemas = new[] { Schema(null, null), Schema(1060, null, active: false) };

        Assert.False(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, null, null, 1060, 64));
    }

    [Fact]
    public void Eigen_schema_zonder_herinnering_houdt_het_algemene_ook_tegen()
    {
        var schemas = new[] { Schema(null, null), Schema(1060, null, frequency: 0) };

        Assert.True(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, null, null, 1060, 64));
    }

    [Fact]
    public void Aannemer_gaat_voor_op_project_en_de_combinatie_op_beide()
    {
        var schemas = new[] { Schema(null, null), Schema(null, 64), Schema(1060, null), Schema(1060, 64) };

        Assert.True(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, null, 64, 1060, 64));
        Assert.True(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, 1060, null, 1060, 64));
        Assert.False(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, 1060, null, 1060, 68));
        Assert.False(IssueScheduleScope.IsCoveredByMoreSpecific(schemas, 1060, 64, 1060, 64));
    }
}
