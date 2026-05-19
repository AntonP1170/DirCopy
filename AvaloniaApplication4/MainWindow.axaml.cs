using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.Platform.Storage;

namespace AvaloniaApplication4;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }
    
        private async void OpenFileButton_Clicked(object sender, RoutedEventArgs args)
        {
            var topLevel = TopLevel.GetTopLevel(this);

            var directories = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions()
            {
                Title = "Choose directory"
            } );

            if (directories.Count >= 1)
            {
                var dir = directories[0];
                string path = dir.Path.AbsolutePath;
                Dispatcher.Invoke(() =>
                {
                InputDirectoryTextBox.Text =  path;
                });
            }
        }

        private async void Button_OnClick(object? sender, RoutedEventArgs e)
        {
            var topLevel = TopLevel.GetTopLevel(this);

            var directories = await topLevel.StorageProvider.OpenFolderPickerAsync(new FolderPickerOpenOptions
            {
                Title = "Choose directory"
            } );
            if (directories.Count >= 1)
            {
                var dir = directories[0];
                string path = dir.Path.AbsolutePath;
                Dispatcher.Invoke(() =>
                {
                    OutputDirectoryTextBox.Text =  path;
                });
            }
        }
        private void CopyDir(string sourceDir, string destDir)
        {
            Directory.CreateDirectory(destDir);

            foreach (string file in Directory.GetFiles(sourceDir))
            {
                string destFile = Path.Combine(destDir, Path.GetFileName(file));
                File.Copy(file, destFile, true);
            }

            foreach (string dir in Directory.GetDirectories(sourceDir))
            {
                string newDestDir = Path.Combine(destDir, Path.GetFileName(dir));
                CopyDir(dir, newDestDir);
            }
        }

        private async void Button_OnClick2(object? sender, RoutedEventArgs e)
        {
            string? inputDir = InputDirectoryTextBox.Text;
            string? outputDir = OutputDirectoryTextBox.Text;

            if (string.IsNullOrWhiteSpace(inputDir) || string.IsNullOrWhiteSpace(outputDir))
                return;

            await Task.Run(() =>
            {
                var files = Directory.GetFiles(inputDir, "*", SearchOption.AllDirectories);
                int totalFiles = files.Length;
                int copied = 0;

                Directory.CreateDirectory(outputDir);

                foreach (string file in files)
                {
                    string relativePath = Path.GetRelativePath(inputDir, file);
                    string destFile = Path.Combine(outputDir, relativePath);

                    Directory.CreateDirectory(Path.GetDirectoryName(destFile)!);
                    File.Copy(file, destFile, true);

                    copied++;

                    double progress = (double)copied / totalFiles * 100;

                    Dispatcher.Invoke(() =>
                    {
                        progressBar1.Value = progress;
                    });
                }
            });
        }
}