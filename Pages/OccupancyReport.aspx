<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="OccupancyReport.aspx.cs"
    Inherits="KumariCinemaSystem.OccupancyReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Occupancy Report</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Hall Occupancy Analytics
    </asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .rank-card {
                border-radius: 16px;
                padding: 1.5rem;
                color: white;
                position: relative;
                overflow: hidden;
                transition: transform 0.2s;
            }

            .rank-card:hover {
                transform: translateY(-4px);
            }

            .rank-1 {
                background: linear-gradient(135deg, #FFD700, #FFA500);
                color: #333;
            }

            .rank-2 {
                background: linear-gradient(135deg, #C0C0C0, #8a8a8a);
            }

            .rank-3 {
                background: linear-gradient(135deg, #cd7f32, #8B4513);
            }

            .rank-badge {
                font-size: 3rem;
                font-weight: 900;
                opacity: 0.15;
                position: absolute;
                top: 10px;
                right: 15px;
            }

            .progress-occ {
                height: 12px;
                border-radius: 6px;
            }

            .movie-banner {
                background: linear-gradient(135deg, #6f42c1, #4a0e9e);
                color: white;
                border-radius: 12px;
                padding: 1.5rem;
                margin-bottom: 1.5rem;
            }

            table thead {
                background-color: #343a40;
                color: white;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <!-- Search -->
        <div class="card card-custom p-4 mb-4">
            <h5 class="fw-bold mb-3" style="color:#6f42c1;"><i class="fas fa-film me-2"></i>Select a Movie</h5>
            <div class="row g-3 align-items-end">
                <div class="col-md-8">
                    <label class="form-label fw-semibold">Movie</label>
                    <asp:DropDownList ID="ddlMovie" runat="server" CssClass="form-select form-select-lg">
                    </asp:DropDownList>
                </div>
                <div class="col-md-4">
                    <asp:Button ID="btnSearch" runat="server" Text="🏆 Find Top Halls"
                        CssClass="btn btn-lg w-100 text-white" Style="background:#6f42c1;" OnClick="btnSearch_Click" />
                </div>
            </div>
        </div>

        <!-- Results -->
        <asp:Panel ID="pnlResult" runat="server" Visible="false">
            <!-- Movie Banner -->
            <div class="movie-banner">
                <div class="row align-items-center">
                    <div class="col-auto"><i class="fas fa-film fa-3x opacity-75"></i></div>
                    <div class="col">
                        <h4 class="mb-1 fw-bold">
                            <asp:Literal ID="litMovieTitle" runat="server"></asp:Literal>
                        </h4>
                        <p class="mb-0 opacity-75">Genre: <asp:Literal ID="litGenre" runat="server"></asp:Literal>
                            &nbsp;|&nbsp; Duration: <asp:Literal ID="litDuration" runat="server"></asp:Literal> min</p>
                        <p class="mb-0 opacity-75 small">NOTE: Only paid (Confirmed) tickets are counted for occupancy
                            calculation</p>
                    </div>
                </div>
            </div>

            <!-- Top 3 Podium Cards -->
            <div class="row g-4 mb-4" id="topHallsRow" runat="server">
                <asp:Repeater ID="rptTop3" runat="server">
                    <ItemTemplate>
                        <div class="col-md-4">
                            <div class='<%# "rank-card rank-" + (Container.ItemIndex + 1) %>'>
                                <div class="rank-badge">#<%# Container.ItemIndex + 1 %>
                                </div>
                                <div class="d-flex align-items-center mb-3">
                                    <div class="me-3" style="font-size:2rem;">
                                        <%# Container.ItemIndex==0 ? "🥇" : Container.ItemIndex==1 ? "🥈" : "🥉" %>
                                    </div>
                                    <div>
                                        <div class="fw-bold fs-5">Hall <%# Eval("HallNumber") %>
                                        </div>
                                        <div class="small opacity-75">
                                            <%# Eval("TheatreName") %>
                                        </div>
                                    </div>
                                </div>
                                <div class="mb-2">
                                    <div class="d-flex justify-content-between mb-1">
                                        <span class="small fw-semibold">Occupancy</span>
                                        <span class="fw-bold">
                                            <%# string.Format("{0:F1}%", Eval("OccupancyPct")) %>
                                        </span>
                                    </div>
                                    <div class="progress progress-occ">
                                        <div class="progress-bar bg-white"
                                            style='<%# "width:" + Eval("OccupancyPct") + "%;opacity:0.8;" %>'></div>
                                    </div>
                                </div>
                                <div class="row mt-3 text-center">
                                    <div class="col-6">
                                        <div class="fw-bold fs-5">
                                            <%# Eval("PaidTickets") %>
                                        </div>
                                        <div class="small opacity-75">Paid Tickets</div>
                                    </div>
                                    <div class="col-6">
                                        <div class="fw-bold fs-5">
                                            <%# Eval("Capacity") %>
                                        </div>
                                        <div class="small opacity-75">Capacity</div>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>
            </div>

            <!-- Full Table -->
            <div class="card card-custom p-4">
                <h5 class="fw-bold mb-3 text-secondary"><i class="fas fa-table me-2"></i>All Halls — Detailed Occupancy
                </h5>
                <div class="table-responsive">
                    <asp:GridView ID="gvOccupancy" runat="server" AutoGenerateColumns="False"
                        CssClass="table table-hover align-middle" GridLines="None"
                        EmptyDataText="No showtime data found for this movie.">
                        <Columns>
                            <asp:BoundField DataField="Rank" HeaderText="Rank" />
                            <asp:BoundField DataField="HallNumber" HeaderText="Hall" />
                            <asp:BoundField DataField="TheatreName" HeaderText="Theatre" />
                            <asp:BoundField DataField="Location" HeaderText="Location" />
                            <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
                            <asp:BoundField DataField="PaidTickets" HeaderText="Paid Tickets" />
                            <asp:BoundField DataField="OccupancyPct" HeaderText="Occupancy %"
                                DataFormatString="{0:F1}%" />
                            <asp:BoundField DataField="Revenue" HeaderText="Revenue (Rs.)" DataFormatString="{0:N2}" />
                        </Columns>
                        <HeaderStyle CssClass="table-dark" />
                        <AlternatingRowStyle BackColor="#f8f9fa" />
                    </asp:GridView>
                </div>
            </div>
        </asp:Panel>
    </asp:Content>