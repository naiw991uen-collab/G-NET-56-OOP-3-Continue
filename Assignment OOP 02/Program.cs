//using Assignment_OOP_02.Cinema;

namespace Assignment_OOP_02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Part02 Assignment02

            //Cinema.Cinema cinema = new Cinema.Cinema();
            //Console.WriteLine("========== Ticket Booking ==========");
            //Console.WriteLine();
            //// Ask the user to enter data for 3 tickets and validation for everything
            //for (int i = 1; i <= 3; i++)
            //{
            //    Console.WriteLine($"Enter data for Ticket {i}:");
            //    string movieName;
            //    bool IsMovieValid = false;

            //    do
            //    {
            //        Console.Write("Enter Movie Name: ");
            //        movieName = Console.ReadLine();
            //        IsMovieValid = !string.IsNullOrWhiteSpace(movieName) && !movieName.Any(char.IsDigit);

            //        if (!IsMovieValid)
            //        {
            //            Console.WriteLine("Invalid Name! Movie Name can not be empty");
            //        }
            //    } while (!IsMovieValid);

            //    int ticketType;
            //    bool IsTypeValid = false;

            //    do
            //    {
            //        Console.Write("Ticket Type(0 = Standard, 1 = VIP, 2 = IMAX): ");
            //        string input = Console.ReadLine();
            //        IsTypeValid = int.TryParse(input, out ticketType) && ticketType >= 0 && ticketType <= 2;
            //        if (!IsTypeValid)
            //        {
            //            Console.WriteLine("Invalid choise! Please enter 0 or 1 or 2 only.");
            //        }
            //    } while (!IsTypeValid);
            //    TicketType type = (TicketType)ticketType;

            //    char row = ' ';
            //    bool IsRowValid = false;

            //    do
            //    {
            //        Console.Write("Seat Row(A-Z): ");
            //        string input = Console.ReadLine();
            //        IsRowValid = !string.IsNullOrEmpty(input) && char.IsUpper(input[0]);
            //        if (!IsRowValid)
            //        {
            //            Console.WriteLine("Invalid Row! Please enter a single and capital letter");
            //        }
            //        else
            //        {
            //            row = char.ToUpper(input[0]);
            //        }
            //    } while (!IsRowValid);

            //    int seatNumber;
            //    bool IsSeatNumberValid = false;
            //    do
            //    {
            //        Console.Write("Seat Number: ");
            //        string input = Console.ReadLine();
            //        IsSeatNumberValid = int.TryParse(input, out seatNumber) && seatNumber > 0;
            //        if (!IsSeatNumberValid)
            //        {
            //            Console.WriteLine("Invalid Number! Please enter a positive number.");
            //        }
            //    } while (!IsSeatNumberValid);

            //    double price;
            //    bool IsPriceValid = false;
            //    do
            //    {
            //        Console.Write("Enter Price: ");
            //        string input = Console.ReadLine();
            //        IsPriceValid = double.TryParse(input, out price) && price > 0;
            //        if (!IsPriceValid)
            //        {
            //            Console.WriteLine("Invalid Number! Please enter a positive number.");
            //        }
            //    } while (!IsPriceValid);

            //    Seat seat = new Seat(row, seatNumber);
            //    Ticket ticket = new Ticket(movieName, type, seat, price);
            //    cinema.AddTicket(ticket);

            //    Console.WriteLine();

            //}

            ////  Print all 3 tickets
            //Console.WriteLine("========== All Tickets ==========");
            //Console.WriteLine();

            //for (int i = 0; i < 3; i++)
            //{
            //    Ticket t = cinema[i];
            //    if (t != null)
            //        Console.WriteLine($"Ticket #{t.TicketId} | {t.MovieName} | {t.Type} | Seat: {t.Seat.Row}-{t.Seat.Number} | Price: {t.Price} EGB | After Tax: {t.PriceAfterTax:F1} EGB");


            //}
            //Console.WriteLine();


            //// Search movie
            //Console.WriteLine("========== Search by Movie ==========");
            //Console.Write("Enter movie name to search: ");
            //string SearchName = Console.ReadLine();

            //Ticket SearchTicket = cinema[SearchName];

            //if (SearchTicket != null)
            //{
            //    Console.WriteLine($"Found: Ticket#{SearchTicket.TicketId} | {SearchTicket.MovieName} | {SearchTicket.Type} | Seat: {SearchTicket.Seat.Row}-{SearchTicket.Seat.Number} | Price: {SearchTicket.Price} EGB");
            //}
            //else 
            //{
            //    Console.WriteLine("Movie not found");
            //}
            //Console.WriteLine();

            //// Print the total tickets sold
            //Console.WriteLine("========== Statistics ==========");
            //Console.WriteLine($"Total Tickets Sold: {Ticket.GetTotalTicketsSold()}");

            //Console.WriteLine();

            //// Generat 2 booking references
            //Console.WriteLine($"Booking Reference 1: {BookingUtility.GenerateBookingReference()}");
            //Console.WriteLine($"Booking Reference 2: {BookingUtility.GenerateBookingReference()}");
            //Console.WriteLine();

            //// Print Group Discount 
            //int GroupCount = 5;
            //double GroupPrice = 80;

            //double FinalGroupPrice = BookingUtility.CalcGroupDiscount(GroupCount, GroupPrice);
            //Console.WriteLine($"Group Discount (5 tickets x 80 EGB): {FinalGroupPrice} EGP (10% off applied)");


            #endregion
        }
    }
}
