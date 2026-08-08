using ConferenceCheckInSystem.Models;
using System.Collections.Generic;

namespace ConferenceCheckInSystem.Repositories
{
    public interface IAttendeeRepository
    {
        List<Attendee> GetAll();
        Attendee GetById(int id);
        void Add(Attendee attendee);
        void Update(Attendee attendee);
        void Delete(int id);
        List<Attendee> Search(string term);
    }
}