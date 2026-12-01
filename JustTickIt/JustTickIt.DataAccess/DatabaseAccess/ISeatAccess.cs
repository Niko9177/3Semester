using JustTickIt.DataAccess.Model;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public interface ISeatAccess
    {
        IEnumerable<Seat> GetAllSeats();
        Seat GetSeatByNo(int seatNo);
        IEnumerable<Seat> GetSeatsByIds(List<int?> ids);
        Seat GetSeatSection(int section);

        // NotImplemented
        IEnumerable<Seat> GetSeatBySection(int sectionId);
    }
}
