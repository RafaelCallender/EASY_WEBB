using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.INDEX_VIEW_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SQL.SQL_SERVICES.SQL_ADMIN_SERVICES;
namespace EASYPROJECT01.EASY_WEBB.Pages.INDEX_VIEW.INDEX_SELECTION_VIEW
{
    public class Index_Selection_View03 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        [BindProperty]
        public Index_View_Model01 Index_View_M01 { get; set; } = new Index_View_Model01();
        private static Sql_Admin_Services01 Sql_Admin_Serv01 = new Sql_Admin_Services01();
        private string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static string menu_string01 = $"Admin login\n";
        private static string[] menu_array01 = menu_string01.Split("\n", StringSplitOptions.RemoveEmptyEntries);
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        private static int counter01 = 0;
        private static bool bool01 = false;
        public void OnGet()
        {
            OnPost();
        }

        public IActionResult OnPost()
        {
            LoadOptions();
            load_default_view();
            if (Security_Serv01.isPicker_selected_web(Index_View_M01.SelectedProject,
            menu_array01, out data01[1]) == true)
            {

                Picker01_SelectedIndexChanged();

            }
            else
            {

                Index_View_M01.StatusMessage01 = data01[1];

            }
            return Page();
        }
        private void LoadOptions()
        {

            Index_View_M01.ProjectOptions = new List<SelectListItem>();
            for (int i = 0; i < menu_array01.Length; i++)
            {
                Index_View_M01.ProjectOptions.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = menu_array01[i].Trim()
                    });
            }
        }
        private void load_Selection_data01()
        {

            string procedure = menu_array01[int.Parse(Index_View_M01.SelectedProject) - 1].Trim();
            switch (procedure)
            {
                case "Admin login":
                    _commands.Add(procedure, () => { find_admin_username_password(); return Task.CompletedTask; });
                    break;
            }
        }
        private void find_admin_username_password()
        {
            if (Security_Serv01.empty_string(Index_View_M01.input01, out data01[24]) == true)
            {

                counter01++;
            }
            else
            {
                counter01--;
                Index_View_M01.StatusMessage02 = $"{data01[24]}\n";
            }
            if (Security_Serv01.empty_string(Index_View_M01.input02, out data01[25]) == true)
            {

                counter01++;
            }
            else
            {
                counter01--;
                Index_View_M01.StatusMessage03 = $"{data01[25]}\n";
            }
            if (counter01 == 2)
            {
                bool01 = true;
                /*   if (Sql_Admin_Serv01.find_admin_username_password(Index_View_M01.input01, Index_View_M01.input02, out data01[26]) == true)
                   {
                       RedirectToPage("/SELECT_VIEW/SELECT_MAIN_VIEW/Select_Main_View01");
                       Index_View_M01.StatusMessage03 = data01[26];
                   }
                   else
                   {
                       Index_View_M01.StatusMessage03 = data01[26];

                   }*/
            }
            else
            {
                bool01 = false;
                Index_View_M01.StatusMessage03 = "fix errors please";
            }
        }
        private void Picker01_SelectedIndexChanged()
        {
            switch (menu_array01[int.Parse(Index_View_M01.SelectedProject) - 1].Trim())
            {
                case "Admin login":
                    Index_View_M01.label01 = "Username";
                    Index_View_M01.label02 = "Password";
                    load_default_view03();
                    break;
                default:
                    load_default_view();
                    break;
            }
        }

        private void load_default_view()
        {
            Index_View_M01.ShowInput01 = false;
            Index_View_M01.ShowInput02 = false;
        }
        private void load_default_view01()
        {
            Index_View_M01.ShowInput01 = true;
            Index_View_M01.ShowInput02 = false;
        }
        private void load_default_view02()
        {
            Index_View_M01.ShowInput01 = false;
            Index_View_M01.ShowInput02 = true;
        }
        private void load_default_view03()
        {
            Index_View_M01.ShowInput01 = true;
            Index_View_M01.ShowInput02 = true;
        }

        private async void load_Selection01()
        {

            string key = menu_array01[int.Parse(Index_View_M01.SelectedProject) - 1].Trim();
            load_Selection_data01();
            if (_commands.TryGetValue(key, out Func<Task> action))
            {
                await action();
                _commands.Clear();
            }
            else
            {
                Index_View_M01.StatusMessage01 = $"{key} command not found";
            }

        }
        public async Task<IActionResult> OnPostOk()
        {
            LoadOptions();
            if (Security_Serv01.isPicker_selected_web(Index_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {

                Picker01_SelectedIndexChanged();
                 load_Selection01();
                if (bool01 == true)
                {
                    return RedirectToPage("/SELECT_VIEW/SELECT_MAIN_VIEW/Select_Main_View01");
                }
                else
                {
                    return Page();

                }
            }
            else
            {
                Index_View_M01.StatusMessage01 = data01[1];
                return Page();

            }
        }
        public IActionResult OnPostBack()
        {
            return RedirectToPage("/INDEX_VIEW/INDEX_MAIN_VIEW/Index_Main_View01");
        }
    }
}
