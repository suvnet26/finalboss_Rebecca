class RoomMenu
{
    //Methods for handling the rooms
    private readonly RoomService _roomService;

    public RoomMenu(RoomService roomService)
    {
        _roomService = roomService;
    }

    /// <summary>
    /// Shows all rooms and lets the user close an active room,
    /// for example during renovation, or open a closed room again.
    /// </summary>
    public void OpenOrCloseRoom()
    {
        Console.Clear();
        Console.WriteLine("--- Hantera rum ---");

        List<RoomOverview> rooms = _roomService.GetRooms();

        //Go back to menu if no room is found
        if (rooms.Count == 0)
        {
            Console.WriteLine("Det finns inga rum att visa.");
            return;
        }

        ShowRooms(rooms);
        RoomOverview room = ReadRoom(rooms);

        string action = room.IsActive ? "stänga" : "öppna";
        bool confirmed = ConsoleInputReader.ReadYesOrNo($"Vill du {action} rum {room.RoomNumber}?");
        if (!confirmed)
        {
            Console.WriteLine("Inget ändrades.");
            return;
        }

        //Switch to the opposite of what the room is now
        _roomService.SetRoomActive(room.Id, !room.IsActive);

        string newStatus = room.IsActive ? "stängt" : "öppet";
        Console.WriteLine($"Rum {room.RoomNumber} är nu {newStatus}.");
    }

    private void ShowRooms(List<RoomOverview> rooms)
    {
        foreach (RoomOverview room in rooms)
        {
            string status = room.IsActive ? "öppet" : "STÄNGT";
            Console.WriteLine($"Rum {room.RoomNumber}: {room.StandardDescription}, {status}");
        }
        Console.WriteLine();
    }

    private RoomOverview ReadRoom(List<RoomOverview> rooms)
    {
        while (true)
        {
            string roomNumber = ConsoleInputReader.ReadNonEmptyText("Ange rumsnummer: ");
            RoomOverview? room = rooms.FirstOrDefault(r => r.RoomNumber == roomNumber);
            if (room != null)
            {
                return room;
            }

            Console.WriteLine($"Rum {roomNumber} finns inte, välj ett från listan.");
        }
    }
}
