using ConferenceCheckInSystem.Models;

namespace ConferenceCheckInSystem.Repositories
{
    public interface IAttendeeVisitRepository
    {
        List<AttendeeVisit> GetAll();
        AttendeeVisit? GetById(int id);
        void Add(AttendeeVisit visit);
        void Update(AttendeeVisit visit);
        List<AttendeeVisit> Search(string term);
    }
}