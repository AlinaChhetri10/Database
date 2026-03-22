using System.Data.OracleClient;

public static class CascadeDeleteService
{
    public static void DeleteMovie(int movieId)
    {
        OracleDb.ExecuteInTransaction((connection, transaction) =>
        {
            Execute(connection, transaction, "DELETE FROM Ticket WHERE show_id IN (SELECT show_id FROM Showtime WHERE movie_id = :movie_id)", OracleDb.Param("movie_id", movieId));
            Execute(connection, transaction, "DELETE FROM Show_Price WHERE show_id IN (SELECT show_id FROM Showtime WHERE movie_id = :movie_id)", OracleDb.Param("movie_id", movieId));
            Execute(connection, transaction, "DELETE FROM Showtime WHERE movie_id = :movie_id", OracleDb.Param("movie_id", movieId));
            DeleteOrphanBookings(connection, transaction);
            Execute(connection, transaction, "DELETE FROM Movie WHERE movie_id = :movie_id", OracleDb.Param("movie_id", movieId));
        });
    }

    public static void DeleteCustomer(int customerId)
    {
        OracleDb.ExecuteInTransaction((connection, transaction) =>
        {
            Execute(connection, transaction, "DELETE FROM Ticket WHERE booking_id IN (SELECT booking_id FROM Booking WHERE customer_id = :customer_id)", OracleDb.Param("customer_id", customerId));
            Execute(connection, transaction, "DELETE FROM Booking WHERE customer_id = :customer_id", OracleDb.Param("customer_id", customerId));
            Execute(connection, transaction, "DELETE FROM Customer WHERE customer_id = :customer_id", OracleDb.Param("customer_id", customerId));
        });
    }

    public static void DeleteTheatre(int theatreId)
    {
        OracleDb.ExecuteInTransaction((connection, transaction) =>
        {
            Execute(connection, transaction, "DELETE FROM Ticket WHERE show_id IN (SELECT s.show_id FROM Showtime s INNER JOIN Hall h ON s.hall_id = h.hall_id WHERE h.theatre_id = :theatre_id)", OracleDb.Param("theatre_id", theatreId));
            Execute(connection, transaction, "DELETE FROM Show_Price WHERE show_id IN (SELECT s.show_id FROM Showtime s INNER JOIN Hall h ON s.hall_id = h.hall_id WHERE h.theatre_id = :theatre_id)", OracleDb.Param("theatre_id", theatreId));
            Execute(connection, transaction, "DELETE FROM Showtime WHERE hall_id IN (SELECT hall_id FROM Hall WHERE theatre_id = :theatre_id)", OracleDb.Param("theatre_id", theatreId));
            DeleteOrphanBookings(connection, transaction);
            Execute(connection, transaction, "DELETE FROM Hall WHERE theatre_id = :theatre_id", OracleDb.Param("theatre_id", theatreId));
            Execute(connection, transaction, "DELETE FROM Theatre WHERE theatre_id = :theatre_id", OracleDb.Param("theatre_id", theatreId));
        });
    }

    public static void DeleteHall(int hallId)
    {
        OracleDb.ExecuteInTransaction((connection, transaction) =>
        {
            Execute(connection, transaction, "DELETE FROM Ticket WHERE show_id IN (SELECT show_id FROM Showtime WHERE hall_id = :hall_id)", OracleDb.Param("hall_id", hallId));
            Execute(connection, transaction, "DELETE FROM Show_Price WHERE show_id IN (SELECT show_id FROM Showtime WHERE hall_id = :hall_id)", OracleDb.Param("hall_id", hallId));
            Execute(connection, transaction, "DELETE FROM Showtime WHERE hall_id = :hall_id", OracleDb.Param("hall_id", hallId));
            DeleteOrphanBookings(connection, transaction);
            Execute(connection, transaction, "DELETE FROM Hall WHERE hall_id = :hall_id", OracleDb.Param("hall_id", hallId));
        });
    }

    public static void DeleteShowtime(int showId)
    {
        OracleDb.ExecuteInTransaction((connection, transaction) =>
        {
            Execute(connection, transaction, "DELETE FROM Ticket WHERE show_id = :show_id", OracleDb.Param("show_id", showId));
            Execute(connection, transaction, "DELETE FROM Show_Price WHERE show_id = :show_id", OracleDb.Param("show_id", showId));
            Execute(connection, transaction, "DELETE FROM Showtime WHERE show_id = :show_id", OracleDb.Param("show_id", showId));
            DeleteOrphanBookings(connection, transaction);
        });
    }

    public static void DeleteBooking(int bookingId)
    {
        OracleDb.ExecuteInTransaction((connection, transaction) =>
        {
            Execute(connection, transaction, "DELETE FROM Ticket WHERE booking_id = :booking_id", OracleDb.Param("booking_id", bookingId));
            Execute(connection, transaction, "DELETE FROM Booking WHERE booking_id = :booking_id", OracleDb.Param("booking_id", bookingId));
        });
    }

    private static void DeleteOrphanBookings(OracleConnection connection, OracleTransaction transaction)
    {
        Execute(connection, transaction, "DELETE FROM Booking b WHERE NOT EXISTS (SELECT 1 FROM Ticket t WHERE t.booking_id = b.booking_id)");
    }

    private static void Execute(OracleConnection connection, OracleTransaction transaction, string sql, params OracleParameter[] parameters)
    {
        using (var command = new OracleCommand(sql, connection))
        {
            command.Transaction = transaction;
            if (parameters != null)
            {
                command.Parameters.AddRange(parameters);
            }

            command.ExecuteNonQuery();
        }
    }
}
