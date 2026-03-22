<%@ Page Title="Movie Details" Language="C#" MasterPageFile="~/Site.master" AutoEventWireup="true" CodeBehind="MovieDetails.aspx.cs" Inherits="MovieDetails" %>
<asp:Content ID="HeadMovie" ContentPlaceHolderID="HeadContent" runat="server" />
<asp:Content ID="BodyMovie" ContentPlaceHolderID="MainContent" runat="server">
    <section class="page-header">
        <h2>Movie Details</h2>
        <p>Manage the <code>Movie</code> table with basic CRUD operations.</p>
    </section>

    <section class="panel">
        <h3>Movie Form</h3>
        <div class="form-grid">
            <div class="field">
                <label for="txtMovieId">Movie ID</label>
                <asp:TextBox ID="txtMovieId" runat="server" />
            </div>
            <div class="field">
                <label for="txtMovieName">Movie Name</label>
                <asp:TextBox ID="txtMovieName" runat="server" />
            </div>
            <div class="field">
                <label for="txtMovieLanguage">Language</label>
                <asp:TextBox ID="txtMovieLanguage" runat="server" />
            </div>
            <div class="field">
                <label for="txtMovieGenre">Genre</label>
                <asp:TextBox ID="txtMovieGenre" runat="server" />
            </div>
            <div class="field">
                <label for="txtReleaseDate">Release Date</label>
                <asp:TextBox ID="txtReleaseDate" runat="server" placeholder="YYYY-MM-DD" />
            </div>
        </div>

        <div class="button-row">
            <asp:Button ID="btnAddMovie" runat="server" Text="Add" CssClass="btn btn-primary" OnClick="btnAddMovie_Click" />
            <asp:Button ID="btnUpdateMovie" runat="server" Text="Update" CssClass="btn btn-secondary" OnClick="btnUpdateMovie_Click" />
            <asp:Button ID="btnDeleteMovie" runat="server" Text="Delete" CssClass="btn btn-danger" OnClick="btnDeleteMovie_Click" />
            <asp:Button ID="btnClearMovie" runat="server" Text="Clear" CssClass="btn btn-light" OnClick="btnClearMovie_Click" CausesValidation="false" />
        </div>

        <asp:Label ID="lblMovieStatus" runat="server" CssClass="status-message" />

        <div class="grid-wrap">
            <asp:GridView
                ID="gvMovies"
                runat="server"
                CssClass="gridview"
                AutoGenerateColumns="False"
                AutoGenerateSelectButton="True"
                DataKeyNames="MOVIE_ID"
                OnSelectedIndexChanged="gvMovies_SelectedIndexChanged">
                <Columns>
                    <asp:BoundField DataField="MOVIE_ID" HeaderText="Movie ID" />
                    <asp:BoundField DataField="MOVIE_NAME" HeaderText="Movie Name" />
                    <asp:BoundField DataField="MOVIE_LANGUAGE" HeaderText="Language" />
                    <asp:BoundField DataField="MOVIE_GENRE" HeaderText="Genre" />
                    <asp:BoundField DataField="RELEASE_DATE" HeaderText="Release Date" />
                </Columns>
            </asp:GridView>
        </div>
    </section>
</asp:Content>
