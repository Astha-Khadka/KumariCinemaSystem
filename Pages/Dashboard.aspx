<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs"
    Inherits="KumariCinemaSystem.Dashboard" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Dashboard</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Admin Dashboard</asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .dashboard-card {
                border: none;
                border-radius: 12px;
                box-shadow: 0 4px 6px rgba(0, 0, 0, 0.05);
                transition: transform 0.3s ease, box-shadow 0.3s ease;
                overflow: hidden;
                position: relative;
            }

            .dashboard-card:hover {
                transform: translateY(-5px);
                box-shadow: 0 8px 15px rgba(0, 0, 0, 0.1);
            }

            .card-icon {
                font-size: 3.5rem;
                opacity: 0.3;
                position: absolute;
                right: 20px;
                top: 20px;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <div class="row g-4">
            <div class="col-xl-3 col-md-6">
                <div class="card dashboard-card h-100 py-2"
                    style="background: linear-gradient(45deg, #4e73df, #224abe); color: white;">
                    <div class="card-body">
                        <h6 class="text-uppercase fw-bold mb-1 opacity-75">Total Users</h6>
                        <h2 class="display-5 fw-bold mb-0" id="lblTotalUsers" runat="server">0</h2>
                        <i class="fas fa-users card-icon"></i>
                    </div>
                </div>
            </div>
            <div class="col-xl-3 col-md-6">
                <div class="card dashboard-card h-100 py-2"
                    style="background: linear-gradient(45deg, #1cc88a, #13855c); color: white;">
                    <div class="card-body">
                        <h6 class="text-uppercase fw-bold mb-1 opacity-75">Total Movies</h6>
                        <h2 class="display-5 fw-bold mb-0" id="lblTotalMovies" runat="server">0</h2>
                        <i class="fas fa-video card-icon"></i>
                    </div>
                </div>
            </div>
            <div class="col-xl-3 col-md-6">
                <div class="card dashboard-card h-100 py-2"
                    style="background: linear-gradient(45deg, #36b9cc, #258391); color: white;">
                    <div class="card-body">
                        <h6 class="text-uppercase fw-bold mb-1 opacity-75">Total Theaters</h6>
                        <h2 class="display-5 fw-bold mb-0" id="lblTotalTheaters" runat="server">0</h2>
                        <i class="fas fa-building card-icon"></i>
                    </div>
                </div>
            </div>
            <div class="col-xl-3 col-md-6">
                <div class="card dashboard-card h-100 py-2"
                    style="background: linear-gradient(45deg, #f6c23e, #dda20a); color: white;">
                    <div class="card-body">
                        <h6 class="text-uppercase fw-bold mb-1 opacity-75">Tickets Sold</h6>
                        <h2 class="display-5 fw-bold mb-0" id="lblTotalTickets" runat="server">0</h2>
                        <i class="fas fa-ticket-alt card-icon"></i>
                    </div>
                </div>
            </div>
        </div>

        <div class="row mt-4">
            <div class="col-12">
                <div class="card shadow-sm border-0">
                    <div class="card-header bg-white py-3 border-bottom-0">
                        <h6 class="m-0 fw-bold text-primary"><i class="fas fa-chart-line me-2"></i> Ticket Sales by
                            Movie (Top Performance)</h6>
                    </div>
                    <div class="card-body">
                        <div style="height: 300px; width: 100%;">
                            <canvas id="salesChart"></canvas>
                        </div>
                    </div>
                </div>
            </div>
        </div>

        <div class="row mt-4 g-4">
            <!-- Recent Movies -->
            <div class="col-lg-6">
                <div class="card shadow-sm border-0 h-100">
                    <div
                        class="card-header bg-white py-3 border-bottom-0 d-flex justify-content-between align-items-center">
                        <h6 class="m-0 fw-bold text-primary"><i class="fas fa-video me-2"></i> Recently Added Movies
                        </h6>
                        <a href='<%= ResolveUrl("~/Pages/Movies.aspx") %>' class="btn btn-sm btn-outline-primary">View
                            All</a>
                    </div>
                    <div class="card-body p-0">
                        <div class="table-responsive">
                            <asp:GridView ID="gvRecentMovies" runat="server"
                                CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="false"
                                GridLines="None" EmptyDataText="No movies found.">
                                <Columns>
                                    <asp:BoundField DataField="TITLE" HeaderText="Movie Title" />
                                    <asp:BoundField DataField="MOVIETYPE" HeaderText="Genre" />
                                    <asp:BoundField DataField="DURATION" HeaderText="Duration (min)" />
                                </Columns>
                                <HeaderStyle CssClass="bg-light text-secondary" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>

            <!-- Recent Ticket Bookings -->
            <div class="col-lg-6">
                <div class="card shadow-sm border-0 h-100">
                    <div
                        class="card-header bg-white py-3 border-bottom-0 d-flex justify-content-between align-items-center">
                        <h6 class="m-0 fw-bold text-success"><i class="fas fa-ticket-alt me-2"></i> Recent Ticket Sales
                        </h6>
                        <a href='<%= ResolveUrl("~/Pages/Tickets.aspx") %>' class="btn btn-sm btn-outline-success">View
                            All</a>
                    </div>
                    <div class="card-body p-0">
                        <div class="table-responsive">
                            <asp:GridView ID="gvRecentTickets" runat="server"
                                CssClass="table table-hover align-middle mb-0" AutoGenerateColumns="false"
                                GridLines="None" EmptyDataText="No tickets booked yet.">
                                <Columns>
                                    <asp:BoundField DataField="USERNAME" HeaderText="User" />
                                    <asp:BoundField DataField="MOVIE" HeaderText="Movie" />
                                    <asp:BoundField DataField="TOTALPRICE" HeaderText="Amount"
                                        DataFormatString="Rs. {0:N2}" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span
                                                class='badge <%# Eval("STATUS").ToString() == "Confirmed" ? "bg-success" : (Eval("STATUS").ToString() == "Cancelled" ? "bg-danger" : "bg-warning text-dark") %>'>
                                                <%# Eval("STATUS") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                                <HeaderStyle CssClass="bg-light text-secondary" />
                            </asp:GridView>
                        </div>
                    </div>
                </div>
            </div>
        </div>
    </asp:Content>

    <asp:Content ID="Content5" ContentPlaceHolderID="FooterScripts" runat="server">
        <script src="https://cdn.jsdelivr.net/npm/chart.js"></script>
        <script>
            document.addEventListener("DOMContentLoaded", function () {
                var ctx = document.getElementById('salesChart').getContext('2d');
                var chartLabels = <%= ChartLabels %>;
                var chartData = <%= ChartData %>;

                new Chart(ctx, {
                    type: 'bar',
                    data: {
                        labels: chartLabels,
                        datasets: [{
                            label: 'Tickets Sold',
                            data: chartData,
                            backgroundColor: 'rgba(78, 115, 223, 0.5)',
                            borderColor: 'rgba(78, 115, 223, 1)',
                            borderWidth: 2,
                            borderRadius: 5,
                            hoverBackgroundColor: 'rgba(78, 115, 223, 0.8)'
                        }]
                    },
                    options: {
                        maintainAspectRatio: false,
                        scales: {
                            y: {
                                beginAtZero: true,
                                ticks: { stepSize: 1 }
                            }
                        },
                        plugins: {
                            legend: { display: false }
                        }
                    }
                });
            });
        </script>
    </asp:Content>