using System.ComponentModel.DataAnnotations.Schema;
using VuexyBase.Domain.Entities.Countries;
using VuexyBase.Domain.Entities.Districtes;

namespace VuexyBase.Domain.Entities.Cities
{
    public class City : BaseEntity
    {

        public int CountryId { get; set; }
        [ForeignKey(nameof(CountryId))]
        public virtual Country country { get; set; }
   
        public virtual ICollection<District> Districts { get; set; }
    }
}
