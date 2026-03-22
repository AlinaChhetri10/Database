<%@ Page Title="Movie Theatre City Hall Occupancy" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="MovieTheatreCityHallOccupancy.aspx.cs" Inherits="MovieTheatreCityHallOccupancy" %>
<asp:Content ID="HeadOccupancy" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyOccupancy" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>MovieTheatreCityHallOccupancy</h2>
        <p>View the top three theatre halls with the highest paid-ticket occupancy for a selected movie.</p>
    </section>

    <section class="panel">
        <h3>Filter</h3>
        <div class="form-grid">
            <div class="field">
                <label for="ddlMovieOccupancy">Movie</label>
                <asp:DropDownList ID="ddlMovieOccupancy" runat="server" />
            </div>
        </div>

        <div class="button-row">
            <asp:Button ID="btnLoadOccupancy" runat="server" Text="Load Report" CssClass="btn btn-primary" OnClick="btnLoadOccupancy_Click" />
        </div>

        <asp:Label ID="lblOccupancyStatus" runat="server" CssClass="status-message" />

        <div class="grid-wrap">
            <asp:GridView ID="gvOccupancy" runat="server" CssClass="gridview" AutoGenerateColumns="true" />
        </div>
    </section>
</asp:Content>
