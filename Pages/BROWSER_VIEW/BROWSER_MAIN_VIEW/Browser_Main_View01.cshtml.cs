using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;
namespace EASYPROJECT01.EASY_WEBB.Pages.BROWSER_VIEW.BROWSER_MAIN_VIEW
{
    public class Browser_Main_View01 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;

        public string[] button_text { get; set; } =
        {
            "turboscribe",
            "go back"
        };

        public string[] button_destinations { get; set; } =
        {
            "turboscribe",
            "go back"
        };

        public void OnGet()
        {

        }

        public IActionResult OnPostNavigate(string destination)
        {
            return destination switch
            {
                "turboscribe" => RedirectToPage("/BROWSER_VIEW/BROWSER_SELECTION_VIEW/Browser_Selection_View01"),
                "go back" =>  RedirectToPage("/SELECT_VIEW/SELECT_MAIN_VIEW/Select_Main_View01"),
                _ => NotFound()
            };
        }
    }
}

