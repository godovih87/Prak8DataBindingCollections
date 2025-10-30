using Prak8Godovih.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.IO;

namespace Prak8Godovih
{
    /// <summary>
    /// Логика взаимодействия для LoginPage.xaml
    /// </summary>
    public partial class LoginPage : Page
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            if (int.TryParse(DoctorIdTextBox.Text, out int doctorId))
            {
                string fileName = $"D_{doctorId}.json";
                if (File.Exists(fileName))
                {
                    string jsonString = File.ReadAllText(fileName);
                    Doctor loadedDoctor = JsonSerializer.Deserialize<Doctor>(jsonString);

                    if (loadedDoctor != null && loadedDoctor.Password == PasswordBox.Password)
                    {
                        NavigationService.Navigate(new MainUserPage(loadedDoctor));
                        return;
                    }
                }
            }

            MessageBox.Show("Неверный ID или пароль");
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RegisterPage());
        }
    }
}
