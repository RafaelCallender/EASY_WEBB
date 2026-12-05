using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.AI_SERVICES.AI_TEXT_TO_TEXT;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LANGUAGE.LANGUAGE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.LANGUAGE.LANGUAGE_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.SECURITY_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.FILES.FILE_HELPER;
using EASYPROJECT01.EASY_CALLENDER01.MODEL.WEB_MODEL.TRANSLATE_VIEW_MODEL;
using EASYPROJECT01.EASY_CALLENDER01.SERVICES.AUDIO_SERVICES;
using EASYPROJECT01.EASY_CALLENDER01.TEMPLATE.WEB_TEMPLATE;

namespace EASYPROJECT01.EASY_WEBB.Pages.TRANSLATE_VIEW.TRANSLATE_SELECTION_VIEW
{
    public class Translate_Selection_View01 : PageModel
    {
        public string css01 { get; set; } = Web_Template01.ccs01;
        [BindProperty]
        public Translate_View_Model01 Translate_View_M01 { get; set; } = new Translate_View_Model01();
        private static string[] data01 = new string[100];
        private static Security_Services01 Security_Serv01 = new Security_Services01();
        private static Language_Services01 Language_Serv01 = new Language_Services01();
        private static Language_Helper01 Language_H01 = new Language_Helper01();
        private Dictionary<string, Func<Task>> _commands = new Dictionary<string, Func<Task>>(StringComparer.OrdinalIgnoreCase);
        private static string menu_string01 =
        $"Tranlate_Text\n" +
           $"Tranlate_Text 01\n" +
       $"Batch_Translation\n" +
       $"Translate_JSON\n" +
       $"Translate_HTML\n" +
       $"Detect_Language\n" +
       $"Translate text to voice\n" +
       $"Supported_languages\n";

        private static string[] menu_array01 = menu_string01.Split("\n");
        private static int counter01 = 0;
        private static Audio_Services01 Audio_Serv01 = new Audio_Services01();
        private static string[] array01 = Language_H01.language.ToArray();
        public void OnGet()
        {
            OnPost();

        }

        private void Picker01_SelectedIndexChanged()
        {
            switch (menu_array01[int.Parse(Translate_View_M01.SelectedProject) - 1].Trim())
            {
                case "Tranlate_Text":
                    Translate_View_M01.label01 = "Text";
                    load_default_view03();
                    break;
                case "Tranlate_Text 01":
                    Translate_View_M01.label01 = "Text";
                    load_default_view03();
                    break;
                case "Batch_Translation":
                    Translate_View_M01.label01 = "Past Batch";
                    load_default_view03();
                    break;
                case "Translate_JSON":
                    Translate_View_M01.label01 = "Past json";
                    load_default_view03();
                    break;
                case "Translate_HTML":
                    Translate_View_M01.label01 = "Past html";
                    load_default_view03();
                    break;
                case "Detect_Language":
                    Translate_View_M01.label01 = "Text";
                    load_default_view01();
                    break;
                case "Supported_languages":
                    load_default_view();
                    break;
                case "Translate text to voice":
                    load_default_view03();
                    break;
                default:
                    load_default_view();
                    break;

            }
        }


        public IActionResult OnPost()
        {

            LoadOptions();
            LoadOptions01();
            load_default_view();
            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject,
            menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();


            }
            else
            {
                Translate_View_M01.StatusMessage01 = data01[1];

            }

            return Page();
        }


