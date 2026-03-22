using System;
using System.Data;

public partial class CustomerDetails : System.Web.UI.Page
{
    protected void Page_Load(object sender, EventArgs e)
    {
        if (!IsPostBack)
        {
            BindCustomers();
            SetKeyFieldState(false);
        }
    }

    protected void btnAddCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "INSERT INTO Customer (customer_id, customer_name, customer_contact, customer_email, customer_address) VALUES (:customer_id, :customer_name, :customer_contact, :customer_email, :customer_address)",
                OracleDb.Param("customer_id", FormInput.ParseInt(txtCustomerId.Text)),
                OracleDb.Param("customer_name", txtCustomerName.Text.Trim()),
                OracleDb.Param("customer_contact", txtCustomerContact.Text.Trim()),
                OracleDb.Param("customer_email", txtCustomerEmail.Text.Trim()),
                OracleDb.Param("customer_address", txtCustomerAddress.Text.Trim()));

            BindCustomers();
            ClearForm();
            SetStatus("Customer added successfully.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "customer", "add"), false);
        }
    }

    protected void btnUpdateCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            OracleDb.Execute(
                "UPDATE Customer SET customer_name = :customer_name, customer_contact = :customer_contact, customer_email = :customer_email, customer_address = :customer_address WHERE customer_id = :customer_id",
                OracleDb.Param("customer_name", txtCustomerName.Text.Trim()),
                OracleDb.Param("customer_contact", txtCustomerContact.Text.Trim()),
                OracleDb.Param("customer_email", txtCustomerEmail.Text.Trim()),
                OracleDb.Param("customer_address", txtCustomerAddress.Text.Trim()),
                OracleDb.Param("customer_id", FormInput.ParseInt(txtCustomerId.Text)));

            BindCustomers();
            SetStatus("Customer updated successfully.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "customer", "update"), false);
        }
    }

    protected void btnDeleteCustomer_Click(object sender, EventArgs e)
    {
        try
        {
            CascadeDeleteService.DeleteCustomer(FormInput.ParseInt(txtCustomerId.Text));

            BindCustomers();
            ClearForm();
            SetStatus("Customer deleted successfully. Related bookings and tickets were removed.", true);
        }
        catch (Exception ex)
        {
            SetStatus(CrudMessageFormatter.Format(ex, "customer", "delete", "bookings or tickets"), false);
        }
    }

    protected void btnClearCustomer_Click(object sender, EventArgs e)
    {
        ClearForm();
        SetStatus(string.Empty, true);
    }

    protected void gvCustomers_SelectedIndexChanged(object sender, EventArgs e)
    {
        int customerId = Convert.ToInt32(gvCustomers.SelectedDataKey.Value);
        DataTable table = OracleDb.GetDataTable(
            "SELECT customer_id, customer_name, customer_contact, customer_email, customer_address FROM Customer WHERE customer_id = :customer_id",
            OracleDb.Param("customer_id", customerId));

        if (table.Rows.Count == 1)
        {
            DataRow row = table.Rows[0];
            txtCustomerId.Text = row["CUSTOMER_ID"].ToString();
            txtCustomerName.Text = row["CUSTOMER_NAME"].ToString();
            txtCustomerContact.Text = row["CUSTOMER_CONTACT"].ToString();
            txtCustomerEmail.Text = row["CUSTOMER_EMAIL"].ToString();
            txtCustomerAddress.Text = row["CUSTOMER_ADDRESS"].ToString();
            SetKeyFieldState(true);
            SetStatus("Customer loaded into the form.", true);
        }
    }

    private void BindCustomers()
    {
        gvCustomers.DataSource = OracleDb.GetDataTable(
            "SELECT customer_id, customer_name, customer_contact, customer_email, customer_address FROM Customer ORDER BY customer_id");
        gvCustomers.DataBind();
    }

    private void ClearForm()
    {
        txtCustomerId.Text = string.Empty;
        txtCustomerName.Text = string.Empty;
        txtCustomerContact.Text = string.Empty;
        txtCustomerEmail.Text = string.Empty;
        txtCustomerAddress.Text = string.Empty;
        gvCustomers.SelectedIndex = -1;
        SetKeyFieldState(false);
    }

    private void SetStatus(string message, bool isSuccess)
    {
        lblCustomerStatus.Text = message;
        lblCustomerStatus.CssClass = "status-message " + (isSuccess ? "status-success" : "status-error");
    }

    private void SetKeyFieldState(bool isReadOnly)
    {
        txtCustomerId.ReadOnly = isReadOnly;
        txtCustomerId.CssClass = isReadOnly ? "readonly-input" : string.Empty;
    }
}
