<%@ Page Title="Theatre and Hall Details" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="TheatreHallDetails.aspx.cs" Inherits="TheatreHallDetails" %>
<asp:Content ID="HeadTheatreHall" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyTheatreHall" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>Theatre / Hall Details</h2>
        <p>Manage theatres and halls on one page so the branch-to-hall relationship stays visible.</p>
    </section>

    <section class="page-grid">
        <div class="panel">
            <h3>Theatre Form</h3>
            <div class="form-grid">
                <div class="field">
                    <label for="txtTheatreId">Theatre ID</label>
                    <asp:TextBox ID="txtTheatreId" runat="server" />
                </div>
                <div class="field">
                    <label for="txtTheatreName">Theatre Name</label>
                    <asp:TextBox ID="txtTheatreName" runat="server" />
                </div>
                <div class="field">
                    <label for="txtTheatreCity">City</label>
                    <asp:TextBox ID="txtTheatreCity" runat="server" />
                </div>
            </div>

            <div class="button-row">
                <asp:Button ID="btnAddTheatre" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddTheatre_Click" />
                <asp:Button ID="btnUpdateTheatre" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateTheatre_Click" />
                <asp:Button ID="btnDeleteTheatre" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteTheatre_Click" />
                <asp:Button ID="btnClearTheatre" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearTheatre_Click" CausesValidation="false" />
            </div>

            <asp:Label ID="lblTheatreStatus" runat="server" CssClass="status-message" />

            <div class="grid-wrap">
                <asp:GridView
                    ID="gvTheatres"
                    runat="server"
                    CssClass="gridview"
                    AutoGenerateColumns="False"
                    AutoGenerateSelectButton="True"
                    DataKeyNames="THEATRE_ID"
                    OnSelectedIndexChanged="gvTheatres_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="THEATRE_ID" HeaderText="Theatre ID" />
                        <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theatre Name" />
                        <asp:BoundField DataField="THEATRE_CITY" HeaderText="City" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="panel">
            <h3>Hall Form</h3>
            <div class="form-grid">
                <div class="field">
                    <label for="txtHallId">Hall ID</label>
                    <asp:TextBox ID="txtHallId" runat="server" />
                </div>
                <div class="field">
                    <label for="ddlHallTheatre">Theatre</label>
                    <asp:DropDownList ID="ddlHallTheatre" runat="server" />
                </div>
                <div class="field">
                    <label for="txtHallName">Hall Name</label>
                    <asp:TextBox ID="txtHallName" runat="server" />
                </div>
                <div class="field">
                    <label for="txtHallCapacity">Capacity</label>
                    <asp:TextBox ID="txtHallCapacity" runat="server" />
                </div>
            </div>

            <div class="button-row">
                <asp:Button ID="btnAddHall" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddHall_Click" />
                <asp:Button ID="btnUpdateHall" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateHall_Click" />
                <asp:Button ID="btnDeleteHall" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteHall_Click" />
                <asp:Button ID="btnClearHall" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearHall_Click" CausesValidation="false" />
            </div>

            <asp:Label ID="lblHallStatus" runat="server" CssClass="status-message" />

            <div class="grid-wrap">
                <asp:GridView
                    ID="gvHalls"
                    runat="server"
                    CssClass="gridview"
                    AutoGenerateColumns="False"
                    AutoGenerateSelectButton="True"
                    DataKeyNames="HALL_ID"
                    OnSelectedIndexChanged="gvHalls_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="HALL_ID" HeaderText="Hall ID" />
                        <asp:BoundField DataField="THEATRE_NAME" HeaderText="Theatre" />
                        <asp:BoundField DataField="HALL_NAME" HeaderText="Hall Name" />
                        <asp:BoundField DataField="HALL_CAPACITY" HeaderText="Capacity" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </section>
</asp:Content>
