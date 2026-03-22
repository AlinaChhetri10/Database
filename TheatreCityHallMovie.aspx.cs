using System;

public partial class TheatreCityHallMovie : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            ddlHallFilter.DataSource = OracleDb.GetDataTable(
                "SELECT h.hall_id, t.theatre_name || ' - ' || t.theatre_city || ' - ' || h.hall_name AS hall_label FROM Hall h INNER JOIN Theatre t ON h.theatre_id = t.theatre_id ORDER BY t.theatre_name, h.hall_name");
            ddlHallFilter.DataTextField = "HALL_LABEL";
            ddlHallFilter.DataValueField = "HALL_ID";
            ddlHallFilter.DataBind();
        }
    }

    protected void btnLoadTheatreMovie_Click(object sender, EventArgs e)
    {
        try
        {
            gvTheatreMovie.DataSource = OracleDb.GetDataTable(
                "SELECT t.theatre_name, t.theatre_city, h.hall_name, h.hall_capacity, m.movie_name, m.movie_language, m.movie_genre, TO_CHAR(s.show_date, 'YYYY-MM-DD') AS show_date, s.show_time FROM Hall h INNER JOIN Theatre t ON h.theatre_id = t.theatre_id INNER JOIN Showtime s ON h.hall_id = s.hall_id INNER JOIN Movie m ON s.movie_id = m.movie_id WHERE h.hall_id = :hall_id ORDER BY s.show_date, s.show_time",
                OracleDb.Param("hall_id", FormInput.ParseInt(ddlHallFilter.SelectedValue)));
            gvTheatreMovie.DataBind();

            lblTheatreMovieStatus.Text = "Movie and showtime details loaded.";
            lblTheatreMovieStatus.CssClass = "status-message status-success";
        }
        catch (Exception ex)
        {
            lblTheatreMovieStatus.Text = ex.Message;
            lblTheatreMovieStatus.CssClass = "status-message status-error";
        }
    }
}
