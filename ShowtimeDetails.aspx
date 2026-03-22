<%@ Page Title="Showtime Details" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="ShowtimeDetails.aspx.cs" Inherits="ShowtimeDetails" %>
<asp:Content ID="HeadShowtime" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyShowtime" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>Showtimes Details</h2>
        <p>Manage <code>Showtime</code> and <code>Show_Price</code> together on one coursework page.</p>
    </section>

    <section class="panel">
        <h3>Showtime Form</h3>
        <div class="form-grid">
            <div class="field">
                <label for="txtShowId">Show ID</label>
                <asp:TextBox ID="txtShowId" runat="server" />
            </div>
            <div class="field">
                <label for="ddlMovie">Movie</label>
                <asp:DropDownList ID="ddlMovie" runat="server" />
            </div>
            <div class="field">
                <label for="ddlHall">Hall</label>
                <asp:DropDownList ID="ddlHall" runat="server" />
            </div>
            <div class="field">
                <label for="txtShowDate">Show Date</label>
                <asp:TextBox ID="txtShowDate" runat="server" placeholder="YYYY-MM-DD" />
            </div>
            <div class="field">
                <label for="txtShowTime">Show Time</label>
                <asp:TextBox ID="txtShowTime" runat="server" placeholder="06:30 PM" />
            </div>
            <div class="field">
                <label for="txtBasePrice">Base Price</label>
                <asp:TextBox ID="txtBasePrice" runat="server" />
            </div>
            <div class="field">
                <label for="txtHolidayPrice">Holiday Price</label>
                <asp:TextBox ID="txtHolidayPrice" runat="server" />
            </div>
            <div class="field">
                <label for="txtNewReleasePrice">New Release Price</label>
                <asp:TextBox ID="txtNewReleasePrice" runat="server" />
            </div>
        </div>

        <div class="button-row">
            <asp:Button ID="btnAddShowtime" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddShowtime_Click" />
            <asp:Button ID="btnUpdateShowtime" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateShowtime_Click" />
            <asp:Button ID="btnDeleteShowtime" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteShowtime_Click" />
            <asp:Button ID="btnClearShowtime" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearShowtime_Click" CausesValidation="false" />
        </div>

        <asp:Label ID="lblShowtimeStatus" runat="server" CssClass="status-message" />

        <div class="grid-wrap">
            <asp:GridView
                ID="gvShowtimes"
                runat="server"
                CssClass="gridview"
                AutoGenerateColumns="False"
                AutoGenerateSelectButton="True"
                DataKeyNames="SHOW_ID"
                OnSelectedIndexChanged="gvShowtimes_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="SHOW_ID" HeaderText="Show ID" />
                    <asp:BoundField DataField="MOVIE_NAME" HeaderText="Movie" />
                    <asp:BoundField DataField="HALL_LABEL" HeaderText="Hall" />
                    <asp:BoundField DataField="SHOW_DATE" HeaderText="Date" />
                    <asp:BoundField DataField="SHOW_TIME" HeaderText="Time" />
                    <asp:BoundField DataField="BASE_PRICE" HeaderText="Base" />
                    <asp:BoundField DataField="HOLIDAY_PRICE" HeaderText="Holiday" />
                    <asp:BoundField DataField="NEW_RELEASE_PRICE" HeaderText="New Release" />
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
