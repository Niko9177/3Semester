using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class SectionAccess : ISectionAccess
    {
        private List<Section> sections;

        public SectionAccess()
        {
            sections = new List<Section>()
            {
                //Ganger med enten 1.0, 1.2, eller 1.5 alt efter SectionType
                new Section(1, SectionType.A, 1.5m),
                new Section(2, SectionType.B, 1.2m),
                new Section(3, SectionType.C, 1.0m)
            };
        }

        public IEnumerable<Section> GetAllSections()
        {
            return sections;
        }
        public Section GetSectionById(int id)
        {
            return sections[id];
        }

        public Section GetSectionByType(SectionType type)
        {
            return sections.Single(sectionType => sectionType.SectionType == type);
        }


    }

}

