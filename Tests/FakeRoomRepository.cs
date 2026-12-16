public class FakeRoomRepository : IRoomRepository
{
    public List<Standard> Standards { get; set; } = [];
    public List<BookedPeriod> BookedPeriods { get; set; } = [];

    public List<BookedPeriod> GetActiveBookings(DateTime arrival, DateTime departure)
    {
        return BookedPeriods;
    }

    public List<Standard> GetStandards()
    {
        return Standards;
    }

    public List<RoomOverview> GetRooms()
    {
        return [];
    }

    public void SetRoomActive(int roomId, bool isActive) { }
}
