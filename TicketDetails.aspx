<%@ Page Title="Booking and Ticket Details" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="TicketDetails.aspx.cs" Inherits="TicketDetails" %>
<asp:Content ID="HeadTicket" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyTicket" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>Booking / Ticket Details</h2>
        <p>Manage <code>Booking</code> and <code>Ticket</code> records in the same transaction-focused page.</p>
    </section>

    <section class="page-grid">
        <div class="panel">
            <h3>Booking Form</h3>
            <div class="form-grid">
                <div class="field">
                    <label for="txtBookingId">Booking ID</label>
                    <asp:TextBox ID="txtBookingId" runat="server" />
                </div>
                <div class="field">
                    <label for="ddlBookingCustomer">Customer</label>
                    <asp:DropDownList ID="ddlBookingCustomer" runat="server" />
                </div>
                <div class="field">
                    <label for="txtBookingTime">Booking Time</label>
                    <asp:TextBox ID="txtBookingTime" runat="server" placeholder="YYYY-MM-DD HH:MM" />
                </div>
                <div class="field">
                    <label for="txtNoOfSeats">No. of Seats</label>
                    <asp:TextBox ID="txtNoOfSeats" runat="server" />
                </div>
                <div class="field">
                    <label for="txtBookingStatus">Booking Status</label>
                    <asp:TextBox ID="txtBookingStatus" runat="server" placeholder="CONFIRMED" />
                </div>
            </div>

            <div class="button-row">
                <asp:Button ID="btnAddBooking" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddBooking_Click" />
                <asp:Button ID="btnUpdateBooking" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateBooking_Click" />
                <asp:Button ID="btnDeleteBooking" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteBooking_Click" />
                <asp:Button ID="btnClearBooking" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearBooking_Click" CausesValidation="false" />
            </div>

            <asp:Label ID="lblBookingStatusMessage" runat="server" CssClass="status-message" />

            <div class="grid-wrap">
                <asp:GridView
                    ID="gvBookings"
                    runat="server"
                    CssClass="gridview"
                    AutoGenerateColumns="False"
                    AutoGenerateSelectButton="True"
                    DataKeyNames="BOOKING_ID"
                    OnSelectedIndexChanged="gvBookings_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking ID" />
                        <asp:BoundField DataField="CUSTOMER_NAME" HeaderText="Customer" />
                        <asp:BoundField DataField="BOOKING_TIME" HeaderText="Booking Time" />
                        <asp:BoundField DataField="NO_OF_SEATS" HeaderText="Seats" />
                        <asp:BoundField DataField="BOOKING_STATUS" HeaderText="Status" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="panel">
            <h3>Ticket Form</h3>
            <div class="form-grid">
                <div class="field">
                    <label for="txtTicketId">Ticket ID</label>
                    <asp:TextBox ID="txtTicketId" runat="server" />
                </div>
                <div class="field">
                    <label for="ddlTicketBooking">Booking</label>
                    <asp:DropDownList ID="ddlTicketBooking" runat="server" />
                </div>
                <div class="field">
                    <label for="ddlTicketShow">Showtime</label>
                    <asp:DropDownList ID="ddlTicketShow" runat="server" />
                </div>
                <div class="field">
                    <label for="txtSeatNumber">Seat Number</label>
                    <asp:TextBox ID="txtSeatNumber" runat="server" />
                </div>
                <div class="field">
                    <label for="txtPricePerTicket">Price Per Ticket</label>
                    <asp:TextBox ID="txtPricePerTicket" runat="server" />
                </div>
                <div class="field">
                    <label for="txtPaymentStatus">Payment Status</label>
                    <asp:TextBox ID="txtPaymentStatus" runat="server" placeholder="PAID" />
                </div>
                <div class="field">
                    <label for="txtTicketStatus">Ticket Status</label>
                    <asp:TextBox ID="txtTicketStatus" runat="server" placeholder="BOOKED" />
                </div>
            </div>

            <div class="button-row">
                <asp:Button ID="btnAddTicket" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddTicket_Click" />
                <asp:Button ID="btnUpdateTicket" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateTicket_Click" />
                <asp:Button ID="btnDeleteTicket" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteTicket_Click" />
                <asp:Button ID="btnClearTicket" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearTicket_Click" CausesValidation="false" />
            </div>

            <asp:Label ID="lblTicketStatusMessage" runat="server" CssClass="status-message" />

            <div class="grid-wrap">
                <asp:GridView
                    ID="gvTickets"
                    runat="server"
                    CssClass="gridview"
                    AutoGenerateColumns="False"
                    AutoGenerateSelectButton="True"
                    DataKeyNames="TICKET_ID"
                    OnSelectedIndexChanged="gvTickets_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="TICKET_ID" HeaderText="Ticket ID" />
                        <asp:BoundField DataField="BOOKING_ID" HeaderText="Booking ID" />
                        <asp:BoundField DataField="SHOW_LABEL" HeaderText="Showtime" />
                        <asp:BoundField DataField="SEAT_NUMBER" HeaderText="Seat" />
                        <asp:BoundField DataField="PRICE_PER_TICKET" HeaderText="Price" />
                        <asp:BoundField DataField="PAYMENT_STATUS" HeaderText="Payment" />
                        <asp:BoundField DataField="TICKET_STATUS" HeaderText="Ticket Status" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>
</asp:Content>
