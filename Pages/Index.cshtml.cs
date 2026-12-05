using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;
namespace EASYPROJECT01.EASY_WEBB.Pages
{
    public class Index : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;

        public string[] button_text { get; set; } =
{
               "Easy Callender"
            };
        public string[] button_destinations { get; set; } =
        {
                "Easy_Callender"
                 };
        public void OnGet()
        {

        }
        public IActionResult OnPostNavigate(string destination)
        {
            return destination switch
            {
                "Easy_Callender" => RedirectToPage("/INDEX_VIEW/INDEX_MAIN_VIEW/Index_Main_View01"),
                  _ => NotFound()
            };
        }


    }

}

