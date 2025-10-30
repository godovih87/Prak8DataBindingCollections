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
    public partial class AppointmentPage : Page, INotifyPropertyChanged
    {
        public Doctor CurrentDoctor { get; set; }
        public Patient CurrentPatient { get; set; }
        public ObservableCollection<Patient> Patients { get; set; }
        public Appointment NewAppointment { get; set; } = new Appointment();

        private Appointment _selectedAppointment;
        public Appointment SelectedAppointment
        {
            get => _selectedAppointment;
            set
            {
                _selectedAppointment = value;
                OnPropertyChanged(nameof(SelectedAppointment));
            }
        }

        public AppointmentPage(Doctor doctor, Patient patient, ObservableCollection<Patient> patients)
        {
            CurrentDoctor = doctor;
            CurrentPatient = patient;
            Patients = patients;
            InitializeComponent();
            DataContext = this;

            NewAppointment.Date = DateTime.Now.ToString("dd.MM.yyyy");
            NewAppointment.DoctorId = doctor.Id;
        }

        private void SaveAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(NewAppointment.Date) ||
                string.IsNullOrEmpty(NewAppointment.Diagnosis))
            {
                MessageBox.Show("Заполните обязательные поля: Дата и Диагноз");
                return;
            }

            CurrentPatient.AppointmentStories.Add(new Appointment
            {
                Date = NewAppointment.Date,
                DoctorId = CurrentDoctor.Id,
                Diagnosis = NewAppointment.Diagnosis,
                Recommendations = NewAppointment.Recommendations
            });

            SavePatientToFile(CurrentPatient);

            var index = Patients.IndexOf(CurrentPatient);
            if (index >= 0)
            {
                Patients[index] = CurrentPatient;
            }

            NewAppointment = new Appointment
            {
                Date = DateTime.Now.ToString("dd.MM.yyyy"),
                DoctorId = CurrentDoctor.Id
            };
            OnPropertyChanged(nameof(NewAppointment));

            MessageBox.Show("Прием сохранен");
        }

        private void DeleteSelectedAppointment_Click(object sender, RoutedEventArgs e)
        {
            if (SelectedAppointment != null)
            {
                var result = MessageBox.Show("Вы уверены, что хотите удалить выбранный прием?",
                                           "Подтверждение удаления",
                                           MessageBoxButton.YesNo,
                                           MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    CurrentPatient.AppointmentStories.Remove(SelectedAppointment);

                    SavePatientToFile(CurrentPatient);
                    var index = Patients.IndexOf(CurrentPatient);
                    if (index >= 0)
                    {
                        Patients[index] = CurrentPatient;
                    }

                    SelectedAppointment = null;

                    MessageBox.Show("Прием удален", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
            else
            {
                MessageBox.Show("Выберите прием для удаления", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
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

        private void EditPatient_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new PatientFormPage(Patients, CurrentPatient));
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