        private void LoadOptions()
        {
            Translate_View_M01.ProjectOptions = new List<SelectListItem>();
            for (int i = 0; i < menu_array01.Length; i++)
            {
                Translate_View_M01.ProjectOptions.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = menu_array01[i].Trim()

                    });
            }
        }
        private void LoadOptions01()
        {


            Translate_View_M01.ProjectOptions01 = new List<SelectListItem>();
            for (int i = 0; i < array01.Length; i++)
            {
                Translate_View_M01.ProjectOptions01.Add(
                    new SelectListItem
                    {
                        Value = (i + 1).ToString(),
                        Text = array01[i].Trim()

                    });
            }
        }


        private void load_Selection_data01()
        {
            string procedure = menu_array01[int.Parse(Translate_View_M01.SelectedProject) - 1].Trim();
            switch (procedure)
            {

                case "Tranlate_Text":
                    _commands.Add(procedure, () => { Tranlate_Text(); return Task.CompletedTask; });
                    break;
                case "Tranlate_Text 01":
                    _commands.Add(procedure, () => { Tranlate_Text(); return Task.CompletedTask; });
                    break;
                case "Batch_Translation":

                    _commands.Add(procedure, () => { Batch_Translation(); return Task.CompletedTask; });
                    break;
                case "Translate_JSON":

                    _commands.Add(procedure, () => { Translate_JSON(); return Task.CompletedTask; });
                    break;
                case "Translate_HTML":

                    _commands.Add(procedure, () => { Translate_HTML(); return Task.CompletedTask; });
                    break;
                case "Detect_Language":

                    _commands.Add(procedure, () => { Detect_Language(); return Task.CompletedTask; });
                    break;
                case "Supported_languages":

                    _commands.Add(procedure, () => { Supported_languages(); return Task.CompletedTask; });
                    break;
                case "Translate text to voice":
                    _commands.Add(procedure, () => { Translate_text_to_voice(); return Task.CompletedTask; });
                    break;

            }
        }
        private async void Translate_text_to_voice()
        {

            counter01 = 0;
            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject01, menu_array01, out data01[23]) == true)
            {
                counter01++;
            }
            else
            {
                counter01--;

                Translate_View_M01.StatusMessage01 = $"{data01[23]}\n";
            }
            if (Security_Serv01.empty_string(Translate_View_M01.input01, out data01[24]) == true)
            {

                counter01++;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage01 = $"{data01[24]}\n";
            }
            if (counter01 == 2)
            {
                var res = await Security_Serv01.is_connected_to_netwrok_linux();
                if (res.success == true)
                {
                    try
                    {
                        string lang01 = await Language_Serv01.Tranlate_Text(Language_H01.code[int.Parse(Translate_View_M01.SelectedProject01) - 1], Translate_View_M01.input01.Trim());
                        Translate_View_M01.StatusMessage03 = lang01;
                         Audio_Serv01.text_to_speech_linux01(lang01);

                    }
                    catch (Exception exception)
                    {
                        Translate_View_M01.StatusMessage03 = $"Translation failed: {exception.Message}";
                    }
                }
                else
                {
                    Translate_View_M01.StatusMessage03 = res.output;
                }
            }
            else
            {
                Translate_View_M01.StatusMessage03 = $"fix the errors\n";

            }
        }
        private async void Batch_Translation()
        {
            counter01 = 0;
            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject01, menu_array01, out data01[23]) == true)
            {
                counter01++;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage01 = $"{data01[23]}\n";
            }
            if (Security_Serv01.empty_string(Translate_View_M01.input01, out data01[24]) == true)
            {
                counter01++;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage01 = $"{data01[24]}\n";
            }
            if (counter01 == 2)
            {
                var res = await Security_Serv01.is_connected_to_netwrok_linux();
                if (res.success == true)
                {
                    try
                    {
                        //  string lang01 = await Language_Serv01.Batch_Translation(Translate_View_M01.input01.Trim(), Language_H01.code[int.Parse(Translate_View_M01.SelectedProject01) - 1]);
                        //  Translate_View_M01.StatusMessage01 = lang01;
                        Translate_View_M01.StatusMessage01 = "not yet developed";


                    }
                    catch (Exception exception)
                    {
                        Translate_View_M01.StatusMessage01 = $"Translation failed: {exception.Message}";
                    }
                }
                else
                {
                    Translate_View_M01.StatusMessage01 = res.output;
                }
            }
            else
            {
                Translate_View_M01.StatusMessage01 = $"fix the errors\n";

            }
        }
        private async void Translate_JSON()
        {
            counter01 = 0;
            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject01, menu_array01, out data01[23]) == true)
            {
                counter01++;
            }
            else
            {
                counter01--;

                Translate_View_M01.StatusMessage01 = $"{data01[23]}\n";
            }
            if (Security_Serv01.empty_string(Translate_View_M01.input01, out data01[24]) == true)
            {

                counter01++;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage01 = $"{data01[24]}\n";
            }
            if (counter01 == 2)
            {
                var res = await Security_Serv01.is_connected_to_netwrok_linux();
                if (res.success == true)
                {
                    try
                    {
                        //   string lang01 = await Language_Serv01.Translate_JSON(Translate_View_M01.input01.Trim(), Language_H01.code[int.Parse(Translate_View_M01.SelectedProject01) - 1]);
                        // Translate_View_M01.StatusMessage01 = lang01;
                        Translate_View_M01.StatusMessage01 = "not yet developed";

                    }
                    catch (Exception exception)
                    {
                        Translate_View_M01.StatusMessage01 = $"Translation failed: {exception.Message}";
                    }
                }
                else
                {
                    Translate_View_M01.StatusMessage01 = res.output;
                }
            }
            else
            {
                Translate_View_M01.StatusMessage01 = $"fix the errors\n";

            }
        }
        private async void Translate_HTML()
        {
            counter01 = 0;
            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject01, menu_array01, out data01[23]) == true)
            {
                counter01++;
            }
            else
            {
                counter01--;

                Translate_View_M01.StatusMessage01 = $"{data01[23]}\n";
            }
            if (Security_Serv01.empty_string(Translate_View_M01.input01, out data01[24]) == true)
            {

                counter01++;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage01 = $"{data01[24]}\n";
            }
            if (counter01 == 2)
            {
                var res = await Security_Serv01.is_connected_to_netwrok_linux();
                if (res.success == true)
                {
                    try
                    {
                        //  string lang01 = await Language_Serv01.Translate_HTML(Translate_View_M01.input01.Trim(), Language_H01.code[int.Parse(Translate_View_M01.SelectedProject01) - 1]);
                        //  Translate_View_M01.StatusMessage01 = lang01;
                        Translate_View_M01.StatusMessage01 = "not yet developed";


                    }
                    catch (Exception exception)
                    {
                        Translate_View_M01.StatusMessage01 = $"Translation failed: {exception.Message}";
                    }
                }
                else
                {
                    Translate_View_M01.StatusMessage01 = res.output;
                }
            }
            else
            {
                Translate_View_M01.StatusMessage01 = $"fix the errors\n";

            }
        }
        private async void Detect_Language()
        {
            if (Security_Serv01.empty_string(Translate_View_M01.input01, out data01[24]) == true)
            {
                var res = await Security_Serv01.is_connected_to_netwrok_linux();
                if (res.success == true)
                {
                    Translate_View_M01.StatusMessage02 = await Language_Serv01.Detect_Language(Translate_View_M01.input01);

                }
                else
                {
                    Translate_View_M01.StatusMessage02 = res.output;
                }
            }
            else
            {
                Translate_View_M01.StatusMessage02 = $"{data01[24]}\n";
            }


        }
        private async void Supported_languages()
        {
            var res = await Security_Serv01.is_connected_to_netwrok_linux();
            if (res.success == true)
            {
                Translate_View_M01.StatusMessage01 = await Language_Serv01.Supported_languages();
            }
            else
            {
                Translate_View_M01.StatusMessage01 = data01[25];
            }
        }
        private async void Tranlate_Text()
        {
            counter01 = 0;

            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject01, menu_array01, out data01[23]) == true)
            {
                counter01++;
                Translate_View_M01.StatusMessage03 = string.Empty;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage03 = $"{data01[23]}\n";
            }
            if (Security_Serv01.empty_string(Translate_View_M01.input01, out data01[24]) == true)
            {
                Translate_View_M01.StatusMessage02 = string.Empty;
                counter01++;
            }
            else
            {
                counter01--;
                Translate_View_M01.StatusMessage02 = $"{data01[24]}\n";
            }
            if (counter01 == 2)
            {
                var res = await Security_Serv01.is_connected_to_netwrok_linux();
                if (res.success == true)
                {
                    try
                    {
                        Translate_View_M01.StatusMessage04 = await Language_Serv01.Tranlate_Text(Language_H01.code[int.Parse(Translate_View_M01.SelectedProject01) - 1], Translate_View_M01.input01.Trim());
                    }
                    catch (Exception exception)
                    {
                        Translate_View_M01.StatusMessage04 = $"Translation failed: {exception.Message}";
                    }
                }
                else
                {
                    Translate_View_M01.StatusMessage04 = res.output;
                }
            }
            else
            {
                Translate_View_M01.StatusMessage04 += $"fix the errors\n";

            }
        }



        private void load_default_view()
        {
            Translate_View_M01.ShowInput01 = false;
            Translate_View_M01.ShowInput02 = false;

        }
        private void load_default_view01()
        {
            Translate_View_M01.ShowInput01 = true;
            Translate_View_M01.ShowInput02 = false;

        }
        private void load_default_view02()
        {
            Translate_View_M01.ShowInput01 = false;
            Translate_View_M01.ShowInput02 = true;

        }
        private void load_default_view03()
        {
            Translate_View_M01.ShowInput01 = true;
            Translate_View_M01.ShowInput02 = true;

        }
        private async Task load_Selection01()
        {

            string key = menu_array01[int.Parse(Translate_View_M01.SelectedProject) - 1].Trim();
            load_Selection_data01();
            if (_commands.TryGetValue(key, out Func<Task> action))
            {
                await action();
                _commands.Clear();
            }
            else
            {
                Translate_View_M01.StatusMessage01 = $"{key} command not found";
            }

        }
        public async Task<IActionResult> OnPostOk()
        {
            LoadOptions();
            LoadOptions01();
            if (Security_Serv01.isPicker_selected_web(Translate_View_M01.SelectedProject,
            menu_array01, out data01[1]) == true)
            {
                Picker01_SelectedIndexChanged();
                await load_Selection01();

            }
            else
            {

                Translate_View_M01.StatusMessage01 = data01[1];

            }
            return Page();
        }

        public IActionResult OnPostBack()
        {
            return RedirectToPage("/TRANSLATE_VIEW/TRANSLATE_MAIN_VIEW/Translate_Main_View01");

        }
    }
}
