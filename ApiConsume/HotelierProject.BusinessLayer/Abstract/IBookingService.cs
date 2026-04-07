using HotelierProject.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.BusinessLayer.Abstract
{
    public interface IBookingService:IGenericService<Booking>
    {
        void TBookingStatusApproved(int id);
        void TBookingStatusWaiting(int id);
        void TBookingStatusCancelled(int id);
        int TGetBookingCount();
        int TGetApprovedBookingCount();
        int TGetWaitingBookingCount();
        int TGetCancelledBookingCount();
        List<int> TGetLast6MonthsBookingCounts();
        List<Booking> TGetLast6Booking();
    }
}
