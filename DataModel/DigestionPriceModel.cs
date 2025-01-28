using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.DataModel
{
    public class DigestionPriceModel
    {
        public string? Guid { get; set; }

        public double? DigestionRate { get; set; }

        public double? DigestionPrice { get; set; }

        public double? DigestionPricePerRate => DigestionPrice / DigestionRate;

        public DateTime? LastUpdate { get; set; }
    }
}
