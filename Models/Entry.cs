using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OmnipongUtil.Models
{
    public class Entry
    {
        public string PlayerName { get; set; } = null!;
        public string? Events { get; set; }
        public decimal? EventFee { get; set; }
        public decimal? Membership { get; set; }
        public decimal? LateFee { get; set; }
        public decimal? Adjustment { get; set; }
        public decimal? Donation { get; set; }
        public decimal? Fee { get; set; }
        public decimal? Payment { get; set; }
        public decimal? Balance { get; set; }
    }
}
