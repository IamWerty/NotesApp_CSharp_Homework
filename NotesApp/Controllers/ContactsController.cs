using Microsoft.AspNetCore.Mvc;
using NotesContactsApp.Models;
using System.Collections.Generic;

namespace NotesContactsApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ContactsController : Controller
    {
        private static List<Contact> contacts = new List<Contact>
        {
            new Contact
            {
                Id = 1,
                Name = "Іван Петренко",
                MobilePhone = "+380501234567",
                Email = "ivan@email.com",
                Description = "Друг зі школи"
            }
        };

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(contacts);
        }

        [HttpPost]
        public IActionResult Create(Contact contact)
        {
            contact.Id = contacts.Count + 1;
            contacts.Add(contact);
            return Ok(contact);
        }
    }
}
