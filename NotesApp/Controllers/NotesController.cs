using Microsoft.AspNetCore.Mvc;
using NotesContactsApp.Models;
using System.Collections.Generic;

namespace NotesContactsApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotesController : Controller
    {
        private static List<Note> notes = new List<Note>
        {
            new Note
            {
                Id = 1,
                Title = "Перша замітка",
                Text = "Текст першої замітки",
                Tags = new List<string> { "робота", "важливо" }
            }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(notes);
        }

        [HttpPost]
        public IActionResult Create(Note note)
        {
            note.Id = notes.Count + 1;
            notes.Add(note);
            return Ok(note);
        }
    }
}
