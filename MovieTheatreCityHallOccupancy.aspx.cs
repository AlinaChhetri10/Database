using System;

public partial class MovieTheatreCityHallOccupancy : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlMovieOccupancy.DataSource = OracleDb.GetDataTable(
                "SELECT movie_id, movie_name FROM Movie ORDER BY movie_name");
            ddlMovieOccupancy.DataTextField = "MOVIE_NAME";
            ddlMovieOccupancy.DataValueField = "MOVIE_ID";
            ddlMovieOccupancy.DataBind();
        }
    }

    protected void btnLoadOccupancy_Click(object sender, EventArgs e)
    {
        try
        {
            gvOccupancy.DataSource = OracleDb.GetDataTable(
                "SELECT * FROM (SELECT t.theatre_name, t.theatre_city, h.hall_name, h.hall_capacity, COUNT(CASE WHEN tk.payment_status = 'PAID' THEN 1 END) AS paid_tickets, ROUND((COUNT(CASE WHEN tk.payment_status = 'PAID' THEN 1 END) / h.hall_capacity) * 100, 2) AS occupancy_percentage FROM Showtime s INNER JOIN Hall h ON s.hall_id = h.hall_id INNER JOIN Theatre t ON h.theatre_id = t.theatre_id LEFT JOIN Ticket tk ON s.show_id = tk.show_id WHERE s.movie_id = :movie_id GROUP BY t.theatre_name, t.theatre_city, h.hall_name, h.hall_capacity ORDER BY occupancy_percentage DESC, paid_tickets DESC) WHERE ROWNUM <= 3",
                OracleDb.Param("movie_id", FormInput.ParseInt(ddlMovieOccupancy.SelectedValue)));
            gvOccupancy.DataBind();

            lblOccupancyStatus.Text = "Top three occupancy rows loaded.";
            lblOccupancyStatus.CssClass = "status-message status-success";
        }
        catch (Exception ex)
        {
            lblOccupancyStatus.Text = ex.Message;
            lblOccupancyStatus.CssClass = "status-message status-error";
        }
    }
}
