using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using the_wild_oasisDataAccess;
using the_wild_oasisDataAccess.DTOs.Booking;

namespace the_wild_oasisBuisness
{
    public class Booking
    {


        public static async Task< List<BookingPrimaryDTO>> GetAllBooking()
        {
            return await BookingsData.GetAllBooking();
        }
        public static async Task<List<BookingPrimaryDTO>> GetBooking(Filter_Booking Status, SortedBy_Booking SortBy, Direction_Booking Direction, byte Page, byte NumberOfItemInPage)
        {
            return await BookingsData.GetBooking(Status, SortBy, Direction, Page, NumberOfItemInPage);
        }
        public static async Task< int> GetBookingCount()
        {
            return await BookingsData.GetBookingCount();
        }
        public static async Task< int> GetBookingCountByStatus(Filter_Booking Status)
        {
            return await BookingsData.GetBookingCountByStatus(Status);
        }
        public static async Task< bool> DeleteBooking(int BookingID)
        {
            return await BookingsData.DeleteBooking(BookingID);
        }
        public static async Task< BookingDeatilsDTO?> GetBookingDeatils(int BookingID)
        {
            return await BookingsData.GetBookingDeatils(BookingID);
        }

        public static async Task< int> AddNewBooking(BookingAddDTO Booking)
        {
            return await BookingsData.AddNewBooking(Booking);
        }
        public static async Task<List< BookingDateDto>> GetBookingDateAfterTodayByCabinID(int CabinID)
        {
            return await BookingsData.GetBookingDateAfterTodayByCabinID(CabinID);
        }
        public static async Task<bool> CheckBookingConflict(int CabinID, DateTime StartDate, DateTime EndDate)
        {
            return await BookingsData.CheckBookingConflict(CabinID, StartDate, EndDate);   
        }
    }
}
