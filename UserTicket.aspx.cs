using System;

public partial class UserTicket : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlCustomer.DataSource = OracleDb.GetDataTable(
                "SELECT customer_id, customer_name FROM Customer ORDER BY customer_name");
            ddlCustomer.DataTextField = "CUSTOMER_NAME";
            ddlCustomer.DataValueField = "CUSTOMER_ID";
            ddlCustomer.DataBind();
            txtFromDate.Text = DateTime.Today.ToString("yyyy-MM-dd");
        }
    }

    protected void btnLoadUserTicket_Click(object sender, EventArgs e)
    {
        try
        {
            gvUserTicket.DataSource = OracleDb.GetDataTable(
                "SELECT c.customer_id, c.customer_name, c.customer_email, b.booking_id, TO_CHAR(b.booking_time, 'YYYY-MM-DD HH24:MI') AS booking_time, t.ticket_id, t.seat_number, t.payment_status, t.ticket_status, m.movie_name, TO_CHAR(s.show_date, 'YYYY-MM-DD') AS show_date, s.show_time FROM Customer c INNER JOIN Booking b ON c.customer_id = b.customer_id INNER JOIN Ticket t ON b.booking_id = t.booking_id INNER JOIN Showtime s ON t.show_id = s.show_id INNER JOIN Movie m ON s.movie_id = m.movie_id WHERE c.customer_id = :customer_id AND b.booking_time >= :from_date AND b.booking_time < ADD_MONTHS(:from_date, 6) ORDER BY b.booking_time, t.ticket_id",
                OracleDb.Param("customer_id", FormInput.ParseInt(ddlCustomer.SelectedValue)),
                OracleDb.Param("from_date", FormInput.ParseDate(txtFromDate.Text)));
            gvUserTicket.DataBind();

            lblUserTicketStatus.Text = "Report loaded for the selected six-month period.";
            lblUserTicketStatus.CssClass = "status-message status-success";
        }
        catch (Exception ex)
        {
            lblUserTicketStatus.Text = ex.Message;
            lblUserTicketStatus.CssClass = "status-message status-error";
        }
    }
}
