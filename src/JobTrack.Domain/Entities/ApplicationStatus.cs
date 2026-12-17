using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JobTrack.Domain.Entities
{
    public enum ApplicationStatus
    {
        Wishlist = 0,
        Applied = 1,
        HrInterview = 2,
        TechnicalInterview = 3,
        Offer = 4,
        Rejected = 5
    }
}
