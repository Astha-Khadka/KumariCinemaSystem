<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Tickets.aspx.cs"
    Inherits="KumariCinemaSystem.Tickets" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Tickets</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Ticket Management</asp:Content>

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
            <h5 class="fw-bold mb-4 text-primary"><i class="fas fa-ticket-alt me-2"></i>Issue Book Ticket Details</h5>
            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info d-block mb-3" Visible="false">
            </asp:Label>

            <div class="row g-3">
                <div class="col-md-2">
                    <label class="form-label">Ticket ID (Auto)</label>
                    <asp:TextBox ID="txtTicketID" runat="server" CssClass="form-control bg-light" ReadOnly="true"
                        placeholder="ID"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <label class="form-label">Select User</label>
                    <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select"></asp:DropDownList>
                </div>
                <div class="col-md-5">
                    <label class="form-label">Select Showtime</label>
                    <asp:DropDownList ID="ddlShowtime" runat="server" CssClass="form-select" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlShowtime_SelectedIndexChanged">
                    </asp:DropDownList>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Seats count</label>
                    <asp:TextBox ID="txtSeats" runat="server" CssClass="form-control" placeholder="Number of seats"
                        TextMode="Number"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Price Type</label>
                    <asp:DropDownList ID="ddlPriceType" runat="server" CssClass="form-select" AutoPostBack="true"
                        OnSelectedIndexChanged="ddlPriceType_Changed">
                        <asp:ListItem Text="-- Select Price Type --" Value="0"></asp:ListItem>
                        <asp:ListItem Text="Normal - 500.00" Value="500"></asp:ListItem>
                        <asp:ListItem Text="VIP - 1000.00" Value="1000"></asp:ListItem>
                        <asp:ListItem Text="Student - 350.00" Value="350"></asp:ListItem>
                    </asp:DropDownList>
                    <small class="text-muted">
                        <asp:Literal ID="litPriceDisplay" runat="server"></asp:Literal>
                    </small>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Booking Status</label>
                    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                        <asp:ListItem>Confirmed</asp:ListItem>
                        <asp:ListItem>Pending</asp:ListItem>
                        <asp:ListItem>Cancelled</asp:ListItem>
                    </asp:DropDownList>
                </div>
            </div>

            <div class="mt-4 pt-3 border-top d-flex gap-2">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary px-4"
                    OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning px-4 text-white"
                    OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4"
                    OnClick="btnDelete_Click" OnClientClick="return confirm('Cancel this ticket?');" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary px-4 ms-auto"
                    OnClick="btnClear_Click" />
            </div>
        </div>

        <!-- GridView Data Card -->
        <div class="card card-custom p-4">
            <h5 class="fw-bold mb-3 text-secondary">Purchase History</h5>
            <div class="table-responsive">
                <asp:GridView ID="gvTickets" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle" GridLines="None" DataKeyNames="TicketID"
                    OnSelectedIndexChanged="gvTickets_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="TicketID" HeaderText="ID" ItemStyle-Width="10%" />
                        <asp:BoundField DataField="UserID" HeaderText="User ID" />
                        <asp:BoundField DataField="ShowtimeID" HeaderText="Showtime ID" />
                        <asp:BoundField DataField="BookingDate" HeaderText="Date" DataFormatString="{0:d}" />
                        <asp:BoundField DataField="SeatNumber" HeaderText="Seat #" />
                        <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="TotalPrice" HeaderText="Total" DataFormatString="{0:N2}" />
                        <asp:BoundField DataField="Status" HeaderText="Status" />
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