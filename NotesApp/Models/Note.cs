using System;
using System.Collections.Generic;

namespace NotesContactsApp.Models
{
    public class Note
    {
        public int Id { get; set; }

        public string Title { get; set; } = string.Empty;

        public string Text { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public List<string> Tags { get; set; } = new List<string>();

        public string GetShortDescription()
        {
            return $"{Title} ({CreatedAt.ToShortDateString()})";
        }
    }
}
