using Microsoft.Extensions.DependencyInjection;
using ShkPro.Plugins.Abstractions;
using ShkPro.Plugins.Sdk;
using ShkPro.Plugins.Sdk.Plugins;
using ShkPro.Plugins.Sdk.Records;
using ShkPro.Ui.Tabs;

namespace Firma.Lager;

/// <summary>Entry point. Runs before there are any windows, so no controls may be created here.</summary>
public sealed class LagerPlugin : IPlugin
{
    public const string Id = "Firma.Lager";

    public void Configure(IPluginBuilder builder)
    {
        // Data: a table of its own, with rights, history and exchange with the server like everything in SHK Pro.
        builder.AddDatabase<ToolDbContext>();
        builder.AddRecords<Tool, ToolService>("Tools");

        // Views.
        builder.AddTab<ToolListViewModel>();
        builder.AddTab<ToolFormViewModel, ToolFormView>();
        builder.Services.AddListSettings(ToolListViewModel.Definition);

        // A menu of its own. Disappears for users who may not see the tools.
        builder.AddMenu(new MenuDefinition(Id, "_Lager"));
        builder.AddCommand(new PluginCommand(
            "Tools", "_Werkzeuge", services => services.GetRequiredService<ITabService>().OpenSingleAsync<ToolListViewModel>())
        {
            Menu = new MenuPlacement(Id, Order: 100),
            DataKind = ToolService.Kind,
        });
        builder.AddCommand(new PluginCommand(
            "New", "_Neues Werkzeug", services => RecordFormViewModel<Tool>.OpenNewAsync<ToolFormViewModel>(services.GetRequiredService<ITabService>()))
        {
            Menu = new MenuPlacement(Id, Order: 200),
            DataKind = ToolService.Kind,
            IconKey = "Icon.New",
        });
    }
}
