using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsSchoolPrototype;
public class HeartRateZone : IMyCloneable<HeartRateZone>
{
    public int MinHr { get; set; }
    public int MaxHr { get; set; }

    public HeartRateZone Clone() => new HeartRateZone
    {
        MinHr = this.MinHr,
        MaxHr = this.MaxHr
    };
}
