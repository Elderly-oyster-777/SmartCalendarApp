using SmartCalendarApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartCalendarApp.Services
{
    public class NoteService
    {
        private List<Note> _notes = new List<Note>();

        public List<Note> GetNotesByDate(DateTime date)
        {
            return _notes.Where(n => n.Date.Date == date.Date).ToList();
        }

        public void AddNote(Note note)
        {
            note.Id = _notes.Count + 1;
            _notes.Add(note);
        }

        public void DeleteNote(int id)
        {
            var note = _notes.FirstOrDefault(n => n.Id == id);
            if (note != null) _notes.Remove(note);
        }
    }

}
