using JustTickIt.DataAccess.Model;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace JustTickIt.DataAccess.DatabaseAccess
{
    public class TicketAccess : ITicketAccess
    {

        private readonly string? _connectionString;

        public TicketAccess(IConfiguration inConfig)
        {
            _connectionString = inConfig.GetConnectionString("JustTickItConnection");
        }


        //Opretter ny ticket i DB og returnerer ticketId
        public int CreateTicket(int seatNo, int pItemId, int orderId)
        {
            string queryString =
                @"INSERT INTO Ticket (seatNo, pItemId, orderId)
                  OUTPUT INSERTED.ticketId
                  VALUES (@seatNo, @pItemId, @orderId)";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(queryString, con))
            {
                cmd.Parameters.AddWithValue("@seatNo", seatNo);
                cmd.Parameters.AddWithValue("@pItemId", pItemId);
                cmd.Parameters.AddWithValue("@orderId", orderId);

                con.Open();

                //ExecuteScalar returnerer det generede ticketID værdi
                return (int)cmd.ExecuteScalar();
            }
        }
        //Sletter en ticket via ticketId og returnerer true hvis success
        public bool DeleteTicket(int ticketNo)
        {
            string queryString = "DELETE FROM Ticket WHERE ticketId = @ticketId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(queryString, con))
            {

                cmd.Parameters.AddWithValue("@ticketId", ticketNo);

                con.Open();

                //ExecuteNonQuery returnerer antal rækker som er påvirket af sletningen hvis det er >0
                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
        }

        //Henter alle tickets ticketId
        public IEnumerable<Ticket>? GetAllTickets()
        {
            List<Ticket>? tickets = new List<Ticket>();

            Ticket readTicket;
            string queryString = @" 
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT ticketId, seatNo, pItemId, orderId FROM Ticket";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                con.Open();
                // execute the command and get a reader object
                SqlDataReader ticketReader = readCommand.ExecuteReader();

                //Læser alle rækker igennem
                while (ticketReader.Read())
                {
                    readTicket = GetTicketFromReader(ticketReader);
                    tickets.Add(readTicket);
                }
            }
            return tickets;
        }


        //Wrapper metode
        public IEnumerable<Ticket> GetTickets()
        {
            return GetAllTickets();
        }

        //Henter en ticket via id
        public Ticket? GetTicketById(int ticketId)
        {
            string queryString = @" 
         SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

         SELECT ticketId, seatNo, pItemId, orderId FROM Ticket WHERE ticketId = @ticketId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                // perpare the Sql Command by adding the parameter values
                readCommand.Parameters.AddWithValue("@ticketId", ticketId);
 
                con.Open();
                // execute the command and get a reader object
                SqlDataReader TicketReader = readCommand.ExecuteReader();

                if (TicketReader.Read())
                {
                    return GetTicketFromReader(TicketReader);

                }
                return null;
            }
        }
        //henter ticket via orderId
        public IEnumerable<Ticket> GetTicketsByOrderId(int orderId)
        {
            List<Ticket> foundTickets = new List<Ticket>();

            string queryString = @"
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT ticketId, seatNo, pItemId, orderId FROM Ticket WHERE orderId = @orderId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                readCommand.Parameters.AddWithValue("@orderId", orderId);

                con.Open();
                SqlDataReader ticketReader = readCommand.ExecuteReader();

                while (ticketReader.Read())
                {
                    Ticket ticket = GetTicketFromReader(ticketReader);
                    foundTickets.Add(ticket);
                }
            }
            return foundTickets;
        }
        //henter en liste af reserverede sædenumre for et bestemt pItemId.
        public IEnumerable<int> GetReservedSeatsFromValidTickets(int pItemId)
        {
            List<int> seatNumbers = new List<int>();
            string queryString =

                @" 
            SET TRANSACTION ISOLATION LEVEL READ UNCOMMITTED;

            SELECT seatNo FROM Ticket WHERE pItemId = @pItemId";

            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand readCommand = new SqlCommand(queryString, con))
            {
                readCommand.Parameters.AddWithValue("@pitemId", pItemId);

                con.Open();
                SqlDataReader reader = readCommand.ExecuteReader();

                while (reader.Read())
                {
                    seatNumbers.Add(reader.GetInt32(0));
                }
            }
            return seatNumbers;
        }

        //Konverterer en database række til et Ticket objekt
        private Ticket GetTicketFromReader(SqlDataReader TicketReader)
        {
            int ticketId = TicketReader.GetInt32(TicketReader.GetOrdinal("ticketId"));
            int seatNo = TicketReader.GetInt32(TicketReader.GetOrdinal("seatNo"));
            int pItemId = TicketReader.GetInt32(TicketReader.GetOrdinal("pItemId"));
            int orderId = TicketReader.GetInt32(TicketReader.GetOrdinal("orderId"));

            Ticket foundTicket = new Ticket()
            {
                TicketId = ticketId,
                SeatNo = seatNo,
                PItemId = pItemId,
                OrderId = orderId
            };
            return foundTicket;
        }
    }
}

