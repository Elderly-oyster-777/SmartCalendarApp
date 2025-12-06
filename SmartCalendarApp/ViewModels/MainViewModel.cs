using SmartCalendarApp.Models;
using SmartCalendarApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

public class MainViewModel : INotifyPropertyChanged
{
    private DateTime _selectedDate;
    public NoteService _noteService = new NoteService();
    private ObservableCollection<Note> _notes;

    public DateTime SelectedDate
    {
        get => _selectedDate;
        set
        {
            _selectedDate = value;
            OnPropertyChanged();
            LoadNotes();
        }
    }

    public ObservableCollection<Note> Notes
    {
        get => _notes;
        set
        {
            _notes = value;
            OnPropertyChanged();
        }
    }

    public MainViewModel()
    {
        SelectedDate = DateTime.Today;
    }

    public void LoadNotes()
    {
        Notes = new ObservableCollection<Note>(
            _noteService.GetNotesByDate(SelectedDate));
    }

    public event PropertyChangedEventHandler PropertyChanged;
    protected void OnPropertyChanged([CallerMemberName] string name = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}

