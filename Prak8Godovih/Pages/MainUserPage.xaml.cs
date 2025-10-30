using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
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

namespace Prak8Godovih.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainUserPage.xaml
    /// </summary>
    public partial class MainUserPage : Page
    {
        public Doctor CurrentDoctor { get; set; }
        public ObservableCollection<Patient> Patients { get; set; } = new ObservableCollection<Patient>();
        public Patient? SelectedPatient { get; set; }
        public MainUserPage(Doctor doctor)
        {
            CurrentDoctor = doctor;
            InitializeComponent();
            DataContext = this;
            LoadPatients();
        }
        private void LoadPatients()
        {
            Patients.Clear();
            var patientFiles = Directory.GetFiles(".", "P_*.json");
            foreach (var file in patientFiles)
            {
                string jsonString = File.ReadAllText(file);
                Patient patient = JsonSerializer.Deserialize<Patient>(jsonString);
                if (patient != null)
                {
                    Patients.Add(patient);
                }
            }
        }

        private void CreatePatientButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PatientFormPage(Patients));
        }

        private void StartAppointmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new AppointmentPage(CurrentDoctor, SelectedPatient, Patients));
            }
            else
            {
                MessageBox.Show("Выберите пациента для приема");
            }
        }

        private void EditInfoButton_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new PatientFormPage(Patients, SelectedPatient));
            }
            else
            {
                MessageBox.Show("Выберите пациента для редактирования");
            }
        }

        private void PatientList_DoubleClick(object sender, MouseButtonEventArgs e)
        {
            if (SelectedPatient != null)
            {
                NavigationService.Navigate(new PatientFormPage(Patients, SelectedPatient));
            }
        }
    }
}
