using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE; 
namespace EASYPROJECT01.EASY_WEBB.Pages.TEST_VIEW.TEST_MAIN_VIEW
{
    public class Test_Main_View01 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        public string[] button_text { get; set; } =
        {

                                            $"random test",
                             
                                            $"go back"

        };
        public string[] button_destinations { get; set; } =
        {
                $"Test_Selection_View01",
          
                $"go back"
        };
        public void OnGet()
        {

        }
        public IActionResult OnPostNavigate(string destination)
        {
            return destination switch
            {

                "Test_Selection_View01" => RedirectToPage("/TEST_VIEW/TEST_SELECTION_VIEW/Test_Selection_View01"),

                "go back"  =>  RedirectToPage("/SELECT_VIEW/SELECT_MAIN_VIEW/Select_Main_View01"),
                _ => NotFound()
            };
        }
    }
}
