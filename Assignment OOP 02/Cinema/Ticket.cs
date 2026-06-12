#region Part02 Assignment02
//namespace Assignment_OOP_02.Cinema
//{
//    internal class Ticket
//    {

//        private string movieName;
//        public TicketType Type { get; set; }
//        public Seat Seat { get; set; }
//        private double price;
//        private static int ticketCounte = 0;
//        public int TicketId { get; private set; }
//        public string MovieName
//        {
//            get =>  movieName;
//            set 
//            {
//                if(!string.IsNullOrEmpty(value))
//                {
//                    movieName = value;
//                }
//            } 
//        }

//        public double Price
//        {
//            get =>  price;
//            set 
//            {
//                if(value > 0)
//                {
//                    price = value;  
//                }
//            }
//        }

//        public double PriceAfterTax => price * 1.14;


//        public Ticket(string movieName, TicketType type, Seat seat, double price)
//        {
//            this.movieName = "Uknown Movie";
//            this.price = 70.0;
//            MovieName = movieName;
//            Type = type;
//            Seat = seat;
//            Price = price;
//            ticketCounte++;
//            TicketId = ticketCounte;
//        }

//        public static int GetTotalTicketsSold() =>  ticketCounte; 

//    }
//}

#endregion