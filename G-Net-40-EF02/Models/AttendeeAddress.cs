using System;
using System.Collections.Generic;
using System.Text;

namespace G_Net_40_EF02.Models
{
    public class AttendeeAddress
    {
        public int AttendeeAddressId { get; set; }

        public string Street {  get; set; }

        public string City { get; set; }

        public string Country { get; set; }

        public string PostalCode { get; set; }
    }
}
