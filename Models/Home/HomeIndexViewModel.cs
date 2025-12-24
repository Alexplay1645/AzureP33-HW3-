using AzureP33.Models.Orm;

namespace AzureP33.Models.Home
{
    public class HomeIndexViewModel
    {
        public String PageTitle { get; set; } = "";
        public HomeIndexFormModel? FormModel { get; set; }
        public LanguagesResponse LanguagesResponse { get; set; } = null!;
    }
}
