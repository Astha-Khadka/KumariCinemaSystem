<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterCityHall.aspx.cs"
    Inherits="KumariCinemaSystem.TheaterCityHall" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Theater</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Theater City Hall</asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .card-custom {
                border: none;
                border-radius: 12px;
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
                background-color: #fff;
            }

            .form-label {
                font-weight: 500;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <!-- Input Form Card -->
        <div class="card card-custom mb-4 p-4">
            <h5 class="fw-bold mb-4 text-primary"><i class="fas fa-plus-circle me-2"></i>Theater Hall Details</h5>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info d-block mb-3" Visible="false">
            </asp:Label>

            <div class="row g-3">
                <div class="col-md-2">
                    <label class="form-label">Hall ID (Auto)</label>
                    <asp:TextBox ID="txtHallID" runat="server" CssClass="form-control bg-light" ReadOnly="true"
                        placeholder="ID"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <label class="form-label">Theatre ID</label>
                    <asp:TextBox ID="txtTheatreID" runat="server" CssClass="form-control" placeholder="e.g., 1"
                        TextMode="Number"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <label class="form-label">Facilities</label>
                    <asp:TextBox ID="txtFacilities" runat="server" CssClass="form-control"
                        placeholder="e.g., Dolby Atmos, 3D"></asp:TextBox>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Hall Number</label>
                    <asp:TextBox ID="txtHallNumber" runat="server" CssClass="form-control" placeholder="e.g., Audi 1">
                    </asp:TextBox>
                </div>
                <div class="col-md-6">
                    <label class="form-label">Capacity</label>
                    <asp:TextBox ID="txtCapacity" runat="server" CssClass="form-control" placeholder="Number of seats"
                        TextMode="Number"></asp:TextBox>
                </div>
            </div>

            <div class="mt-4 pt-3 border-top d-flex gap-2">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary px-4"
                    OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning px-4 text-white"
                    OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4"
                    OnClick="btnDelete_Click" OnClientClick="return confirm('Delete theater hall?');" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary px-4 ms-auto"
                    OnClick="btnClear_Click" />
            </div>
        </div>

        <!-- Data Card -->
        <div class="card card-custom p-4">
            <h5 class="fw-bold mb-3 text-secondary">Registered Theaters</h5>
            <div class="table-responsive">
                <asp:GridView ID="gvTheaters" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle" GridLines="None" DataKeyNames="HallID"
                    OnSelectedIndexChanged="gvTheaters_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="HallID" HeaderText="ID" ItemStyle-Width="10%" />
                        <asp:BoundField DataField="HallNumber" HeaderText="Hall #" />
                        <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
                        <asp:BoundField DataField="Facilities" HeaderText="Facilities" />
                        <asp:BoundField DataField="TheatreID" HeaderText="Theatre ID" />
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