using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SPReporter.DataModel
{
    public class FarmerDataExcelModel
    {
        public string? Period { get; set; }

        public string? Factory { get; set; }

        public string? Area { get; set; }

        public string? WeighBridge { get; set; }

        public string? Village { get; set; }

        public int? GroupNo { get; set; }

        public int? OrderNo { get; set; }

        public string? IdentityNo { get; set; }

        public string? NameSurname { get; set; }

        public double? CommitmentTonnage { get; set; }

        public string? Gender { get; set; }

        public string? FatherName { get; set; }

        public DateTime? BirthDate { get; set; }

        public string? BirthPlace { get; set; }

        public string? IBAN { get; set; }

        public string? Bank { get; set; }

        public string? AccountNo { get; set; }

        public string? Phone1 { get; set; }

        public string? Phone2 { get; set; }

        public string? Explanation { get; set; }

        public bool HasDamageReport { get; set; }

        public bool IsLatest { get; set; }

        public string? GroupNoOrderNo => $"{GroupNo}-{OrderNo}";

    }
}

