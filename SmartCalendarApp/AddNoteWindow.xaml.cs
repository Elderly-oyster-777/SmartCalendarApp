using SmartCalendarApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace SmartCalendarApp
{
    /// <summary>
    /// Interaction logic for AddNoteWindow.xaml
    /// </summary>
    public partial class AddNoteWindow : Window
    {
        private DateTime _date;

        public AddNoteWindow(DateTime date)
        {
            InitializeComponent();
            _date = date;
        }

        public Note GetNote()
        {
            return new Note
            {
                Date = _date,
                Title = TitleBox.Text,
                Content = ContentBox.Text,
                IsImportant = ImportantBox.IsChecked ?? false
            };
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }

}
