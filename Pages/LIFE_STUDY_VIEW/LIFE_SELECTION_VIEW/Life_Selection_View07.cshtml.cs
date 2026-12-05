using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Hosting;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.LIFE_VIEW_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_MANAGER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.AUDIO_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LIFE_STUDY_SERVICES.BOOK_OF_ENOCH;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.AI_SERVICES.AI_TEXT_TO_TEXT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LIFE_STUDY_SERVICES.THE_BOOK_OF_JUBILEES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;
namespace EASYPROJECT01.EASY_WEBB.Pages.LIFE_STUDY_VIEW.LIFE_SELECTION_VIEW
{
    public class Life_Selection_View07 : PageModel
    {

        public string css01 { get; set; } = Web_Template01.ccs01;
        [BindProperty]
        public Life_View_Model01 Life_View_M01 { get; set; } = new Life_View_Model01();
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Audio_Services01 Audio_Serv01 = new Audio_Services01();
        private static string menu_string01 = "Read the TOB\n" +
                                            "Audio book of the TOB\n" +
                                            "Questions about the TOB\n" +
                                             "speech to text thoughts\n" +
                                            "Record thoughts\n";

        public string Content01 { get; set; } = string.Empty;
        private static string[] menu_array01 = menu_string01.Split("\n");
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        private static File_Manger13 File_M13 = new File_Manger13();
        private static string book01 = string.Empty;
        private static File_Servicesr01 File_Serv01 = new File_Servicesr01();
        private static string filepath= File_Helper01.text_files_list[(int)File_Helper01.text_string.mytextfile07].Trim();

/*        public Life_Selection_View07(IWebHostEnvironment environment)
        {
            filepath = Path.Combine(environment.ContentRootPath, "FILES", "TEXT", "mytextfile03.txt");
        }
*/
        public void OnGet()
        {
            OnPost();
            book01 = File_M13.The_Book_of_TOB_pdf;
        }
        private void Read_the_TOB()
        {
            Content01 = book01;
            Life_View_M01.StatusMessage01 = string.Empty;
        }
        private void audio_book_of_the_TOB()
        {
            Life_View_M01.StatusMessage01 = book01;
            Audio_Serv01.text_to_speech_linux01(book01);
        }
        private void questions_about_the_TOB()
        {
            if (Security_Serv01.empty_string(Life_View_M01.input01, out data01[23]) == true)
            {

                Life_View_M01.StatusMessage01 = "not yet developed";
            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[23];
            }

        }
        private void record_thoughts()
        {
            Life_View_M01.StatusMessage01 = "not yet developed";
        }


        public IActionResult OnPost()
        {

            load_default_view();
            LoadOptions();
            if (Security_Serv01.isPicker_selected_web(Life_View_M01.SelectedProject,
            menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();

            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[1];

            }
            return Page();
        }


        private void LoadOptions()
        {
            Life_View_M01.ProjectOptions = new List<SelectListItem>();
            for (int i = 0; i < menu_array01.Length; i++)
            {
                Life_View_M01.ProjectOptions.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = menu_array01[i].Trim()

                    });
            }
        }


        private void Picker01_SelectedIndexChanged()
        {
            switch (menu_array01[int.Parse(Life_View_M01.SelectedProject) - 1].Trim())
            {

                case "Read the TOB":
                    load_default_view();
                    break;
                case "Audio book of the TOB":
                    load_default_view();
                    break;
                case "Questions about the TOB":
                    load_default_view01();
                    break;
                case "record thoughts":
                    load_default_view();
                    break;
                case "speech to text thoughts":
                    load_default_view02();
                    break;
            }
        }
        private void load_Selection_data01()
        {
            string procedure = menu_array01[int.Parse(Life_View_M01.SelectedProject) - 1].Trim();
            switch (procedure)
            {

                case "Read the TOB":
                    _commands.Add(procedure, () => { Read_the_TOB(); return Task.CompletedTask; });
                    break;
                case "Audio book of the TOB":
                    _commands.Add(procedure, () => { audio_book_of_the_TOB(); return Task.CompletedTask; });
                    break;
                case "Questions about the TOB":
                    _commands.Add(procedure, () => { questions_about_the_TOB(); return Task.CompletedTask; });
                    break;
                case "record thoughts":
                    _commands.Add(procedure, () => { record_thoughts(); return Task.CompletedTask; });
                    break;
                    /*  case "speech to text thoughts":
                                 _commands.Add(procedure,speech_to_text_thoughts);
                                 break;*/


            }

        }
        private void load_default_view()
        {
            Life_View_M01.ShowInput01 = false;
            Life_View_M01.ShowInput02 = false;
            Life_View_M01.ShowInput03 = false;
            Life_View_M01.ShowInput04 = false;
        }
        private void load_default_view01()
        {
            Life_View_M01.ShowInput01 = true;
            Life_View_M01.ShowInput02 = false;
            Life_View_M01.ShowInput03 = false;
            Life_View_M01.ShowInput04 = false;

        }
        private void load_default_view02()
        {
            Life_View_M01.ShowInput01 = false;
            Life_View_M01.ShowInput02 = true;
            Life_View_M01.ShowInput03 = true;
            Life_View_M01.ShowInput04 = true;

        }
        private async Task load_Selection01()
        {

            string key = menu_array01[int.Parse(Life_View_M01.SelectedProject) - 1].Trim();
            load_Selection_data01();
            if (_commands.TryGetValue(key, out Func<Task> action))
            {
                await action();
                _commands.Clear();
            }
            else
            {
                Life_View_M01.StatusMessage01 = $"{key} command not found";
            }

        }
        public async Task<IActionResult> OnPostOk()
        {
            LoadOptions();
            if (Security_Serv01.isPicker_selected_web(Life_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();
                await load_Selection01();
                return Page();

            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[1];
                return Page();

            }
        }
        public async Task<IActionResult> OnPostStartSpeeking()
        {

            LoadOptions();
            Picker01_SelectedIndexChanged();
            Life_View_M01.StatusMessage01 = await Audio_Serv01.speech_to_text_start_linux();
            return Page();
        }
        public async Task<IActionResult> OnPostStopRecording()
        {
            LoadOptions();
            Picker01_SelectedIndexChanged();
            Life_View_M01.StatusMessage01 = await Audio_Serv01.speech_to_text_stop_linux();
            return Page();
        }

        public IActionResult OnPostclear()
        {

            LoadOptions();
            Picker01_SelectedIndexChanged();
            Life_View_M01.StatusMessage01 = string.Empty;
            return Page();
        }

        public IActionResult OnPostBack()
        {
            return RedirectToPage("/LIFE_STUDY_VIEW/LIFE_MAIN_VIEW/Life_Main_View01");
        }
    }
}
