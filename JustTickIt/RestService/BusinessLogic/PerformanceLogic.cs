using JustTickIt.DataAccess.DatabaseAccess;
using JustTickIt.DataAccess.Model;
using JustTickIt.RestService.DTO;
using JustTickIt.RestService.ModelConvert;

namespace JustTickIt.RestService.BusinessLogic
{
    public class PerformanceLogic : IPerformanceLogic
    {
        //Access til performance data
        private readonly IPerformanceAccess _inPerformanceAccess;


        public PerformanceLogic(IPerformanceAccess inPerformanceAccess)
        {

            _inPerformanceAccess = inPerformanceAccess;
        }

        public PerformanceDTO? CreatePerformance(PerformanceDTO performanceToAdd)
        {

            PerformanceDTO? createdDto = null;

            try
            {

                // Konverterer DTO til model
                Performance model = PerformanceDTOConvert.ToModel(performanceToAdd);

                // Opretter performance i databasen
                int newId = _inPerformanceAccess.CreatePerformance(model);

                // Gemmer det nye Id på modellen
                model.PerformanceId = newId;

                // Konverterer model tilbage til DTO
                createdDto = PerformanceDTOConvert.ToDTO(model);
            }
            catch (Exception ex)
            {
                throw new Exception("Error in CreatePerformance: " + ex.Message, ex);
            }
            return createdDto;
        }

        public PerformanceDTO? GetPerformanceById(int id)
        {
            PerformanceDTO? foundDto = null;
            try
            {
                Performance? foundPerformance = _inPerformanceAccess.GetPerformanceById(id);

                if (foundPerformance != null)
                {
                    foundDto = PerformanceDTOConvert.ToDTO(foundPerformance);

                }
            }
            catch
            {
                foundDto = null;
            }
            return foundDto;
        }

        public PerformanceDTO? GetPerformanceByTitle(string title)
        {
            PerformanceDTO? foundDto = null;
            try
            {
                Performance? foundPerformance = _inPerformanceAccess.GetPerformanceByTitle(title);
                if (foundPerformance != null)
                {
                    foundDto = PerformanceDTOConvert.ToDTO(foundPerformance);

                }
            }
            catch
            {
                foundDto = null;

            }
            return foundDto;
        }

        public List<PerformanceDTO> GetPerformances()
        {
            List<PerformanceDTO> dtoList = new List<PerformanceDTO>();

            try
            {
                //Henter alle performances
                IEnumerable<Performance> performances = _inPerformanceAccess.GetPerformanceAll();

                //Konverterer listen af performances til DTO'er
                dtoList = PerformanceDTOConvert
                    .ToDTOList(performances)
                    .ToList();
            }
            catch
            {
                //Returnerer en tom liste ved fejl
                dtoList = new List<PerformanceDTO>();
            }
            return dtoList;
        }
    }
}
