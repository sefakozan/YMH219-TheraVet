using System.Threading.Tasks;

namespace TheraVet.UI.Helpers
{
    /// <summary>
    /// OOP Arayüzü: Aktif sekmenin raporlama (PDF/Excel) ve yenileme işlemlerini standartlaştırır.
    /// </summary>
    public interface IExportableView
    {
        string ViewTitle { get; }
        void ExportToPdf();
        void ExportToExcel();
        Task RefreshDataAsync();
    }
}
