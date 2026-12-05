using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.MOVIES_VIEW_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.VIDEO.VIDEO_SERVICES;

namespace EASYPROJECT01.EASY_WEBB.Pages.MOVIES_VIEW.MOVIES_SELECTION_VIEW
{
    public class Movies_Selection_View01 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        [BindProperty]
        public Movies_View_Model01 Movies_View_M01 { get; set; } = new Movies_View_Model01();
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static string menu_string01 = "list all movies\n" +
                                               "find_movies\n" +
                                               "transfere movie files\n" +
                                                "admin movie files\n" +
                                                "select_movies\n"


        ;
        private static string[] menu_array01 = menu_string01.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        private static File_Servicesr01 File_S01 = new File_Servicesr01();
        public string SelectedVideoUrl { get; set; } = string.Empty;
        public string SelectedVideoTitle { get; set; } = string.Empty;
        public string SelectedVideoContentType { get; set; } = string.Empty;
        [BindProperty]
        public string SelectedVideoFileName { get; set; } = string.Empty;
        private static string[] files = Directory.GetFiles(File_Helper01.movieDirectory);
        private static string fileName = string.Empty;

        public void OnGet()
        {
            OnPost();

        }
        private void Picker01_SelectedIndexChanged()
        {
            switch (menu_array01[int.Parse(Movies_View_M01.SelectedProject) - 1].Trim())
            {
                case "list all movies":
                    load_default_view();
                    break;
                case "find_movies":
                    Movies_View_M01.label01 = "Search Movies";
                    load_default_view01();
                    break;
                case "transfere movie files":
                    load_default_view();
                    break;
                case "admin movie files":
                    load_default_view();
                    break;

                case "select_movies":
                    load_default_view05();
                    break;
                default:
                    load_default_view();
                    break;
            }
        }

        private void load_default_view()
        {
            Movies_View_M01.ShowInput01 = false;
            Movies_View_M01.ShowInput02 = false;
            Movies_View_M01.ShowInput03 = false;
            Movies_View_M01.ShowInput04 = false;
        }
        private void load_default_view01()
        {
            Movies_View_M01.ShowInput01 = true;
            Movies_View_M01.ShowInput02 = false;
            Movies_View_M01.ShowInput03 = true;
            Movies_View_M01.ShowInput04 = false;
        }
        private void load_default_view02()
        {
            Movies_View_M01.ShowInput01 = true;
            Movies_View_M01.ShowInput02 = true;
            Movies_View_M01.ShowInput03 = false;
            Movies_View_M01.ShowInput04 = false;
        }
        private void load_default_view03()
        {
            Movies_View_M01.ShowInput01 = true;
            Movies_View_M01.ShowInput02 = true;
            Movies_View_M01.ShowInput03 = true;
            Movies_View_M01.ShowInput04 = false;
        }
        private void load_default_view04()
        {
            Movies_View_M01.ShowInput01 = false;
            Movies_View_M01.ShowInput02 = true;
            Movies_View_M01.ShowInput03 = false;
            Movies_View_M01.ShowInput04 = false;
        }
        private void load_default_view05()
        {
            Movies_View_M01.ShowInput01 = false;
            Movies_View_M01.ShowInput02 = true;
            Movies_View_M01.ShowInput03 = true;
            Movies_View_M01.ShowInput04 = false;
        }

        public IActionResult OnPost()
        {
            Movies_View_M01.Pickerlabel01 = "select project";
            Movies_View_M01.Pickerlabel02 = "select movie";
            LoadOptions();
            LoadOptions01();
            load_default_view();
            if (Security_Serv01.isPicker_selected_web(Movies_View_M01.SelectedProject,
            menu_array01, out data01[1]) == true)
            {

                Picker01_SelectedIndexChanged();

            }
            else
            {
                Movies_View_M01.StatusMessage01 = data01[1];

            }
            return Page();
        }


