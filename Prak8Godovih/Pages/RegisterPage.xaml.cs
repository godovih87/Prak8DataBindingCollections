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

namespace Prak8Godovih.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegisterPage.xaml
    /// </summary>
    public partial class RegisterPage : Page
    {
        private Doctor _currentDoctor = new Doctor();
        public RegisterPage()
        {
            InitializeComponent();
            DataContext = _currentDoctor;
        }
        private int GenerateDoctorId()
        {
            Random rnd = new Random();
            int maxAttempts = 1000;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                int newId = rnd.Next(10000, 99999);
                string fileName = $"D_{newId}.json";

                if (!File.Exists(fileName))
                {
                    return newId;
                }
                attempts++;
            }
            throw new InvalidOperationException("Не удалось сгенерировать уникальный ID доктора");
        }

        private void SaveDoctorToFile(Doctor doctor)
        {
            string fileName = $"D_{doctor.Id}.json";
            string jsonString = JsonSerializer.Serialize(doctor, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            File.WriteAllText(fileName, jsonString);
        }

        private void RegisterButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Введите пароль");
                return;
            }

            if (PasswordBox.Password != ConfirmPasswordBox.Password)
            {
                MessageBox.Show("Пароли не совпадают");
                return;
            }

            _currentDoctor.Id = GenerateDoctorId();
            _currentDoctor.Password = PasswordBox.Password;
            SaveDoctorToFile(_currentDoctor);

            MessageBox.Show($"Доктор зарегистрирован с ID: {_currentDoctor.Id}");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
