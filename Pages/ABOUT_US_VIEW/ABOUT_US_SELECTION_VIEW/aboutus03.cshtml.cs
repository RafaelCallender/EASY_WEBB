using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.ABOUT_VIEW_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;
namespace EASYPROJECT01.EASY_WEBB.Pages.ABOUT_US_VIEW.ABOUT_US_SELECTION_VIEW
{
    public class aboutus03 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        public About_View_Model01 About_View_M01 { get; set; } = new About_View_Model01();
        private static File_Manger02 File_M02 = new File_Manger02();
        private static string menu_string01 = $"application\n"

        ;
        private static string[] menu_array01 = menu_string01.Split("\n");
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        public void OnGet()
        {
            OnPost();
        }
        private void load_Selection_data01()
        {
            string procedure = menu_array01[int.Parse(About_View_M01.SelectedProject)].Trim();
            switch (procedure)
            {
                case "application":
                    _commands.Add(procedure, () => { application(); return Task.CompletedTask; });
                    break;
            }
        }
        private void application()
        {
            About_View_M01.label01 = "not yet developed";
        }

        private void load_default_view()
        {
            About_View_M01.ShowInput01 = false;
            About_View_M01.ShowInput02 = false;
            About_View_M01.ShowInput03 = false;
            About_View_M01.ShowInput04 = false;



        }
        private void load_default_view01()
        {
            About_View_M01.ShowInput01 = true;
            About_View_M01.ShowInput02 = false;
            About_View_M01.ShowInput03 = false;
            About_View_M01.ShowInput04 = false;



        }
        private void load_default_view02()
        {
            About_View_M01.ShowInput01 = true;
            About_View_M01.ShowInput02 = true;
            About_View_M01.ShowInput03 = true;
            About_View_M01.ShowInput04 = true;



        }
        public IActionResult OnPost()
        {

            LoadOptions();
            load_default_view();
            if (Security_Serv01.isPicker_selected_web(About_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {

                Picker01_SelectedIndexChanged();

            }
            else
            {
                About_View_M01.StatusMessage04 = data01[1];

            }
            return Page();
        }


        private void LoadOptions()
        {

            About_View_M01.ProjectOptions = new List<SelectListItem>();
            for (int i = 0; i < menu_array01.Length; i++)
            {
                About_View_M01.ProjectOptions.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = menu_array01[i].Trim()
                    });
            }
        }

        private void Picker01_SelectedIndexChanged()
        {
            switch (menu_array01[int.Parse(About_View_M01.SelectedProject) - 1].Trim())
            {

                case "application":
                    load_default_view();
                    break;

                default:
                    load_default_view();
                    break;
            }
        }

        private async Task load_Selection01()
        {

            string key = menu_array01[int.Parse(About_View_M01.SelectedProject) - 1].Trim();
            load_Selection_data01();
            if (_commands.TryGetValue(key, out Func<Task> action))
            {
                await action();
                _commands.Clear();
            }
            else
            {
                About_View_M01.StatusMessage01 = $"{key} command not found";
            }

        }
        public async Task<IActionResult> OnPostOk()
        {
            LoadOptions();
            if (Security_Serv01.isPicker_selected_web(About_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();
                load_Selection01();
                return Page();
            }
            else
            {
                Picker01_SelectedIndexChanged();
                About_View_M01.StatusMessage01 = data01[1];
                return Page();
            }

        }

        public IActionResult OnPostBack()
        {

            return RedirectToPage("/ABOUT_US_VIEW/ABOUT_US_MAIN_VIEW/About_Main_View01");
        }
    }
}
