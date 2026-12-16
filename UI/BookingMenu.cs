class BookingMenu
{
    //Methods for Booking
    private readonly BookingService _bookingService;
    private readonly RoomService _roomService;
    private readonly CustomerService _customerService;

    public BookingMenu(
        BookingService bookingService,
        RoomService roomService,
        CustomerService customerService
    )
    {
        _bookingService = bookingService;
        _roomService = roomService;
        _customerService = customerService;
    }

    /// <summary>
    /// Guides the user through creating a new booking: selects dates, picks one or
    /// more available rooms with guest count, confirms the price, finds or creates
    /// the customer by phone number, and saves the booking.
    /// Returns to the menu without saving if the dates are invalid or the user cancels.
    /// </summary>
    public void CreateBooking()
    {
        Console.Clear();

        Console.WriteLine("--- Ny bokning ---");
        DateTime arrival = ConsoleInputReader.ReadDateTime("Skriv önskat datum för ankomst: ");
        DateTime departure = ConsoleInputReader.ReadDateTime("Skriv önskat datum för avresa: ");

        // Try call method to find rooms available for selected period
        List<AvailableStandard> availableStandards;
        try
        {
            availableStandards = _roomService.FindAvailableRooms(arrival, departure);
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
            return;
        }
        bool hasFreeRooms = HasFreeRooms(availableStandards);
        if (!hasFreeRooms)
        {
            Console.WriteLine("Fullbokat, finns inga tillgängliga rum dessa datum");
            return;
        }

        List<ChosenRoom> chosenRooms = SelectRooms(availableStandards);

        Console.Clear();

        //Let user see total price and rooms selected before accept booking
        PrintConfirmation(chosenRooms, arrival, departure);

        bool continueToBooking = ConsoleInputReader.ReadYesOrNo("Vill du gå vidare och boka?");

        //Go back to menu if user stop booking
        if (!continueToBooking)
        {
            Console.WriteLine("Bokningen avbröts.");
            return;
        }
        Customer customer = AddCustomerToBooking();
        Console.Clear();

        //Call method for saving booking created in this method
        int bookingId = _bookingService.CreateBooking(customer.Id, chosenRooms, arrival, departure);

        //Print out confirmation for user
        //Reuse method for selected room and dates in booking
        Console.WriteLine("---BOKNINGSBEKRÄFTELSE---");
        Console.WriteLine($"Bokningsnummer: {bookingId}");
        Console.WriteLine($"Gäst: {customer.Name}");

        PrintConfirmation(chosenRooms, arrival, departure);

        Console.WriteLine($"--- Tack för din bokning! ---");
    }

    private List<ChosenRoom> SelectRooms(List<AvailableStandard> availableStandards)
    {
        List<ChosenRoom> chosenRooms = [];
        while (true)
        {
            //Get all available rooms and present them to customer
            ShowAvailableRooms(availableStandards);

            //Select room to add on booking
            Console.WriteLine();
            Console.WriteLine("--- Välj rum ---");
            int selectRoom = ConsoleInputReader.ReadInt("Rumsnummer: ");

            //Match number to index in list.
            int choice = selectRoom - 1;

            //Business logic, you can't select room that are fully booked.
            if (choice >= availableStandards.Count || availableStandards[choice].FreeRooms == 0)
            {
                Console.WriteLine("Du måste välja ett ledigt rum från listan.");
                ConsoleInputReader.WaitForAnyKey();
                continue;
            }
            int beds = availableStandards[choice].Standard.Beds;
            int guests = ReadGuestCount(beds);

            //Saves room to list that hold all rooms selected for this booking
            chosenRooms.Add(
                new ChosenRoom
                {
                    Standard = availableStandards[choice].Standard,
                    GuestCount = guests,
                }
            );

            //Update FreeRooms so no room can be booked twice.
            availableStandards[choice].FreeRooms--;
            bool hasFreeRooms = HasFreeRooms(availableStandards);
            if (!hasFreeRooms)
            {
                Console.WriteLine("Fullbokat, du har valt det sista lediga rummet.");
                ConsoleInputReader.WaitForAnyKey();
                break;
            }

            bool addRoom = ConsoleInputReader.ReadYesOrNo("Vill du lägga till fler rum?");
            if (!addRoom)
                break;
        }
        return chosenRooms;
    }

    private void ShowAvailableRooms(List<AvailableStandard> availableStandards)
    {
        Console.WriteLine();
        Console.WriteLine("--- Lediga rum ---");
        for (int i = 0; i < availableStandards.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {availableStandards[i].Standard.Description} "
                    + $"{availableStandards[i].Standard.Beds} bäddar "
                    + $"{availableStandards[i].Standard.Price} kr/natt "
                    + $"{availableStandards[i].FreeRooms} lediga "
            );
        }
    }

    private bool HasFreeRooms(List<AvailableStandard> availableStandards)
    {
        bool hasFreeRooms = availableStandards.Any(r => r.FreeRooms > 0);
        return hasFreeRooms;
    }

    private int ReadGuestCount(int beds)
    {
        //Business logic, you can't book more guests than bed count
        int guests = ConsoleInputReader.ReadInt("Ange antalet gäster i rummet: ");
        while (guests > beds)
        {
            Console.WriteLine($"Rummet kan inte ha mer än {beds} gäster.");
            guests = ConsoleInputReader.ReadInt("Ange antalet gäster i rummet: ");
        }
        return guests;
    }

    private Customer AddCustomerToBooking()
    {
        //connect customer to booking

        Console.WriteLine();
        Console.WriteLine("--- Kunduppgifter ---");

        while (true)
        {
            try
            {
                //Search if customer already exist
                string phoneNumber = ConsoleInputReader.ReadNonEmptyText("Kundens telefonnummer: ");
                Customer? customer = _customerService.SearchCustomerToBooking(phoneNumber);

                //Found customer move on to call method for createbooking
                if (customer != null)
                {
                    Console.WriteLine($"Kund hittad: {customer.Name}");
                    ConsoleInputReader.WaitForAnyKey();
                    return customer;
                }
                //No customer found, check input before adding new customer
                else
                {
                    bool correctNumber = ConsoleInputReader.ReadYesOrNo(
                        $"Stämmer numret {phoneNumber}?"
                    );

                    //Go back to searchcustomer again
                    if (!correctNumber)
                        continue;

                    //Add new customer info
                    Console.WriteLine("--- Lägg till ny kund ---");
                    string name = ConsoleInputReader.ReadNonEmptyText("För- och efternamn: ");
                    string? email = ConsoleInputReader.ReadOptionalText(
                        "Email (kan lämnas tomt): "
                    );

                    //call method for saving customer info and end loop
                    int customerId = _customerService.CreateCustomer(name, phoneNumber, email);
                    return new Customer
                    {
                        Id = customerId,
                        Name = name,
                        PhoneNumber = phoneNumber,
                        Email = email,
                    };
                }
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
                ConsoleInputReader.WaitForAnyKey();
            }
        }
    }

    /// <summary>
    /// Prints a summary of the booking: dates, each chosen room with
    /// description, guest count and price per night, and the total price.
    /// Used both before the user accepts the booking and in the final confirmation.
    /// </summary>
    /// <param name="chosenRooms">The rooms selected for this booking.</param>
    /// <param name="arrival">Arrival date.</param>
    /// <param name="departure">Departure date. Must be after arrival.</param>
    private void PrintConfirmation(
        List<ChosenRoom> chosenRooms,
        DateTime arrival,
        DateTime departure
    )
    {
        //Call method to calculate total price
        decimal totalPrice = _bookingService.CalculatePrice(chosenRooms, arrival, departure);

        //Print out selected dates
        Console.WriteLine($"{arrival:yyyy-MM-dd} - {departure:yyyy-MM-dd}");

        //Print out every specific room and description
        foreach (ChosenRoom room in chosenRooms)
        {
            string guestWord = room.GuestCount > 1 ? "gäster" : "gäst";
            Console.WriteLine(
                $"{room.Standard.Description} {room.GuestCount} {guestWord} "
                    + $"{room.Standard.Price} kr/natt."
            );
        }

        Console.WriteLine($"Totalpris: {totalPrice} kr");
    }

    public void CancelBooking()
    {
        Console.Clear();
        Console.WriteLine("--- Avbokning ---");
        List<BookedRoom> cancellableBookings = _bookingService.GetCancellableBookings();
        //Go back to menu if no booking is found
        if (cancellableBookings.Count == 0)
        {
            Console.WriteLine("Det finns inga bokningar att avboka.");
            return;
        }

        BookingListHelper.ShowBookings(cancellableBookings);
        int bookingNumber = BookingListHelper.ReadBookingNumber(cancellableBookings);
        bool cancel = ConsoleInputReader.ReadYesOrNo(
            $"Vill du avboka bokning nummer {bookingNumber}? "
        );
        if (!cancel)
        {
            Console.WriteLine($"Bokning {bookingNumber} är fortsatt aktiv.");
            return;
        }

        _bookingService.CancelBooking(bookingNumber);
        Console.WriteLine($"Bokning {bookingNumber} är nu avbokad.");
    }
}
