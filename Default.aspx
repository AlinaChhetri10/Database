<%@ Page Title="Dashboard" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="DefaultPage" %>
<asp:Content ID="HeadDashboard" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyDashboard" ContentPlaceHolderID="MainContent" runat="server">
    <section class="landing-single">
        <article class="intro-panel intro-panel-wide">
            <span class="eyebrow">Welcome To Kumari Cinemas</span>
            <h1>Kumari Cinemas Movie Management System</h1>
            <p>
                This website is designed to manage movie details, customer records, theatre and hall information,
                showtime scheduling, booking transactions, ticket management, and reporting features for Kumari Cinemas.
            </p>
            <p>
                The system is developed as a student project using ASP.NET Web Forms and Oracle Database while keeping
                the interface simple, clear, and easy to navigate.
            </p>
        </article>
    </section>

    <section class="section-header">
        <div>
            <span class="eyebrow">Dashboard Analytics</span>
            <h2>System Overview</h2>
        </div>
        <p>Live summary information from the current Kumari Cinemas database.</p>
    </section>

    <section class="analytics-grid">
        <article class="analytics-card">
            <span>Total Movies</span>
            <strong><asp:Literal ID="litTotalMovies" runat="server" /></strong>
            <small>Movies currently stored in the system</small>
        </article>
        <article class="analytics-card">
            <span>Total Customers</span>
            <strong><asp:Literal ID="litTotalCustomers" runat="server" /></strong>
            <small>Registered customer records</small>
        </article>
        <article class="analytics-card">
            <span>Total Showtimes</span>
            <strong><asp:Literal ID="litTotalShowtimes" runat="server" /></strong>
            <small>Scheduled screenings in the database</small>
        </article>
        <article class="analytics-card">
            <span>Paid Tickets</span>
            <strong><asp:Literal ID="litPaidTickets" runat="server" /></strong>
            <small>Tickets marked as paid</small>
        </article>
    </section>

    <section class="page-grid dashboard-panels">
        <div class="panel">
            <h3>Booking Snapshot</h3>
            <div class="snapshot-grid">
                <div class="snapshot-item">
                    <label>Confirmed</label>
                    <strong><asp:Literal ID="litConfirmedBookings" runat="server" /></strong>
                </div>
                <div class="snapshot-item">
                    <label>Pending</label>
                    <strong><asp:Literal ID="litPendingBookings" runat="server" /></strong>
                </div>
                <div class="snapshot-item">
                    <label>Cancelled</label>
                    <strong><asp:Literal ID="litCancelledBookings" runat="server" /></strong>
                </div>
            </div>
        </div>

        <div class="panel">
            <h3>Upcoming Showtimes</h3>
            <div class="grid-wrap">
                <asp:GridView ID="gvUpcomingShowtimes" runat="server" CssClass="gridview" AutoGenerateColumns="False">
                    <Columns>
                        <asp:BoundField DataField="MOVIE_NAME" HeaderText="Movie" />
                        <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theatre" />
                        <asp:BoundField DataField="HALL_NAME" HeaderText="Hall" />
                        <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" />
                        <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>
</asp:Content>
