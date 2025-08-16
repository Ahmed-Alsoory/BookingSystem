using the_wild_oasisBuisness;
using the_wild_oasisDataAccess.DTOs.Booking;

namespace Tests
{
    public class UnitTest1
    {
        [Fact]
        public async void BookingTest()
        {
            BookingGuestAddDTO bookingGuest = new BookingGuestAddDTO("ahmedas", "ahmed@gmail.com", "Ahmed@gmail.com",
                "32341343");

            BookingPaymentAddDTO bookingPayment = new BookingPaymentAddDTO(200, 120, true, 2);

            BookingAddDTO booking = new BookingAddDTO(1, DateTime.Parse("2000/2/2"), DateTime.Parse("2000/2/4"), 4,
                3, 4, 7, bookingGuest, bookingPayment);


            int id = await Booking.AddNewBooking(booking);

            Assert.True(id >= 1);
        }
    }
}