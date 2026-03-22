<%@ Page Title="User Ticket" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs" Inherits="UserTicket" %>
<asp:Content ID="HeadUserTicket" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyUserTicket" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>User Ticket</h2>
        <p>Select a customer and a starting date to list tickets bought during the following six months.</p>
    </section>

    <section class="panel">
        <h3>Filter</h3>
        <div class="form-grid">
            <div class="field">
                <label for="ddlCustomer">Customer</label>
                <asp:DropDownList ID="ddlCustomer" runat="server" />
            </div>
            <div class="field">
                <label for="txtFromDate">Six-Month Period Start</label>
                <asp:TextBox ID="txtFromDate" runat="server" placeholder="YYYY-MM-DD" />
            </div>
        </div>

        <div class="button-row">
            <asp:Button ID="btnLoadUserTicket" runat="server" Text="Load Report" CssClass="btn btn-primary" OnClick="btnLoadUserTicket_Click" />
        </div>

        <asp:Label ID="lblUserTicketStatus" runat="server" CssClass="status-message" />

        <div class="grid-wrap">
            <asp:GridView ID="gvUserTicket" runat="server" CssClass="gridview" AutoGenerateColumns="true" />
        </div>
    </section>
</asp:Content>
