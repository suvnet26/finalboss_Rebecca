public interface IRoomRepository
{
    List<BookedPeriod> GetActiveBookings(DateTime arrival, DateTime departure);
    List<Standard> GetStandards();
}
