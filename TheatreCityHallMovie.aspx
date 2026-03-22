<%@ Page Title="TheatreCityHall Movie" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="TheatreCityHallMovie.aspx.cs" Inherits="TheatreCityHallMovie" %>
<asp:Content ID="HeadTheatreMovie" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyTheatreMovie" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>TheatreCityHall Movie</h2>
        <p>Select a hall to show its movie and showtime details.</p>
    </section>

    <section class="panel">
        <h3>Filter</h3>
        <div class="form-grid">
            <div class="field">
                <label for="ddlHallFilter">Theatre / Hall</label>
                <asp:DropDownList ID="ddlHallFilter" runat="server" />
            </div>
        </div>

        <div class="button-row">
            <asp:Button ID="btnLoadTheatreMovie" runat="server" Text="Load Report" CssClass="btn btn-primary" OnClick="btnLoadTheatreMovie_Click" />
        </div>

        <asp:Label ID="lblTheatreMovieStatus" runat="server" CssClass="status-message" />

        <div class="grid-wrap">
            <asp:GridView ID="gvTheatreMovie" runat="server" CssClass="gridview" AutoGenerateColumns="true" />
        </div>
    </section>
</asp:Content>
