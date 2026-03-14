<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Movies.aspx.cs"
    Inherits="KumariCinemaSystem.Movies" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Movies</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Movie Management</asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .card-custom {
                border: none;
                border-radius: 12px;
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
                background-color: #fff;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <!-- Input Form Card -->
        <div class="card card-custom mb-4 p-4">
            <h5 class="fw-bold mb-4 text-primary"><i class="fas fa-film me-2"></i>Movie Details</h5>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info d-block mb-3" Visible="false">
            </asp:Label>

            <div class="row g-3">
                <div class="col-md-2">
                    <label class="form-label">Movie ID (Auto)</label>
                    <asp:TextBox ID="txtMovieID" runat="server" CssClass="form-control bg-light" ReadOnly="true"
                        placeholder="ID"></asp:TextBox>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Movie Title</label>
                    <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control" placeholder="Enter movie title">
                    </asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label">Duration (min)</label>
                    <asp:TextBox ID="txtDuration" runat="server" CssClass="form-control" placeholder="e.g., 148">
                    </asp:TextBox>
                </div>
                <div class="col-md-3">
                    <label class="form-label">Language</label>
                    <asp:TextBox ID="txtLanguage" runat="server" CssClass="form-control" placeholder="English">
                    </asp:TextBox>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Movie Type</label>
                    <asp:TextBox ID="txtGenre" runat="server" CssClass="form-control"
                        placeholder="e.g., Action, Sci-Fi"></asp:TextBox>
                </div>
            </div>

            <div class="mt-4 pt-3 border-top d-flex gap-2">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary px-4"
                    OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning px-4 text-white"
                    OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4"
                    OnClick="btnDelete_Click" OnClientClick="return confirm('Delete movie record?');" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary px-4 ms-auto"
                    OnClick="btnClear_Click" />
            </div>
        </div>

        <!-- GridView Data Card -->
        <div class="card card-custom p-4">
            <h5 class="fw-bold mb-3 text-secondary">Movies List</h5>
            <div class="table-responsive">
                <asp:GridView ID="gvMovies" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle" GridLines="None" DataKeyNames="MovieID"
                    OnSelectedIndexChanged="gvMovies_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="MovieID" HeaderText="ID" ItemStyle-Width="10%" />
                        <asp:BoundField DataField="Title" HeaderText="Title" ItemStyle-CssClass="fw-bold" />
                        <asp:BoundField DataField="MovieType" HeaderText="Movie Type" />
                        <asp:BoundField DataField="Duration" HeaderText="Duration (min)" />
                        <asp:BoundField DataField="Language" HeaderText="Language" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnSelect" runat="server" CommandName="Select"
                                    CssClass="btn btn-sm btn-outline-primary"><i class="fas fa-edit"></i> Edit
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Content>