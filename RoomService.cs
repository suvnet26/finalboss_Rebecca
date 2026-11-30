public class RoomService
{
    private readonly RoomRepository _roomRepository = new RoomRepository();

    public List<Room> FindAvailableRooms(
        DateTime arrival,
        DateTime departure,
        int guests,
        int roomCount
    )
    {
        if (arrival < DateTime.Today)
        {
            throw new ArgumentException("Ankomstdatum kan inte vara bakåt i tiden.");
        }
        if (departure <= arrival)
        {
            throw new ArgumentException("Avresa måste vara efter ankomst");
        }
        List<Room> rooms = _roomRepository.GetAvailableRooms(arrival, departure);
        return rooms;
    }
}
