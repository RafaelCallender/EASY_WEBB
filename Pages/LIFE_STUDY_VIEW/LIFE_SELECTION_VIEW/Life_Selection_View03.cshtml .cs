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
    public class Life_Selection_View03 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        [BindProperty]
        public string Content01 { get; set; } = string.Empty;
        public Life_View_Model01 Life_View_M01 { get; set; } = new Life_View_Model01();
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Audio_Services01 Audio_Serv01 = new Audio_Services01();
        private static string menu_string = "Read the Jubilees\n" +
                                              "Audio book of the Jubilees\n" +
                                              "Questions about the Jubilees\n" +
                                              "write your thoughts\n" +
                                              "speech to text thoughts\n" +
                                              "listen to past recorded thoughts\n" +
                                              "read past recorded thoughts\n";



        private static string[] menu_array01 = menu_string.Split("\n");
        private static The_Book_Of_Jubilees01 The_Book_Of_Jubilee = new The_Book_Of_Jubilees01();
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        private static File_Servicesr01 File_Serv01 = new File_Servicesr01();
        private static string filepath = File_Helper01.text_files_list[(int)File_Helper01.text_string.mytextfile03].Trim();
        private static string book01 = string.Empty;
        private static bool bool01 = false;

        public void OnGet()
        {
            OnPost();

        }
        private void Read_the_Jubilees()
        {
            Content01 = book01;
            Life_View_M01.StatusMessage01 = string.Empty;
        }
        private async Task audio_book_of_the_Jubilees()
        {
            Content01 = book01;
            await Audio_Serv01.text_to_speech_linux01(book01);
            Life_View_M01.StatusMessage01 = string.Empty;
        }
        private void LoadOptions()
        {
            Life_View_M01.Pickerlabel01 = "select project";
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

        private void questions_about_the_Jubilees()
        {
            if (Security_Serv01.empty_string(Life_View_M01.input01, out data01[23]) == true)
            {
                if (File_Serv01.write_to_texfile01(filepath, Life_View_M01.input01, out data01[24]) == true)
                {
                    Life_View_M01.StatusMessage01 = "not yet developed";
                }
                else
                {
                    Life_View_M01.StatusMessage01 = data01[24];
                }
            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[23];
            }

        }
        private void write_your_thoughts()
        {
            if (Security_Serv01.empty_string(Life_View_M01.input01, out data01[23]) == true)
            {
                if (File_Serv01.write_to_texfile01(filepath, Life_View_M01.input01, out data01[24]) == true)
                {
                    Life_View_M01.StatusMessage01 = data01[24];
                }
                else
                {
                    Life_View_M01.StatusMessage01 = data01[24];
                }
            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[23];
            }

        }
        private async Task listen_to_past_recorded_thoughts()
        {
            if (File_Serv01.Read_Document01(filepath, out data01[50]) == true)
            {
                await Audio_Serv01.text_to_speech_linux01(data01[50]);
                Life_View_M01.StatusMessage01 = data01[50];

            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[50];
            }

        }
        private void read_past_recorded_thoughts()
        {
            if (File_Serv01.Read_Document01(filepath, out data01[50]) == true)
            {
                Life_View_M01.StatusMessage01 = data01[50];
            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[50];
            }
        }
        private void speech_to_text_thoughts()
        {
            if (bool01 == true)
            {
                if (File_Serv01.write_to_texfile01(filepath, Life_View_M01.input01, out data01[24]) == true)
                {
                    Life_View_M01.StatusMessage01 = data01[24];
                }
                else
                {
                    Life_View_M01.StatusMessage01 = data01[24];
                }
            }
            else
            {
                Life_View_M01.StatusMessage01 = "please click start speeking";
            }
        }
        public IActionResult OnPost()
        {
            LoadOptions();
            load_default_view();
            book01 = The_Book_Of_Jubilee.read_full_book_text();
            Life_View_M01.TitleLabel01 = "book of the Jubilees";
            Life_View_M01.SubTitleLabel01 = "King James Version";
            if (Security_Serv01.isPicker_selected_web(Life_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();
            }
            else
            {
                Life_View_M01.StatusMessage01 = data01[1];

            }

            return Page();
        }


        private void Picker01_SelectedIndexChanged()
        {
            switch (menu_array01[int.Parse(Life_View_M01.SelectedProject) - 1].Trim())
            {

                case "Read the Jubilees":
                    load_default_view();
                    Life_View_M01.StatusMessage01 = string.Empty;
                    break;
                case "Audio book of the Jubilees":
                    load_default_view();
                    Life_View_M01.StatusMessage01 = string.Empty;
                    break;
                case "Questions about the Jubilees":
                    load_default_view01();
                    Life_View_M01.StatusMessage01 = string.Empty;
                    Life_View_M01.label01 = "whats your question";
                    break;
                case "write your thoughts":
                    load_default_view01();
                    Life_View_M01.StatusMessage01 = string.Empty;
                    Life_View_M01.label01 = "thoughts?";
                    break;
                case "speech to text thoughts":
                    load_default_view02();
                    Life_View_M01.StatusMessage01 = "im all ears, click play please";
                    break;
                case "listen to past recorded thoughts":
                    load_default_view();
                    Life_View_M01.StatusMessage01 = string.Empty;
                    break;
                case "read past recorded thoughts":
                    load_default_view();
                    Life_View_M01.StatusMessage01 = string.Empty;
                    break;

            }
        }
        private void load_Selection_data01()
        {
            string procedure = menu_array01[int.Parse(Life_View_M01.SelectedProject) - 1].Trim();
            switch (procedure)
            {

                case "Read the Jubilees":
                    _commands.Add(procedure, () => { Read_the_Jubilees(); return Task.CompletedTask; });
                    break;
                case "Audio book of the Jubilees":
                    _commands.Add(procedure, () => { audio_book_of_the_Jubilees(); return Task.CompletedTask; });
                    break;
                case "Questions about the Jubilees":
                    _commands.Add(procedure, () => { questions_about_the_Jubilees(); return Task.CompletedTask; });
                    break;
                case "write your thoughts":
                    _commands.Add(procedure, () => { write_your_thoughts(); return Task.CompletedTask; });
                    break;
                case "speech to text thoughts":
                    _commands.Add(procedure, () => { speech_to_text_thoughts(); return Task.CompletedTask; });
                    break;
                case "listen to past recorded thoughts":
                    _commands.Add(procedure, () => { listen_to_past_recorded_thoughts(); return Task.CompletedTask; });
                    break;
                case "read past recorded thoughts":
                    _commands.Add(procedure, () => { read_past_recorded_thoughts(); return Task.CompletedTask; });
                    break;

            }

        }
        private void load_default_view()
        {
            Life_View_M01.ShowInput01 = false;
            Life_View_M01.ShowInput02 = false;
            Life_View_M01.ShowInput03 = false;
            Life_View_M01.ShowInput04 = false;
            Life_View_M01.ShowInput05 = false;
        }
        private void load_default_view01()
        {
            Life_View_M01.ShowInput01 = true;
            Life_View_M01.ShowInput02 = false;
            Life_View_M01.ShowInput03 = false;
            Life_View_M01.ShowInput04 = false;
            Life_View_M01.ShowInput05 = false;

        }
        private void load_default_view02()
        {
            Life_View_M01.ShowInput01 = false;
            Life_View_M01.ShowInput02 = false;
            Life_View_M01.ShowInput03 = true;
            Life_View_M01.ShowInput04 = true;
            Life_View_M01.ShowInput05 = true;

        }
        private void load_default_view03()
        {
            Life_View_M01.ShowInput01 = false;
            Life_View_M01.ShowInput02 = true;
            Life_View_M01.ShowInput03 = false;
            Life_View_M01.ShowInput04 = false;
            Life_View_M01.ShowInput05 = false;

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
        public IActionResult OnPostOk()
        {
            LoadOptions();
            if (Security_Serv01.isPicker_selected_web(Life_View_M01.SelectedProject, menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();
                load_Selection01();
                return Page();
            }
            else
            {
                Picker01_SelectedIndexChanged();
                Life_View_M01.StatusMessage01 = data01[1];
                return Page();
            }
        }
        public async Task<IActionResult> OnPostStartSpeeking()
        {

            LoadOptions();
            Picker01_SelectedIndexChanged();
            data01[30] = await Audio_Serv01.speech_to_text_start_linux();
            Life_View_M01.StatusMessage01 = await Audio_Serv01.speech_to_text_start_linux();
            return Page();
        }
        public async Task<IActionResult> OnPostStopRecording()
        {
            LoadOptions();
            Picker01_SelectedIndexChanged();
            if (Security_Serv01.empty_string(data01[30], out data01[23]) == true)
            {
                bool01 = true;
                Life_View_M01.StatusMessage01 = await Audio_Serv01.speech_to_text_stop_linux();
                return Page();
            }
            else
            {
                bool01 = false;
                Life_View_M01.StatusMessage01 = data01[23];
                return Page();
            }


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