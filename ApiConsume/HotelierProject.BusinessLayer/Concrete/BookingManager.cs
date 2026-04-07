using HotelierProject.BusinessLayer.Abstract;
using HotelierProject.DataAccessLayer.Abstract;
using HotelierProject.EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HotelierProject.BusinessLayer.Concrete
{
    public class BookingManager : IBookingService
    {
        private readonly IBookingDal _bookingDal;

        public BookingManager(IBookingDal bookingDal)
        {
            _bookingDal = bookingDal;
        }

        public void TBookingStatusApproved(int id)
        {
            var values = _bookingDal.GetById(id);
            values.Status = "Onaylandı";
            _bookingDal.Update(values);
        }

        public void TBookingStatusCancelled(int id)
        {
            var values = _bookingDal.GetById(id);
            values.Status = "İptal Edildi";
            _bookingDal.Update(values);
        }

        public void TBookingStatusWaiting(int id)
        {
            var values = _bookingDal.GetById(id);
            values.Status = "Onay Bekliyor";
            _bookingDal.Update(values);
        }

        public void TDelete(Booking t)
        {
            _bookingDal.Delete(t);
        }

        public int TGetBookingCount()
        {
            return _bookingDal.GetList().Count();
        }

        public int TGetApprovedBookingCount()
        {
            return _bookingDal.GetList().Count(x => x.Status == "Onaylandı");
        }

        public int TGetWaitingBookingCount()
        {
            return _bookingDal.GetList().Count(x => x.Status == "Onay Bekliyor");
        }

        public int TGetCancelledBookingCount()
        {
            return _bookingDal.GetList().Count(x => x.Status == "İptal Edildi");
        }

        public List<int> TGetLast6MonthsBookingCounts()
        {
            var result = new List<int>();
            var now = DateTime.Now;
            for (int i = 5; i >= 0; i--)
            {
                var month = now.AddMonths(-i);
                var count = _bookingDal.GetList()
                    .Count(x => x.CheckIn.Year == month.Year && x.CheckIn.Month == month.Month);
                result.Add(count);
            }
            return result;
        }

        public Booking TGetById(int id)
        {
            return _bookingDal.GetById(id);
        }

        public List<Booking> TGetList()
        {
            return _bookingDal.GetList();
        }

        public void TInsert(Booking t)
        {
            _bookingDal.Insert(t);
        }

        public void TUpdate(Booking t)
        {
            _bookingDal.Update(t);
        }

        public List<Booking> TGetLast6Booking()
        {
            return _bookingDal.GetList().OrderByDescending(x => x.BookingId).Take(6).ToList();
        }
    }
}
