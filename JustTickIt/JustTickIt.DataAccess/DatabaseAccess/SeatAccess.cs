using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class SeatAccess : ISeatAccess {


    private readonly List<Seat> seats;
    private readonly ISectionAccess _sectionAccess;

        // Initialiserer sektioner og opbygger en statisk liste af seats.
        public SeatAccess(ISectionAccess sectionAccess)
    {
        _sectionAccess = sectionAccess;

            var sectionA = _sectionAccess.GetSectionByType(SectionType.A);
            var sectionB = _sectionAccess.GetSectionByType(SectionType.B);
            var sectionC = _sectionAccess.GetSectionByType(SectionType.C);


            seats = new List<Seat>()
            {
                new(1, sectionA),
                new(2, sectionA),
                new(3, sectionA),
                new(4, sectionB),
                new(5, sectionB),
                new(6, sectionB),
                new(7, sectionC),
                new(8, sectionC),
                new(9, sectionC)
            };
        }

        public IEnumerable<Seat> GetAllSeats()
        {
            return seats;
        }

        //henter kun et seat 
        public Seat GetSeatByNo(int seatNo)
        {
            return seats[seatNo];
        }
        //henter flere seats med flere seatNos. 
        public IEnumerable<Seat> GetSeatsByIds(List<int?> ids)
        {
            return seats.Where(s => ids.Contains(s.seatNo)).ToList();
        }

        public Seat GetSeatSection(int section)
        {
            return GetSeatByNo(section);
        }

        // Ikke implementerede metoder under
        public IEnumerable<Seat> GetSeatBySection(int sectionId)
        {
            throw new NotImplementedException();
        }
    }
}
