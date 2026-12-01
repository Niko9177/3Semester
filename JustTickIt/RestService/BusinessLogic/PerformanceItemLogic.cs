using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class PerformanceItemLogic : IPerformanceItemLogic
    {
        private readonly IPerformanceItemAccess _performanceItemAccess;
        private readonly ITicketAccess _ticketAccess;
        private readonly ISeatAccess _seatAccess;
        private readonly ISectionAccess _sectionAccess;
        private readonly IPerformanceLogic _performanceLogic;

        public PerformanceItemLogic(IPerformanceItemAccess performanceItemAccess, ITicketAccess ticketAccess, ISeatAccess seatAccess, ISectionAccess sectionAccess, IPerformanceLogic performanceLogic)
        {
            _performanceItemAccess = performanceItemAccess;
            _ticketAccess = ticketAccess;
            _seatAccess = seatAccess;
            _sectionAccess = sectionAccess;
            _performanceLogic = performanceLogic;
        }

        IEnumerable<PerformanceItemDTO?>? IPerformanceItemLogic.GetAll()
        {
            IEnumerable<PerformanceItemDTO> foundDtos;
            bool withId = true;
            {
                var performanceItems = _performanceItemAccess.GetPerformanceItemAll();
                return performanceItems == null
                    ? Enumerable.Empty<PerformanceItemDTO>()
                    : PerformanceItemDTOConverter.ToDTOList(performanceItems);
            }
        }

        PerformanceItemDTO? IPerformanceItemLogic.GetById(int Id)
        {
            //find order fra dataAccess
            var performanceItem = _performanceItemAccess.GetPerformanceItemById(Id);
            //hvis ingen blev fundet returner null 
            if (performanceItem == null)
            {
                return null;
            }
            else
            {
                return PerformanceItemDTOConverter.ToDTO(performanceItem);
            }
        }

        public IEnumerable<PerformanceItemDTO> GetPerformanceItemsByPerformance(int performanceId)
        {
            var allPerformanceItems = _performanceItemAccess.GetPerformanceItemAll();

            if (allPerformanceItems == null)
                return Enumerable.Empty<PerformanceItemDTO>();

            //Filtrerer kun performance items som matcher performanceId
            return allPerformanceItems
                    .Where(i => i.PerformanceId == performanceId)
                    .Select(i => PerformanceItemDTOConverter.ToDTO(i))
                    .ToList();
        }


        public IEnumerable<SeatAvailabilityDTO> GetSeatsWithAvailability(int pItemId)
        {
            // Fanger reseverede sæder på den valgte performanceItem
            IEnumerable<int> reservedSeatNumbers =
                _ticketAccess.GetReservedSeatsFromValidTickets(pItemId);

            var performanceItem = _performanceItemAccess.GetPerformanceItemById(pItemId);

            var performance = _performanceLogic.GetPerformanceById(performanceItem.PerformanceId);

            // HashSet giver hurtigere opslag når sæder skal tjekkes
            HashSet<int> reservedSeatsSet = new HashSet<int>(reservedSeatNumbers);

            IEnumerable<Seat> allSeats = _seatAccess.GetAllSeats();

            // Mapper sæder til DTO og beregner pris + availability
            List<SeatAvailabilityDTO> result = allSeats
                .Select(seat => new SeatAvailabilityDTO
                {
                    SeatNo = seat.seatNo,
                    SectionId = seat.sectionId,
                    Section = seat.Section.SectionType,
                    Available = !reservedSeatsSet.Contains(seat.seatNo),

                    //Prisen beregnes ud fra basisPrice og section surcharge
                    Price = performance.BasisPrice * seat.Section.Surcharge
                })
                .ToList();

            return result;
        }

    }
}
