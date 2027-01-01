using CommunityToolkit.Mvvm.ComponentModel;
using ShkPro.Plugins.Sdk.Records;

namespace Firma.Lager;

/// <summary>The list. SHK Pro brings the view with search, sorting and columns.</summary>
public sealed class ToolListViewModel : RecordListViewModel<Tool, ToolFormViewModel>
{
    public static readonly ListDefinition Definition = new(
        ToolService.Kind,
        "Werkzeuge",
        [ListColumn.For<Tool>("Name", t => t.Name, stretch: 2), ListColumn.For<Tool>("Lagerort", t => t.Place)]);

    public ToolListViewModel(ToolService records, ListServices services)
        : base(records, services) => Title = Definition.Title;

    public override IReadOnlyList<ListColumn> Columns => Definition.Columns;

    protected override string Describe(Tool record) => record.Name;
}

/// <summary>The form. The base class saves, checks and warns about unsaved changes.</summary>
public sealed partial class ToolFormViewModel(ToolService records, FormServices services) : RecordFormViewModel<Tool>(records, services)
{
    [ObservableProperty]
    public partial string Name { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Place { get; set; } = string.Empty;

    protected override string NewTitle => "Neues Werkzeug";

    public override Task NewAsync() => OpenNewAsync<ToolFormViewModel>(Tabs);

    protected override void ReadFrom(Tool record) => (Name, Place) = (record.Name, record.Place);

    protected override void WriteTo(Tool record) => (record.Name, record.Place) = (Name, Place);

    protected override object CaptureState() => (Name, Place);

    protected override string GetTitle(Tool record) => record.Name;
}