        private void LoadOptions()
        {
            Movies_View_M01.Pickerlabel01 = "select project";
            Movies_View_M01.ProjectOptions = new List<SelectListItem>();
            for (int i = 0; i < menu_array01.Length; i++)
            {
                Movies_View_M01.ProjectOptions.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = menu_array01[i].Trim()

                    });
            }
        }
        private void LoadOptions01()
        {
            Movies_View_M01.Pickerlabel02 = "select movie";
            Movies_View_M01.ProjectOptions01 = new List<SelectListItem>();
            for (int i = 0; i < files.Length; i++)
            {
                Movies_View_M01.ProjectOptions01.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = files[i].Trim()

                    });
            }
        }


        private void load_Selection_data01()
        {
            string procedure = menu_array01[int.Parse(Movies_View_M01.SelectedProject) - 1].Trim();
            switch (procedure)
            {
                case "list all movies":
                    _commands[procedure] = () => { list_all_movies(); return Task.CompletedTask; };
                    break;
                case "find_movies":
                    _commands[procedure] = () => { find_movies(); return Task.CompletedTask; };
                    break;
                case "transfere movie files":
                    _commands[procedure] = () => { transfere_files_from_directory(); return Task.CompletedTask; };
                    break;
                case "admin movie files":
                    _commands[procedure] = () => { admin_files_from_directory(); return Task.CompletedTask; };
                    break;

                case "select_movies":
                    _commands[procedure] = () => { select_movies(); return Task.CompletedTask; };
                    break;

            }
        }
        private void transfere_files_from_directory()
        {

             Movies_View_M01.StatusMessage01 = File_S01.transfere_files_from_directory(File_Manger01.Admin_text05.Trim(), File_Helper01.MoviesDirectory01_LocalApplicationData.Trim());
           // Movies_View_M01.StatusMessage01 = $"from: {File_Manger01.Admin_text05.Trim()}\n" + $"to: {File_Helper01.MoviesDirectory01_LocalApplicationData}";
        }
        private void admin_files_from_directory()
        {
            // Movies_View_M01.StatusMessage01 = File_S01.transfere_files_from_directory(File_Manger01.Admin_text05.Trim(), File_Helper01.MoviesDirectory01_LocalApplicationData.Trim());
            Movies_View_M01.StatusMessage01 = $"from: {File_Manger01.Admin_text05.Trim()}\n" + $"to: {File_Helper01.MoviesDirectory01_LocalApplicationData}";
        }
        private void list_all_movies()
        {

            foreach (string file in files)
            {
                data01[20] += $"{Path.GetFileName(file)}\n";

            }
            Movies_View_M01.StatusMessage01 = data01[20];
        }
        private void select_movies()
        {
            if (Security_Serv01.isPicker_selected_web(Movies_View_M01.SelectedProject01, files, out data01[23]) == true)
            {
                fileName = files[int.Parse(Movies_View_M01.SelectedProject01) - 1].Trim();
                SelectedVideoTitle = Path.GetFileNameWithoutExtension(fileName);
                Movies_View_M01.label02 = SelectedVideoTitle;
                SelectedVideoUrl = Url.Page(
                    pageName: null,
                    pageHandler: "Video",
                    values: new { fileName })
                    ?? throw new InvalidOperationException("Could not generate the video URL.");
                Movies_View_M01.StatusMessage03 = $"Video ready: {SelectedVideoUrl}";
            }
            else
            {
                Movies_View_M01.StatusMessage03 = data01[23];
            }
        }

        private void find_movies()
        {
            if (Security_Serv01.empty_string(Movies_View_M01.input01, out data01[23]) == true)
            {
                if (File_S01.find_files(File_Helper01.movieDirectory, Movies_View_M01.input01, out data01[24]) == true)
                {
                    fileName = data01[24].Trim();
                    SelectedVideoFileName = Path.GetFileName(fileName);
                    SelectedVideoTitle = Path.GetFileNameWithoutExtension(fileName);
                    Movies_View_M01.label02 = SelectedVideoTitle;
                    SelectedVideoUrl = Url.Page(
                        pageName: null,
                        pageHandler: "Video",
                        values: new { fileName })
                        ?? throw new InvalidOperationException("Could not generate the video URL.");
                    Movies_View_M01.StatusMessage03 = $"Video ready: {SelectedVideoUrl}";
                }
                else
                {
                    Movies_View_M01.StatusMessage03 = data01[24];
                }
            }
            else
            {
                Movies_View_M01.StatusMessage03 = data01[23];
            }
        }
        private async Task load_Selection01()
        {

            string key = menu_array01[int.Parse(Movies_View_M01.SelectedProject) - 1].Trim();
            load_Selection_data01();
            if (_commands.TryGetValue(key, out Func<Task> action))
            {
                await action();
                _commands.Clear();
            }
            else
            {
                Movies_View_M01.StatusMessage01 = $"{key} command not found";
            }

        }
        public async Task<IActionResult> OnPostOk()
        {
            LoadOptions();
            LoadOptions01();
            if (Security_Serv01.isPicker_selected_web(Movies_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {

                Picker01_SelectedIndexChanged();
                await load_Selection01();

            }
            else
            {
                Movies_View_M01.StatusMessage01 = data01[1];
            }
            return Page();
        }

        public IActionResult OnPostBack()
        {
            return RedirectToPage("/MOVIES_VIEW/MOVIES_MAIN_VIEW/Movies_Main_View01");
        }
    }
}
