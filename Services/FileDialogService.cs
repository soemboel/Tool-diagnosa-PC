using System;
using System.IO;
using System.Text;
using Microsoft.Win32;

namespace ToolDiagnosaPC.Services
{
    public sealed class FileDialogService
    {
        public string ChooseReportPath(string suggestedName)
        {
            var desktop = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);

            var dialog = new SaveFileDialog
            {
                Title = "Simpan laporan diagnosa",
                Filter = "Laporan teks (*.txt)|*.txt|Semua file (*.*)|*.*",
                DefaultExt = ".txt",
                AddExtension = true,
                OverwritePrompt = true,
                FileName = suggestedName,
                InitialDirectory = Directory.Exists(desktop) ? desktop : Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments)
            };

            return dialog.ShowDialog() == true ? dialog.FileName : null;
        }

        public void SaveReport(string path, string content)
        {
            File.WriteAllText(path, content, new UTF8Encoding(true));
        }
    }
}
