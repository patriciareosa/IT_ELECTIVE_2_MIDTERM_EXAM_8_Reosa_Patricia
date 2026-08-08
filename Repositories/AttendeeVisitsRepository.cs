using ConferenceCheckInSystem.Models;

namespace ConferenceCheckInSystem.Repositories
{
    public class AttendeeVisitRepository : IAttendeeVisitRepository
    {
        private static readonly List<AttendeeVisit> _visits = new();

        public List<AttendeeVisit> GetAll() => _visits;

        public AttendeeVisit? GetById(int id)
            => _visits.FirstOrDefault(v => v.Id == id);

        public void Add(AttendeeVisit visit)
        {
            visit.Id = _visits.Any() ? _visits.Max(v => v.Id) + 1 : 1;
            visit.CheckInTime ??= DateTime.Now;
            visit.Status = "Present";
            _visits.Add(visit);
        }

        public void Update(AttendeeVisit visit)
        {
            var idx = _visits.FindIndex(v => v.Id == visit.Id);
            if (idx >= 0) _visits[idx] = visit;
        }

        public List<AttendeeVisit> Search(string term)
        {
            if (string.IsNullOrWhiteSpace(term)) return GetAll();
            term = term.ToLower();
            return _visits.Where(v =>
                v.TicketNumber.ToLower().Contains(term) ||
                v.FirstName.ToLower().Contains(term) ||
                v.LastName.ToLower().Contains(term) ||
                v.EventName.ToLower().Contains(term) ||
                v.Organization.ToLower().Contains(term)
            ).ToList();
        }
    }
}