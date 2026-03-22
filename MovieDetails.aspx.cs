using System;
using System.Data;

public partial class MovieDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindMovies();
            SetKeyFieldState(false);
        }
    }

    protected void btnAddMovie_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "INSERT INTO Movie (movie_id, movie_name, movie_language, movie_genre, release_date) VALUES (:movie_id, :movie_name, :movie_language, :movie_genre, :release_date)",
                OracleDb.Param("movie_id", FormInput.ParseInt(txtMovieId.Text)),
                OracleDb.Param("movie_name", txtMovieName.Text.Trim()),
                OracleDb.Param("movie_language", txtMovieLanguage.Text.Trim()),
                OracleDb.Param("movie_genre", txtMovieGenre.Text.Trim()),
                OracleDb.Param("release_date", FormInput.ParseDate(txtReleaseDate.Text)));

            BindMovies();
            ClearForm();
            SetStatus("Movie added successfully.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "movie", "add"), false);
        }
    }

    protected void btnUpdateMovie_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "UPDATE Movie SET movie_name = :movie_name, movie_language = :movie_language, movie_genre = :movie_genre, release_date = :release_date WHERE movie_id = :movie_id",
                OracleDb.Param("movie_name", txtMovieName.Text.Trim()),
                OracleDb.Param("movie_language", txtMovieLanguage.Text.Trim()),
                OracleDb.Param("movie_genre", txtMovieGenre.Text.Trim()),
                OracleDb.Param("release_date", FormInput.ParseDate(txtReleaseDate.Text)),
                OracleDb.Param("movie_id", FormInput.ParseInt(txtMovieId.Text)));

            BindMovies();
            SetStatus("Movie updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "movie", "update"), false);
        }
    }

    protected void btnDeleteMovie_Click(object sender, EventArgs e)
    {
        try
        {
            CascadeDeleteService.DeleteMovie(FormInput.ParseInt(txtMovieId.Text));

            BindMovies();
            ClearForm();
            SetStatus("Movie deleted successfully. Related showtimes, prices, tickets, and empty bookings were removed.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "movie", "delete", "showtimes or tickets"), false);
        }
    }

    protected void btnClearMovie_Click(object sender, EventArgs e)
    {
        ClearForm();
        SetStatus(string.Empty, true);
    }

    protected void gvMovies_SelectedIndexChanged(object sender, EventArgs e)
    {
        int movieId = Convert.ToInt32(gvMovies.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT movie_id, movie_name, movie_language, movie_genre, TO_CHAR(release_date, 'YYYY-MM-DD') AS release_date FROM Movie WHERE movie_id = :movie_id",
            OracleDb.Param("movie_id", movieId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtMovieId.Text = row["MOVIE_ID"].ToString();
            txtMovieName.Text = row["MOVIE_NAME"].ToString();
            txtMovieLanguage.Text = row["MOVIE_LANGUAGE"].ToString();
            txtMovieGenre.Text = row["MOVIE_GENRE"].ToString();
            txtReleaseDate.Text = row["RELEASE_DATE"].ToString();
            SetKeyFieldState(true);
            SetStatus("Movie loaded into the form.", true);
        }
    }

    private void BindMovies()
    {
        gvMovies.DataSource = OracleDb.GetDataTable(
            "SELECT movie_id, movie_name, movie_language, movie_genre, TO_CHAR(release_date, 'YYYY-MM-DD') AS release_date FROM Movie ORDER BY movie_id");
        gvMovies.DataBind();
    }

    private void ClearForm()
    {
        txtMovieId.Text = string.Empty;
        txtMovieName.Text = string.Empty;
        txtMovieLanguage.Text = string.Empty;
        txtMovieGenre.Text = string.Empty;
        txtReleaseDate.Text = string.Empty;
        gvMovies.SelectedIndex = -1;
        SetKeyFieldState(false);
    }

    private void SetStatus(string message, bool isSuccess)
    {
        lblMovieStatus.Text = message;
        lblMovieStatus.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetKeyFieldState(bool isReadOnly)
    {
        txtMovieId.ReadOnly = isReadOnly;
        txtMovieId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }
}
