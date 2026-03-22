using System;
using System.Data;

public partial class TheatreHallDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindTheatres();
            BindTheatreDropdown();
            BindHalls();
            SetTheatreKeyFieldState(false);
            SetHallKeyFieldState(false);
        }
    }

    protected void btnAddTheatre_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "INSERT INTO Theatre (theatre_id, theatre_name, theatre_city) VALUES (:theatre_id, :theatre_name, :theatre_city)",
                OracleDb.Param("theatre_id", FormInput.ParseInt(txtTheatreId.Text)),
                OracleDb.Param("theatre_name", txtTheatreName.Text.Trim()),
                OracleDb.Param("theatre_city", txtTheatreCity.Text.Trim()));

            RefreshAll();
            ClearTheatreForm();
            SetTheatreStatus("Theatre added successfully.", true);
        }
        catch (Exception ex)
        {
            SetTheatreStatus(CrudMessageFormatter.Format(ex, "theatre", "add"), false);
        }
    }

    protected void btnUpdateTheatre_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "UPDATE Theatre SET theatre_name = :theatre_name, theatre_city = :theatre_city WHERE theatre_id = :theatre_id",
                OracleDb.Param("theatre_name", txtTheatreName.Text.Trim()),
                OracleDb.Param("theatre_city", txtTheatreCity.Text.Trim()),
                OracleDb.Param("theatre_id", FormInput.ParseInt(txtTheatreId.Text)));

            RefreshAll();
            SetTheatreStatus("Theatre updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetTheatreStatus(CrudMessageFormatter.Format(ex, "theatre", "update"), false);
        }
    }

    protected void btnDeleteTheatre_Click(object sender, EventArgs e)
    {
        try
        {
            CascadeDeleteService.DeleteTheatre(FormInput.ParseInt(txtTheatreId.Text));

            RefreshAll();
            ClearTheatreForm();
            SetTheatreStatus("Theatre deleted successfully. Related halls, showtimes, tickets, prices, and empty bookings were removed.", true);
        }
        catch (Exception ex)
        {
            SetTheatreStatus(CrudMessageFormatter.Format(ex, "theatre", "delete", "halls, showtimes, or tickets"), false);
        }
    }

    protected void btnClearTheatre_Click(object sender, EventArgs e)
    {
        ClearTheatreForm();
        SetTheatreStatus(string.Empty, true);
    }

    protected void gvTheatres_SelectedIndexChanged(object sender, EventArgs e)
    {
        int theatreId = Convert.ToInt32(gvTheatres.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT theatre_id, theatre_name, theatre_city FROM Theatre WHERE theatre_id = :theatre_id",
            OracleDb.Param("theatre_id", theatreId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtTheatreId.Text = row["THEATRE_ID"].ToString();
            txtTheatreName.Text = row["THEATRE_NAME"].ToString();
            txtTheatreCity.Text = row["THEATRE_CITY"].ToString();
            SetTheatreKeyFieldState(true);
            SetTheatreStatus("Theatre loaded into the form.", true);
        }
    }

    protected void btnAddHall_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "INSERT INTO Hall (hall_id, theatre_id, hall_name, hall_capacity) VALUES (:hall_id, :theatre_id, :hall_name, :hall_capacity)",
                OracleDb.Param("hall_id", FormInput.ParseInt(txtHallId.Text)),
                OracleDb.Param("theatre_id", FormInput.ParseInt(ddlHallTheatre.SelectedValue)),
                OracleDb.Param("hall_name", txtHallName.Text.Trim()),
                OracleDb.Param("hall_capacity", FormInput.ParseInt(txtHallCapacity.Text)));

            BindHalls();
            ClearHallForm();
            SetHallStatus("Hall added successfully.", true);
        }
        catch (Exception ex)
        {
            SetHallStatus(CrudMessageFormatter.Format(ex, "hall", "add"), false);
        }
    }

    protected void btnUpdateHall_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "UPDATE Hall SET theatre_id = :theatre_id, hall_name = :hall_name, hall_capacity = :hall_capacity WHERE hall_id = :hall_id",
                OracleDb.Param("theatre_id", FormInput.ParseInt(ddlHallTheatre.SelectedValue)),
                OracleDb.Param("hall_name", txtHallName.Text.Trim()),
                OracleDb.Param("hall_capacity", FormInput.ParseInt(txtHallCapacity.Text)),
                OracleDb.Param("hall_id", FormInput.ParseInt(txtHallId.Text)));

            BindHalls();
            SetHallStatus("Hall updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetHallStatus(CrudMessageFormatter.Format(ex, "hall", "update"), false);
        }
    }

    protected void btnDeleteHall_Click(object sender, EventArgs e)
    {
        try
        {
            CascadeDeleteService.DeleteHall(FormInput.ParseInt(txtHallId.Text));

            BindHalls();
            ClearHallForm();
            SetHallStatus("Hall deleted successfully. Related showtimes, tickets, prices, and empty bookings were removed.", true);
        }
        catch (Exception ex)
        {
            SetHallStatus(CrudMessageFormatter.Format(ex, "hall", "delete", "showtimes or tickets"), false);
        }
    }

    protected void btnClearHall_Click(object sender, EventArgs e)
    {
        ClearHallForm();
        SetHallStatus(string.Empty, true);
    }

    protected void gvHalls_SelectedIndexChanged(object sender, EventArgs e)
    {
        int hallId = Convert.ToInt32(gvHalls.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT hall_id, theatre_id, hall_name, hall_capacity FROM Hall WHERE hall_id = :hall_id",
            OracleDb.Param("hall_id", hallId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtHallId.Text = row["HALL_ID"].ToString();
            ddlHallTheatre.SelectedValue = row["THEATRE_ID"].ToString();
            txtHallName.Text = row["HALL_NAME"].ToString();
            txtHallCapacity.Text = row["HALL_CAPACITY"].ToString();
            SetHallKeyFieldState(true);
            SetHallStatus("Hall loaded into the form.", true);
        }
    }

    private void BindTheatres()
    {
        gvTheatres.DataSource = OracleDb.GetDataTable(
            "SELECT theatre_id, theatre_name, theatre_city FROM Theatre ORDER BY theatre_id");
        gvTheatres.DataBind();
    }

    private void BindTheatreDropdown()
    {
        ddlHallTheatre.DataSource = OracleDb.GetDataTable(
            "SELECT theatre_id, theatre_name || ' (' || theatre_city || ')' AS theatre_label FROM Theatre ORDER BY theatre_name");
        ddlHallTheatre.DataTextField = "THEATRE_LABEL";
        ddlHallTheatre.DataValueField = "THEATRE_ID";
        ddlHallTheatre.DataBind();
    }

    private void BindHalls()
    {
        gvHalls.DataSource = OracleDb.GetDataTable(
            "SELECT h.hall_id, t.theatre_name, h.hall_name, h.hall_capacity FROM Hall h INNER JOIN Theatre t ON h.theatre_id = t.theatre_id ORDER BY h.hall_id");
        gvHalls.DataBind();
    }

    private void RefreshAll()
    {
        BindTheatres();
        BindTheatreDropdown();
        BindHalls();
    }

    private void ClearTheatreForm()
    {
        txtTheatreId.Text = string.Empty;
        txtTheatreName.Text = string.Empty;
        txtTheatreCity.Text = string.Empty;
        gvTheatres.SelectedIndex = -1;
        SetTheatreKeyFieldState(false);
    }

    private void ClearHallForm()
    {
        txtHallId.Text = string.Empty;
        txtHallName.Text = string.Empty;
        txtHallCapacity.Text = string.Empty;
        gvHalls.SelectedIndex = -1;
        if (ddlHallTheatre.Items.Count > 0)
        {
            ddlHallTheatre.SelectedIndex = 0;
        }
        SetHallKeyFieldState(false);
    }

    private void SetTheatreStatus(string message, bool isSuccess)
    {
        lblTheatreStatus.Text = message;
        lblTheatreStatus.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetHallStatus(string message, bool isSuccess)
    {
        lblHallStatus.Text = message;
        lblHallStatus.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetTheatreKeyFieldState(bool isReadOnly)
    {
        txtTheatreId.ReadOnly = isReadOnly;
        txtTheatreId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }

    private void SetHallKeyFieldState(bool isReadOnly)
    {
        txtHallId.ReadOnly = isReadOnly;
        txtHallId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }
}
