<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Reports.aspx.cs"
    Inherits="KumariCinemaSystem.Reports" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Reports</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Business Reports</asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .stat-card {
                border-left: 5px solid;
                border-radius: 12px;
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
                background-color: #fff;
            }

            .stat-card.primary {
                border-left-color: #007bff;
            }

            .stat-card.success {
                border-left-color: #28a745;
            }

            .stat-card.warning {
                border-left-color: #ffc107;
            }

            .stat-card.danger {
                border-left-color: #dc3545;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <!-- Stats Summary -->
        <div class="row g-4 mb-4">
            <div class="col-md-3">
                <div class="card stat-card primary p-3 bg-white">
                    <h6 class="text-muted mb-2">Total Admissions</h6>
                    <h3 class="fw-bold mb-0">
                        <asp:Literal ID="lblTotalAdmissions" runat="server">0</asp:Literal>
                    </h3>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card success p-3 bg-white">
                    <h6 class="text-muted mb-2">Total Revenue</h6>
                    <h3 class="fw-bold mb-0">
                        <asp:Literal ID="lblTotalRevenue" runat="server">$0.00</asp:Literal>
                    </h3>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card warning p-3 bg-white">
                    <h6 class="text-muted mb-2">Active Shows</h6>
                    <h3 class="fw-bold mb-0">
                        <asp:Literal ID="lblActiveShows" runat="server">0</asp:Literal>
                    </h3>
                </div>
            </div>
            <div class="col-md-3">
                <div class="card stat-card danger p-3 bg-white">
                    <h6 class="text-muted mb-2">Cancellation Rate</h6>
                    <h3 class="fw-bold mb-0">
                        <asp:Literal ID="lblCancellationRate" runat="server">0%</asp:Literal>
                    </h3>
                </div>
            </div>
        </div>

        <div class="row g-4 mb-4 text-center">
            <div class="col-md-4">
                <a href='<%= ResolveUrl("~/Pages/UserTicket.aspx") %>' class="btn btn-outline-info w-100">User Ticket
                    Report</a>
            </div>
            <div class="col-md-4">
                <a href='<%= ResolveUrl("~/Pages/TheaterMovieReport.aspx") %>'
                    class="btn btn-outline-primary w-100">Theater Movie Report</a>
            </div>
            <div class="col-md-4">
                <a href='<%= ResolveUrl("~/Pages/OccupancyReport.aspx") %>' class="btn btn-outline-purple w-100"
                    style="color:#6f42c1; border-color:#6f42c1;">Occupancy Performer</a>
            </div>
        </div>

        <!-- Report Details -->
        <div class="card card-custom p-4 mb-4">
            <h5 class="fw-bold mb-4 text-primary"><i class="fas fa-poll me-2"></i>Sales Performance by Movie</h5>
            <div class="table-responsive">
                <asp:GridView ID="gvReport" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="MovieTitle" HeaderText="Movie Title" />
                        <asp:BoundField DataField="TicketsSold" HeaderText="Tickets Sold" />
                        <asp:BoundField DataField="Revenue" HeaderText="Revenue" DataFormatString="{0:C}" />
                        <asp:BoundField DataField="AvgLoad" HeaderText="Hall Occupancy" />
                    </Columns>
                </asp:GridView>
            </div>
        </div>

        <div class="text-end">
            <asp:Button ID="btnExport" runat="server" Text="Export Report (PDF)" CssClass="btn btn-dark"
                OnClientClick="alert('Exporting to PDF...'); return false;" />
        </div>
    </asp:Content>