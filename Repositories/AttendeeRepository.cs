using ConferenceCheckInSystem.Models;
using System.Collections.Generic;
using System.Linq;

namespace ConferenceCheckInSystem.Repositories
{
    public class AttendeeRepository : IAttendeeRepository
    {
        private static List<Attendee> _list = new List<Attendee>();

        public List<Attendee> GetAll()
        {
            return _list;
        }

        public Attendee GetById(int id)
        {
            return _list.FirstOrDefault(x => x.Id == id);
        }

        public void Add(Attendee attendee)
        {
            attendee.Id = _list.Any() ? _list.Max(x => x.Id) + 1 : 1;
            _list.Add(attendee);
        }

        public void Update(Attendee attendee)
        {
            var index = _list.FindIndex(x => x.Id == attendee.Id);
            if (index >= 0) _list[index] = attendee;
        }

        public void Delete(int id)
        {
            _list.RemoveAll(x => x.Id == id);
        }

        public List<Attendee> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return _list;
            return _list.Where(x =>
                x.TicketNumber.Contains(term) ||
                x.FirstName.Contains(term) ||
                x.LastName.Contains(term) ||
                x.Organization.Contains(term)
            ).ToList();
        }
    }
}