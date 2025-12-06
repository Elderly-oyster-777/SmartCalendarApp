using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SmartCalendarApp
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private MainViewModel _viewModel;

        public MainWindow()
        {
            InitializeComponent();
            _viewModel = new MainViewModel();
            DataContext = _viewModel;
        }

        private void AddNote_Click(object sender, RoutedEventArgs e)
        {
            var addWindow = new AddNoteWindow(_viewModel.SelectedDate);
            addWindow.Owner = this;
            addWindow.ShowDialog();

            if (addWindow.DialogResult == true)
            {
                var note = addWindow.GetNote();
                _viewModel._noteService.AddNote(note);
                _viewModel.LoadNotes();
            }
        }
    }
}