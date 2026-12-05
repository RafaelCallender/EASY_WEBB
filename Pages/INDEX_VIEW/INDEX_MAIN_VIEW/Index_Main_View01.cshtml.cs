using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;

namespace EASYPROJECT01.EASY_WEBB.Pages.INDEX_VIEW.INDEX_MAIN_VIEW
{
    public class Index_Main_View01 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        public string[] button_text { get; set; } =
{
                         $"client login",
                         $"user login",
                         $"Admin login",
                         $"go back"
        };
        public string[] button_destinations { get; set; } =
        {
                $"Login_Selection_View01",
                $"Login_Selection_View02",
                $"Login_Selection_View03",
                $"go back"
        };
        public void OnGet()
        {

        }
        public IActionResult OnPostNavigate(string destination)
        {
            return destination switch
            {
                "Login_Selection_View01" => RedirectToPage("/INDEX_VIEW/INDEX_SELECTION_VIEW/Index_Selection_View01"),
                "Login_Selection_View02" => RedirectToPage("/INDEX_VIEW/INDEX_SELECTION_VIEW/Index_Selection_View02"),
                "Login_Selection_View03" => RedirectToPage("/INDEX_VIEW/INDEX_SELECTION_VIEW/Index_Selection_View03"),
                "go back" => RedirectToPage("/Index"),
                _ => NotFound()
            };
        }
    }
}
