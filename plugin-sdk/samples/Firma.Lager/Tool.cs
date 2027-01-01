using System.Linq.Expressions;
using Microsoft.EntityFrameworkCore;
using ShkPro.Core.Entities;
using ShkPro.Core.Records;
using ShkPro.Plugins.Sdk.Data;

namespace Firma.Lager;

/// <summary>A record. The base class adds the id, who changed it and when, and the mark for deleted records.</summary>
public sealed class Tool : EntityBase
{
    public string Name { get; set; } = string.Empty;

    public string Place { get; set; } = string.Empty;
}

public sealed class ToolDbContext(DbContextOptions<ToolDbContext> options) : PluginDbContext(options)
{
    public override string PluginId => LagerPlugin.Id;

    public DbSet<Tool> Tools => Set<Tool>();

    protected override void ConfigureModel(ModelBuilder modelBuilder) => modelBuilder.Entity<Tool>().HasIndex(t => t.Name);
}

/// <summary>Only needed by "dotnet ef".</summary>
public sealed class ToolDbContextFactory : PluginDesignTimeFactory<ToolDbContext>;

/// <summary>The only way to change tools. Checks rights and required fields.</summary>
public sealed class ToolService(ToolDbContext context, RecordServices services) : RecordService<Tool>(context, services)
{
    public const string Kind = LagerPlugin.Id + ".Tools";

    public override string DataKind => Kind;

    /// <summary>Where the search of the list looks.</summary>
    protected override Expression<Func<Tool, string>> SearchText => t => t.Name + "\n" + t.Place;

    protected override IEnumerable<(string Field, FieldProblem Problem)> Check(Tool record)
    {
        if (string.IsNullOrWhiteSpace(record.Name))
        {
            yield return (nameof(Tool.Name), FieldProblem.Required);
        }
    }

    protected override IOrderedQueryable<Tool> ApplyDefaultOrder(IQueryable<Tool> records) => records.OrderBy(t => t.Name);
}
