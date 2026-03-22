using System;
using System.Data;

public partial class DefaultPage : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindAnalytics();
            BindUpcomingShowtimes();
        }
    }

    private void BindAnalytics()
    {
        litTotalMovies.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Movie");
        litTotalCustomers.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Customer");
        litTotalShowtimes.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Showtime");
        litPaidTickets.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Ticket WHERE UPPER(payment_status) = 'PAID'");

        litConfirmedBookings.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Booking WHERE UPPER(booking_status) = 'CONFIRMED'");
        litPendingBookings.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Booking WHERE UPPER(booking_status) = 'PENDING'");
        litCancelledBookings.Text = GetScalarValue("SELECT COUNT(*) AS total_count FROM Booking WHERE UPPER(booking_status) = 'CANCELLED'");
    }

    private void BindUpcomingShowtimes()
    {
        gvUpcomingShowtimes.DataSource = OracleDb.GetDataTable(
            "SELECT * FROM (" +
            " SELECT m.movie_name, t.theatre_name, h.hall_name, TO_CHAR(s.show_date, 'YYYY-MM-DD') AS show_date, s.show_time" +
            " FROM Showtime s" +
            " INNER JOIN Movie m ON s.movie_id = m.movie_id" +
            " INNER JOIN Hall h ON s.hall_id = h.hall_id" +
            " INNER JOIN Theatre t ON h.theatre_id = t.theatre_id" +
            " ORDER BY s.show_date, s.show_time" +
            ") WHERE ROWNUM <= 5");
        gvUpcomingShowtimes.DataBind();
    }

    private string GetScalarValue(string sql)
    {
        DataTable table = OracleDb.GetDataTable(sql);
        if (table.Rows.Count == 0)
        {
            return "0";
        }

        return table.Rows[0][0].ToString();
    }
}
