using System;
using System.Data;
using System.Data.OracleClient;

public partial class ShowtimeDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindMovieDropdown();
            BindHallDropdown();
            BindShowtimes();
            SetKeyFieldState(false);
        }
    }

    protected void btnAddShowtime_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.ExecuteInTransaction((connection, transaction) =>
            {
                using (var showCommand = new OracleCommand("INSERT INTO Showtime (show_id, movie_id, hall_id, show_date, show_time) VALUES (:show_id, :movie_id, :hall_id, :show_date, :show_time)", connection))
                {
                    showCommand.Transaction = transaction;
                    showCommand.Parameters.AddRange(new[]
                    {
                        OracleDb.Param("show_id", FormInput.ParseInt(txtShowId.Text)),
                        OracleDb.Param("movie_id", FormInput.ParseInt(ddlMovie.SelectedValue)),
                        OracleDb.Param("hall_id", FormInput.ParseInt(ddlHall.SelectedValue)),
                        OracleDb.Param("show_date", FormInput.ParseDate(txtShowDate.Text)),
                        OracleDb.Param("show_time", txtShowTime.Text.Trim())
                    });
                    showCommand.ExecuteNonQuery();
                }

                using (var priceCommand = new OracleCommand("INSERT INTO Show_Price (show_id, base_price, holiday_price, new_release_price) VALUES (:show_id, :base_price, :holiday_price, :new_release_price)", connection))
                {
                    priceCommand.Transaction = transaction;
                    priceCommand.Parameters.AddRange(new[]
                    {
                        OracleDb.Param("show_id", FormInput.ParseInt(txtShowId.Text)),
                        OracleDb.Param("base_price", FormInput.ParseDecimal(txtBasePrice.Text)),
                        OracleDb.Param("holiday_price", FormInput.ParseNullableDecimal(txtHolidayPrice.Text)),
                        OracleDb.Param("new_release_price", FormInput.ParseNullableDecimal(txtNewReleasePrice.Text))
                    });
                    priceCommand.ExecuteNonQuery();
                }
            });

            BindShowtimes();
            ClearForm();
            SetStatus("Showtime and price added successfully.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "showtime", "add"), false);
        }
    }

    protected void btnUpdateShowtime_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.ExecuteInTransaction((connection, transaction) =>
            {
                using (var showCommand = new OracleCommand("UPDATE Showtime SET movie_id = :movie_id, hall_id = :hall_id, show_date = :show_date, show_time = :show_time WHERE show_id = :show_id", connection))
                {
                    showCommand.Transaction = transaction;
                    showCommand.Parameters.AddRange(new[]
                    {
                        OracleDb.Param("movie_id", FormInput.ParseInt(ddlMovie.SelectedValue)),
                        OracleDb.Param("hall_id", FormInput.ParseInt(ddlHall.SelectedValue)),
                        OracleDb.Param("show_date", FormInput.ParseDate(txtShowDate.Text)),
                        OracleDb.Param("show_time", txtShowTime.Text.Trim()),
                        OracleDb.Param("show_id", FormInput.ParseInt(txtShowId.Text))
                    });
                    showCommand.ExecuteNonQuery();
                }

                using (var priceCommand = new OracleCommand("UPDATE Show_Price SET base_price = :base_price, holiday_price = :holiday_price, new_release_price = :new_release_price WHERE show_id = :show_id", connection))
                {
                    priceCommand.Transaction = transaction;
                    priceCommand.Parameters.AddRange(new[]
                    {
                        OracleDb.Param("base_price", FormInput.ParseDecimal(txtBasePrice.Text)),
                        OracleDb.Param("holiday_price", FormInput.ParseNullableDecimal(txtHolidayPrice.Text)),
                        OracleDb.Param("new_release_price", FormInput.ParseNullableDecimal(txtNewReleasePrice.Text)),
                        OracleDb.Param("show_id", FormInput.ParseInt(txtShowId.Text))
                    });
                    priceCommand.ExecuteNonQuery();
                }
            });

            BindShowtimes();
            SetStatus("Showtime and price updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "showtime", "update"), false);
        }
    }

    protected void btnDeleteShowtime_Click(object sender, EventArgs e)
    {
        try
        {
            CascadeDeleteService.DeleteShowtime(FormInput.ParseInt(txtShowId.Text));

            BindShowtimes();
            ClearForm();
            SetStatus("Showtime deleted successfully. Related prices, tickets, and empty bookings were removed.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "showtime", "delete", "tickets or prices"), false);
        }
    }

    protected void btnClearShowtime_Click(object sender, EventArgs e)
    {
        ClearForm();
        SetStatus(string.Empty, true);
    }

    protected void gvShowtimes_SelectedIndexChanged(object sender, EventArgs e)
    {
        int showId = Convert.ToInt32(gvShowtimes.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT s.show_id, s.movie_id, s.hall_id, TO_CHAR(s.show_date, 'YYYY-MM-DD') AS show_date, s.show_time, sp.base_price, sp.holiday_price, sp.new_release_price FROM Showtime s INNER JOIN Show_Price sp ON s.show_id = sp.show_id WHERE s.show_id = :show_id",
            OracleDb.Param("show_id", showId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtShowId.Text = row["SHOW_ID"].ToString();
            ddlMovie.SelectedValue = row["MOVIE_ID"].ToString();
            ddlHall.SelectedValue = row["HALL_ID"].ToString();
            txtShowDate.Text = row["SHOW_DATE"].ToString();
            txtShowTime.Text = row["SHOW_TIME"].ToString();
            txtBasePrice.Text = row["BASE_PRICE"].ToString();
            txtHolidayPrice.Text = row["HOLIDAY_PRICE"].ToString();
            txtNewReleasePrice.Text = row["NEW_RELEASE_PRICE"].ToString();
            SetKeyFieldState(true);
            SetStatus("Showtime loaded into the form.", true);
        }
    }

    private void BindMovieDropdown()
    {
        ddlMovie.DataSource = OracleDb.GetDataTable(
            "SELECT movie_id, movie_name FROM Movie ORDER BY movie_name");
        ddlMovie.DataTextField = "MOVIE_NAME";
        ddlMovie.DataValueField = "MOVIE_ID";
        ddlMovie.DataBind();
    }

    private void BindHallDropdown()
    {
        ddlHall.DataSource = OracleDb.GetDataTable(
            "SELECT h.hall_id, t.theatre_name || ' - ' || h.hall_name AS hall_label FROM Hall h INNER JOIN Theatre t ON h.theatre_id = t.theatre_id ORDER BY t.theatre_name, h.hall_name");
        ddlHall.DataTextField = "HALL_LABEL";
        ddlHall.DataValueField = "HALL_ID";
        ddlHall.DataBind();
    }

    private void BindShowtimes()
    {
        gvShowtimes.DataSource = OracleDb.GetDataTable(
            "SELECT s.show_id, m.movie_name, t.theatre_name || ' - ' || h.hall_name AS hall_label, TO_CHAR(s.show_date, 'YYYY-MM-DD') AS show_date, s.show_time, sp.base_price, sp.holiday_price, sp.new_release_price FROM Showtime s INNER JOIN Movie m ON s.movie_id = m.movie_id INNER JOIN Hall h ON s.hall_id = h.hall_id INNER JOIN Theatre t ON h.theatre_id = t.theatre_id INNER JOIN Show_Price sp ON s.show_id = sp.show_id ORDER BY s.show_id");
        gvShowtimes.DataBind();
    }

    private void ClearForm()
    {
        txtShowId.Text = string.Empty;
        txtShowDate.Text = string.Empty;
        txtShowTime.Text = string.Empty;
        txtBasePrice.Text = string.Empty;
        txtHolidayPrice.Text = string.Empty;
        txtNewReleasePrice.Text = string.Empty;
        if (ddlMovie.Items.Count > 0)
        {
            ddlMovie.SelectedIndex = 0;
        }
        if (ddlHall.Items.Count > 0)
        {
            ddlHall.SelectedIndex = 0;
        }
        gvShowtimes.SelectedIndex = -1;
        SetKeyFieldState(false);
    }

    private void SetStatus(string message, bool isSuccess)
    {
        lblShowtimeStatus.Text = message;
        lblShowtimeStatus.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetKeyFieldState(bool isReadOnly)
    {
        txtShowId.ReadOnly = isReadOnly;
        txtShowId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }
}
