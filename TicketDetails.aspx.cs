using System;
using System.Data;

public partial class TicketDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindCustomerDropdown();
            BindBookingDropdown();
            BindShowDropdown();
            BindBookings();
            BindTickets();
            SetBookingKeyFieldState(false);
            SetTicketKeyFieldState(false);
        }
    }

    protected void btnAddBooking_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "INSERT INTO Booking (booking_id, customer_id, booking_time, no_of_seats, booking_status) VALUES (:booking_id, :customer_id, :booking_time, :no_of_seats, :booking_status)",
                OracleDb.Param("booking_id", FormInput.ParseInt(txtBookingId.Text)),
                OracleDb.Param("customer_id", FormInput.ParseInt(ddlBookingCustomer.SelectedValue)),
                OracleDb.Param("booking_time", FormInput.ParseTimestamp(txtBookingTime.Text)),
                OracleDb.Param("no_of_seats", FormInput.ParseInt(txtNoOfSeats.Text)),
                OracleDb.Param("booking_status", txtBookingStatus.Text.Trim()));

            BindBookings();
            BindBookingDropdown();
            ClearBookingForm();
            SetBookingStatus("Booking added successfully.", true);
        }
        catch (Exception ex)
        {
            SetBookingStatus(CrudMessageFormatter.Format(ex, "booking", "add"), false);
        }
    }

    protected void btnUpdateBooking_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "UPDATE Booking SET customer_id = :customer_id, booking_time = :booking_time, no_of_seats = :no_of_seats, booking_status = :booking_status WHERE booking_id = :booking_id",
                OracleDb.Param("customer_id", FormInput.ParseInt(ddlBookingCustomer.SelectedValue)),
                OracleDb.Param("booking_time", FormInput.ParseTimestamp(txtBookingTime.Text)),
                OracleDb.Param("no_of_seats", FormInput.ParseInt(txtNoOfSeats.Text)),
                OracleDb.Param("booking_status", txtBookingStatus.Text.Trim()),
                OracleDb.Param("booking_id", FormInput.ParseInt(txtBookingId.Text)));

            BindBookings();
            BindBookingDropdown();
            SetBookingStatus("Booking updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetBookingStatus(CrudMessageFormatter.Format(ex, "booking", "update"), false);
        }
    }

    protected void btnDeleteBooking_Click(object sender, EventArgs e)
    {
        try
        {
            CascadeDeleteService.DeleteBooking(FormInput.ParseInt(txtBookingId.Text));

            BindBookings();
            BindBookingDropdown();
            BindTickets();
            ClearBookingForm();
            SetBookingStatus("Booking deleted successfully. Related tickets were removed.", true);
        }
        catch (Exception ex)
        {
            SetBookingStatus(CrudMessageFormatter.Format(ex, "booking", "delete", "tickets"), false);
        }
    }

    protected void btnClearBooking_Click(object sender, EventArgs e)
    {
        ClearBookingForm();
        SetBookingStatus(string.Empty, true);
    }

    protected void gvBookings_SelectedIndexChanged(object sender, EventArgs e)
    {
        int bookingId = Convert.ToInt32(gvBookings.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT booking_id, customer_id, TO_CHAR(booking_time, 'YYYY-MM-DD HH24:MI') AS booking_time, no_of_seats, booking_status FROM Booking WHERE booking_id = :booking_id",
            OracleDb.Param("booking_id", bookingId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtBookingId.Text = row["BOOKING_ID"].ToString();
            ddlBookingCustomer.SelectedValue = row["CUSTOMER_ID"].ToString();
            txtBookingTime.Text = row["BOOKING_TIME"].ToString();
            txtNoOfSeats.Text = row["NO_OF_SEATS"].ToString();
            txtBookingStatus.Text = row["BOOKING_STATUS"].ToString();
            SetBookingKeyFieldState(true);
            SetBookingStatus("Booking loaded into the form.", true);
        }
    }

    protected void btnAddTicket_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "INSERT INTO Ticket (ticket_id, booking_id, show_id, seat_number, price_per_ticket, payment_status, ticket_status) VALUES (:ticket_id, :booking_id, :show_id, :seat_number, :price_per_ticket, :payment_status, :ticket_status)",
                OracleDb.Param("ticket_id", FormInput.ParseInt(txtTicketId.Text)),
                OracleDb.Param("booking_id", FormInput.ParseInt(ddlTicketBooking.SelectedValue)),
                OracleDb.Param("show_id", FormInput.ParseInt(ddlTicketShow.SelectedValue)),
                OracleDb.Param("seat_number", txtSeatNumber.Text.Trim()),
                OracleDb.Param("price_per_ticket", FormInput.ParseDecimal(txtPricePerTicket.Text)),
                OracleDb.Param("payment_status", txtPaymentStatus.Text.Trim()),
                OracleDb.Param("ticket_status", txtTicketStatus.Text.Trim()));

            BindTickets();
            ClearTicketForm();
            SetTicketStatus("Ticket added successfully.", true);
        }
        catch (Exception ex)
        {
            SetTicketStatus(CrudMessageFormatter.Format(ex, "ticket", "add"), false);
        }
    }

    protected void btnUpdateTicket_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "UPDATE Ticket SET booking_id = :booking_id, show_id = :show_id, seat_number = :seat_number, price_per_ticket = :price_per_ticket, payment_status = :payment_status, ticket_status = :ticket_status WHERE ticket_id = :ticket_id",
                OracleDb.Param("booking_id", FormInput.ParseInt(ddlTicketBooking.SelectedValue)),
                OracleDb.Param("show_id", FormInput.ParseInt(ddlTicketShow.SelectedValue)),
                OracleDb.Param("seat_number", txtSeatNumber.Text.Trim()),
                OracleDb.Param("price_per_ticket", FormInput.ParseDecimal(txtPricePerTicket.Text)),
                OracleDb.Param("payment_status", txtPaymentStatus.Text.Trim()),
                OracleDb.Param("ticket_status", txtTicketStatus.Text.Trim()),
                OracleDb.Param("ticket_id", FormInput.ParseInt(txtTicketId.Text)));

            BindTickets();
            SetTicketStatus("Ticket updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetTicketStatus(CrudMessageFormatter.Format(ex, "ticket", "update"), false);
        }
    }

    protected void btnDeleteTicket_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "DELETE FROM Ticket WHERE ticket_id = :ticket_id",
                OracleDb.Param("ticket_id", FormInput.ParseInt(txtTicketId.Text)));

            BindTickets();
            ClearTicketForm();
            SetTicketStatus("Ticket deleted successfully.", true);
        }
        catch (Exception ex)
        {
            SetTicketStatus(CrudMessageFormatter.Format(ex, "ticket", "delete"), false);
        }
    }

    protected void btnClearTicket_Click(object sender, EventArgs e)
    {
        ClearTicketForm();
        SetTicketStatus(string.Empty, true);
    }

    protected void gvTickets_SelectedIndexChanged(object sender, EventArgs e)
    {
        int ticketId = Convert.ToInt32(gvTickets.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT ticket_id, booking_id, show_id, seat_number, price_per_ticket, payment_status, ticket_status FROM Ticket WHERE ticket_id = :ticket_id",
            OracleDb.Param("ticket_id", ticketId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtTicketId.Text = row["TICKET_ID"].ToString();
            ddlTicketBooking.SelectedValue = row["BOOKING_ID"].ToString();
            ddlTicketShow.SelectedValue = row["SHOW_ID"].ToString();
            txtSeatNumber.Text = row["SEAT_NUMBER"].ToString();
            txtPricePerTicket.Text = row["PRICE_PER_TICKET"].ToString();
            txtPaymentStatus.Text = row["PAYMENT_STATUS"].ToString();
            txtTicketStatus.Text = row["TICKET_STATUS"].ToString();
            SetTicketKeyFieldState(true);
            SetTicketStatus("Ticket loaded into the form.", true);
        }
    }

    private void BindCustomerDropdown()
    {
        ddlBookingCustomer.DataSource = OracleDb.GetDataTable(
            "SELECT customer_id, customer_name FROM Customer ORDER BY customer_name");
        ddlBookingCustomer.DataTextField = "CUSTOMER_NAME";
        ddlBookingCustomer.DataValueField = "CUSTOMER_ID";
        ddlBookingCustomer.DataBind();
    }

    private void BindBookingDropdown()
    {
        ddlTicketBooking.DataSource = OracleDb.GetDataTable(
            "SELECT booking_id, 'Booking ' || booking_id || ' - ' || booking_status AS booking_label FROM Booking ORDER BY booking_id");
        ddlTicketBooking.DataTextField = "BOOKING_LABEL";
        ddlTicketBooking.DataValueField = "BOOKING_ID";
        ddlTicketBooking.DataBind();
    }

    private void BindShowDropdown()
    {
        ddlTicketShow.DataSource = OracleDb.GetDataTable(
            "SELECT s.show_id, m.movie_name || ' - ' || TO_CHAR(s.show_date, 'YYYY-MM-DD') || ' ' || s.show_time AS show_label FROM Showtime s INNER JOIN Movie m ON s.movie_id = m.movie_id ORDER BY s.show_id");
        ddlTicketShow.DataTextField = "SHOW_LABEL";
        ddlTicketShow.DataValueField = "SHOW_ID";
        ddlTicketShow.DataBind();
    }

    private void BindBookings()
    {
        gvBookings.DataSource = OracleDb.GetDataTable(
            "SELECT b.booking_id, c.customer_name, TO_CHAR(b.booking_time, 'YYYY-MM-DD HH24:MI') AS booking_time, b.no_of_seats, b.booking_status FROM Booking b INNER JOIN Customer c ON b.customer_id = c.customer_id ORDER BY b.booking_id");
        gvBookings.DataBind();
    }

    private void BindTickets()
    {
        gvTickets.DataSource = OracleDb.GetDataTable(
            "SELECT t.ticket_id, t.booking_id, m.movie_name || ' - ' || TO_CHAR(s.show_date, 'YYYY-MM-DD') || ' ' || s.show_time AS show_label, t.seat_number, t.price_per_ticket, t.payment_status, t.ticket_status FROM Ticket t INNER JOIN Showtime s ON t.show_id = s.show_id INNER JOIN Movie m ON s.movie_id = m.movie_id ORDER BY t.ticket_id");
        gvTickets.DataBind();
    }

    private void ClearBookingForm()
    {
        txtBookingId.Text = string.Empty;
        txtBookingTime.Text = string.Empty;
        txtNoOfSeats.Text = string.Empty;
        txtBookingStatus.Text = string.Empty;
        gvBookings.SelectedIndex = -1;
        if (ddlBookingCustomer.Items.Count > 0)
        {
            ddlBookingCustomer.SelectedIndex = 0;
        }
        SetBookingKeyFieldState(false);
    }

    private void ClearTicketForm()
    {
        txtTicketId.Text = string.Empty;
        txtSeatNumber.Text = string.Empty;
        txtPricePerTicket.Text = string.Empty;
        txtPaymentStatus.Text = string.Empty;
        txtTicketStatus.Text = string.Empty;
        gvTickets.SelectedIndex = -1;
        if (ddlTicketBooking.Items.Count > 0)
        {
            ddlTicketBooking.SelectedIndex = 0;
        }
        if (ddlTicketShow.Items.Count > 0)
        {
            ddlTicketShow.SelectedIndex = 0;
        }
        SetTicketKeyFieldState(false);
    }

    private void SetBookingStatus(string message, bool isSuccess)
    {
        lblBookingStatusMessage.Text = message;
        lblBookingStatusMessage.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetTicketStatus(string message, bool isSuccess)
    {
        lblTicketStatusMessage.Text = message;
        lblTicketStatusMessage.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetBookingKeyFieldState(bool isReadOnly)
    {
        txtBookingId.ReadOnly = isReadOnly;
        txtBookingId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }

    private void SetTicketKeyFieldState(bool isReadOnly)
    {
        txtTicketId.ReadOnly = isReadOnly;
        txtTicketId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }
}
