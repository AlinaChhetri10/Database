<%@ Page Title="User Details" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="CustomerDetails.aspx.cs" Inherits="CustomerDetails" %>
<asp:Content ID="HeadCustomer" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyCustomer" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>User Details</h2>
        <p>Manage the <code>Customer</code> table for registered users.</p>
    </section>

    <section class="panel">
        <h3>Customer Form</h3>
        <div class="form-grid">
            <div class="field">
                <label for="txtCustomerId">Customer ID</label>
                <asp:TextBox ID="txtCustomerId" runat="server" />
            </div>
            <div class="field">
                <label for="txtCustomerName">Customer Name</label>
                <asp:TextBox ID="txtCustomerName" runat="server" />
            </div>
            <div class="field">
                <label for="txtCustomerContact">Contact</label>
                <asp:TextBox ID="txtCustomerContact" runat="server" />
            </div>
            <div class="field">
                <label for="txtCustomerEmail">Email</label>
                <asp:TextBox ID="txtCustomerEmail" runat="server" />
            </div>
            <div class="field">
                <label for="txtCustomerAddress">Address</label>
                <asp:TextBox ID="txtCustomerAddress" runat="server" />
            </div>
        </div>

        <div class="button-row">
            <asp:Button ID="btnAddCustomer" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddCustomer_Click" />
            <asp:Button ID="btnUpdateCustomer" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateCustomer_Click" />
            <asp:Button ID="btnDeleteCustomer" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteCustomer_Click" />
            <asp:Button ID="btnClearCustomer" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearCustomer_Click" CausesValidation="false" />
        </div>

        <asp:Label ID="lblCustomerStatus" runat="server" CssClass="status-message" />

        <div class="grid-wrap">
            <asp:GridView
                ID="gvCustomers"
                runat="server"
                CssClass="gridview"
                AutoGenerateColumns="False"
                AutoGenerateSelectButton="True"
                DataKeyNames="CUSTOMER_ID"
                OnSelectedIndexChanged="gvCustomers_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="CUSTOMER_ID" HeaderText="Customer ID" />
                    <asp:BoundField DataField="CUSTOMER_NAME" HeaderText="Customer Name" />
                    <asp:BoundField DataField="CUSTOMER_CONTACT" HeaderText="Contact" />
                    <asp:BoundField DataField="CUSTOMER_EMAIL" HeaderText="Email" />
                    <asp:BoundField DataField="CUSTOMER_ADDRESS" HeaderText="Address" />
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
