public interface IRoomRepository
{
    List<BookedPeriod> GetActiveBookings(DateTime arrival, DateTime departure);
    List<Standard> GetStandards();
    List<RoomOverview> GetRooms();
    void SetRoomActive(int roomId, bool isActive);
}
