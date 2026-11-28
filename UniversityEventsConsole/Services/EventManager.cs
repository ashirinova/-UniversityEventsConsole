using UniversityEventsConsole.Exceptions;
using UniversityEventsConsole.Models;

namespace UniversityEventsConsole.Services
{
    public class EventManager
    {
        private readonly List<Event> _events = new List<Event>();
        private readonly FileLoggerService _logger;
        private int _nextId = 1;

        public EventManager(FileLoggerService logger)
        {
            _logger = logger;
        }

        // Tədbir məlumatlarının yoxlanılması
        public void ValidateEvent(string name, DateTime eventDate, int maxParticipants)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new InvalidEventException("Tədbirin adı boş ola bilməz.");
            }

            if (maxParticipants <= 0)
            {
                throw new InvalidEventException("Maksimum iştirakçı sayı 0 və ya mənfi ola bilməz.");
            }

            if (eventDate.Date < DateTime.Today)
            {
                throw new InvalidEventException("Tədbirin tarixi keçmiş tarix ola bilməz.");
            }
        }

        // Yeni tədbir əlavə etmək
        public Event AddEvent(string name, DateTime eventDate, int maxParticipants)
        {
            ValidateEvent(name, eventDate, maxParticipants);

            Event newEvent = new Event
            {
                Id = _nextId++,
                Name = name.Trim(),
                EventDate = eventDate.Date,
                MaxParticipants = maxParticipants
            };

            _events.Add(newEvent);
            _logger.Log("Add Event", "Success");
            return newEvent;
        }

        // Bütün tədbirləri qaytarmaq
        public List<Event> GetAllEvents()
        {
            _logger.Log("List Events", "Success");
            return new List<Event>(_events);
        }

        // ID-yə görə tədbiri tapmaq
        public Event GetEventById(int id)
        {
            Event? found = _events.FirstOrDefault(e => e.Id == id);
            if (found == null)
            {
                throw new KeyNotFoundException($"ID={id} olan tədbir tapılmadı.");
            }

            _logger.Log("Find Event", "Success");
            return found;
        }
    }
}