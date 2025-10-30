using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace Prak8Godovih
{
    public static class ThemeHelper
    {
        private static readonly string[] _themePaths = {
            "/Styles/Colors/DefaultColors.xaml",
            "/Styles/Colors/DarkTheme.xaml"
        };

        public static string CurrentThemePath
        {
            get => Properties.Settings.Default.ThemePath;
            set
            {
                Properties.Settings.Default.ThemePath = value;
                Properties.Settings.Default.Save();
            }
        }

        public static void Apply(string themePath)
        {
            try
            {
                var newTheme = new ResourceDictionary
                {
                    Source = new Uri(themePath, UriKind.Relative)
                };

                var oldTheme = Application.Current.Resources.MergedDictionaries
                    .FirstOrDefault(d => _themePaths.Any(path =>
                        d.Source != null && d.Source.OriginalString.Contains(path)));

                if (oldTheme != null)
                {
                    Application.Current.Resources.MergedDictionaries.Remove(oldTheme);
                }

                Application.Current.Resources.MergedDictionaries.Insert(0, newTheme);

                CurrentThemePath = themePath;

                RefreshAllWindows();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при смене темы: {ex.Message}");
            }
        }

        public static void ApplySaved()
        {
            if (!string.IsNullOrEmpty(CurrentThemePath))
            {
                Apply(CurrentThemePath);
            }
        }

        public static void Toggle()
        {
            var currentTheme = Application.Current.Resources.MergedDictionaries
                .FirstOrDefault(d => d.Source != null && d.Source.OriginalString.Contains("DarkTheme.xaml"));

            if (currentTheme != null)
            {
                Apply(_themePaths[0]);
            }
            else
            {
                Apply(_themePaths[1]);
            }
        }

        private static void RefreshAllWindows()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow mainWindow)
                {
                    mainWindow.UpdateLayout();
                }
            }
        }
    }
}
