using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace Prak8Godovih;

public partial class MainWindow : Window, INotifyPropertyChanged
{
    public MainWindow()
    {
        InitializeComponent();
        DataContext = this;
        MainFrame.Navigate(new LoginPage());
        UpdateSystemInfo();
        MainFrame.Navigated += (s, e) => UpdateSystemInfo();
    }

    private void MainFrame_Navigated(object sender, NavigationEventArgs e)
    {
    }

    private int _doctorsCount;
    public int DoctorsCount
    {
        get => _doctorsCount;
        set
        {
            if (_doctorsCount != value)
            {
                _doctorsCount = value;
                OnPropertyChanged();
            }
        }
    }

    private int _patientsCount;
    public int PatientsCount
    {
        get => _patientsCount;
        set
        {
            if (_patientsCount != value)
            {
                _patientsCount = value;
                OnPropertyChanged();
            }
        }
    }

    private void UpdateSystemInfo()
    {
        var doctorFiles = Directory.GetFiles(".", "D_*.json");
        var patientFiles = Directory.GetFiles(".", "P_*.json");
        DoctorsCount = doctorFiles.Length;
        PatientsCount = patientFiles.Length;
    }

    private void ChangeThemeMenuItem_Click(object sender, RoutedEventArgs e)
    {
        ThemeHelper.Toggle();
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string? propName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propName));
    }
}