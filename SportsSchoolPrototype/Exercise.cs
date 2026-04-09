using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SportsSchoolPrototype;
public class Exercise : IMyCloneable<Exercise>
{
    public string Name { get; set; } = "";
    public int Sets { get; set; }
    public int Reps { get; set; }

    public Exercise Clone() => new Exercise
    {
        Name = this.Name,
        Sets = this.Sets,
        Reps = this.Reps
    };
}