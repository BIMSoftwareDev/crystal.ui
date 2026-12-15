using Crystal.UI.Controls;
using Prism.Mvvm;
using System.Collections.ObjectModel;

namespace Crystal.UI.Demo.ViewModels
{
    public sealed record ServiceItem(
        string Id,
        string Name,
        string Owner,
        string Status,
        CrystalBadgeVariant StatusVariant,
        string Memory);

    public class ListViewViewModel : BindableBase
    {
        public ObservableCollection<ServiceItem> Services { get; } =
        [
            new("SRV-01", "API Gateway", "Платформа", "Running", CrystalBadgeVariant.Success, "240 MB"),
            new("SRV-02", "Auth Service", "Безопасность", "Running", CrystalBadgeVariant.Success, "185 MB"),
            new("SRV-03", "Billing Worker", "Финансы", "Warning", CrystalBadgeVariant.Warning, "612 MB"),
            new("SRV-04", "Report Exporter", "Аналитика", "Completed", CrystalBadgeVariant.Done, "94 MB"),
            new("SRV-05", "Legacy Sync", "Интеграции", "Stopped", CrystalBadgeVariant.Destructive, "0 MB"),
            new("SRV-06", "Search Indexer", "Платформа", "Idle", CrystalBadgeVariant.Secondary, "320 MB")
        ];
    }
}