using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    /// Логика взаимодействия для PatientFormPage.xaml
    /// </summary>
    public partial class PatientFormPage : Page, INotifyPropertyChanged
    {
        private Patient _currentPatient;
        private ObservableCollection<Patient> _patients;
        private bool _isEditMode;

        public string PageTitle => _isEditMode ? "Редактирование пациента" : "Создание пациента";
        public Patient CurrentPatient => _currentPatient;

        public PatientFormPage(ObservableCollection<Patient> patients, Patient? patientToEdit = null)
        {
            _patients = patients;
            _isEditMode = patientToEdit != null;

            _currentPatient = patientToEdit ?? new Patient();

            InitializeComponent();
            DataContext = this;
        }

        private int GeneratePatientId()
        {
            Random rnd = new Random();
            int maxAttempts = 10000;
            int attempts = 0;

            while (attempts < maxAttempts)
            {
                int newId = rnd.Next(1000000, 9999999);
                string fileName = $"P_{newId}.json";

                if (!File.Exists(fileName))
                {
                    return newId;
                }
                attempts++;
            }
            throw new InvalidOperationException("Не удалось сгенерировать уникальный ID пациента");
        }

        private void SavePatientToFile(Patient patient)
        {
            string fileName = $"P_{patient.Id}.json";
            string jsonString = JsonSerializer.Serialize(patient, new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            });
            File.WriteAllText(fileName, jsonString);
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(_currentPatient.Name) ||
                string.IsNullOrWhiteSpace(_currentPatient.LastName) ||
                string.IsNullOrWhiteSpace(_currentPatient.PhoneNumber))
            {
                MessageBox.Show("Заполните обязательные поля: Имя, Фамилия и Телефон");
                return;
            }

            if (!_isEditMode)
            {
                _currentPatient.Id = GeneratePatientId();
                _patients.Add(_currentPatient);
            }

            SavePatientToFile(_currentPatient);

            MessageBox.Show(_isEditMode ? "Данные пациента обновлены" : $"Пациент создан с ID: {_currentPatient.Id}");
            NavigationService.GoBack();
        }

        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }   
}
