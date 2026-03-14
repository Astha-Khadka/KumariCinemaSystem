<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="UserTicket.aspx.cs"
    Inherits="KumariCinemaSystem.UserTicket" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">User Ticket Report</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">User Ticket History</asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .user-info-card {
                background: linear-gradient(135deg, #007bff, #0056b3);
                color: white;
                border-radius: 12px;
                padding: 1.5rem;
            }

            .stat-box {
                background: #fff;
                border-radius: 10px;
                padding: 1rem 1.5rem;
                text-align: center;
                box-shadow: 0 2px 8px rgba(0, 0, 0, 0.06);
                border-top: 4px solid #007bff;
            }

            .report-section-header {
                color: #495057;
                font-size: 0.9rem;
                text-transform: uppercase;
                letter-spacing: 1px;
                font-weight: 700;
                margin-bottom: 0.75rem;
                display: flex;
                align-items: center;
            }

            .report-section-header i {
                margin-right: 0.5rem;
                color: #007bff;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <div class="row g-4">
            <!-- Search Panel - Now Wide -->
            <div class="col-12">
                <div class="card card-custom p-4 shadow-sm border-0 mb-4">
                    <div class="report-section-header"><i class="fas fa-search"></i>Filter Selection</div>
                    <div class="row align-items-end g-3">
                        <div class="col-md-6">
                            <label class="form-label fw-bold small text-muted">Select User Account</label>
                            <asp:DropDownList ID="ddlUser" runat="server" CssClass="form-select" AutoPostBack="true"
                                OnSelectedIndexChanged="ddlUser_SelectedIndexChanged">
                            </asp:DropDownList>
                        </div>
                        <div class="col-md-3">
                            <asp:Button ID="btnReset" runat="server" Text="Clear Selection"
                                CssClass="btn btn-outline-secondary w-100" OnClick="btnReset_Click" />
                        </div>
                        <div class="col-md-3">
                            <asp:Panel ID="pnlUserSummary" runat="server" Visible="false">
                                <div class="user-info-card p-2 shadow-sm d-flex align-items-center">
                                    <i class="fas fa-user-circle fa-2x me-2 opacity-75"></i>
                                    <div class="overflow-hidden">
                                        <h6 class="mb-0 fw-bold text-truncate">
                                            <asp:Literal ID="litUserName" runat="server"></asp:Literal>
                                        </h6>
                                        <small class="opacity-75 d-block text-truncate">
                                            <asp:Literal ID="litEmail" runat="server"></asp:Literal>
                                        </small>
                                    </div>
                                </div>
                            </asp:Panel>
                        </div>
                    </div>

                    <div class="text-center mt-3 text-muted small" id="divPlaceholder" runat="server">
                        <p class="mb-0">Please choose a user from the list above to generate their ticket history
                            report.</p>
                    </div>
                </div>
            </div>

            <!-- Report Results - Full Width -->
            <div class="col-12">
                <asp:Panel ID="pnlResult" runat="server" Visible="false">
                    <div class="row g-3 mb-4">
                        <div class="col-md-4">
                            <div class="stat-box">
                                <h2 class="fw-bold mb-0">
                                    <asp:Literal ID="litTotalTickets" runat="server">0</asp:Literal>
                                </h2>
                                <small class="text-muted">Total Bookings</small>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="stat-box" style="border-top-color: #28a745;">
                                <h2 class="fw-bold mb-0 text-success">Rs. <asp:Literal ID="litSpent" runat="server">0.00
                                    </asp:Literal>
                                </h2>
                                <small class="text-muted">Total Spent</small>
                            </div>
                        </div>
                        <div class="col-md-4">
                            <div class="stat-box" style="border-top-color: #ffc107;">
                                <h2 class="fw-bold mb-0 text-warning">
                                    <asp:Literal ID="litConfirmed" runat="server">0</asp:Literal>
                                </h2>
                                <small class="text-muted">Paid Tickets</small>
                            </div>
                        </div>
                    </div>

                    <div class="card card-custom p-4 shadow-sm border-0">
                        <div class="d-flex justify-content-between align-items-center mb-4">
                            <div class="report-section-header mb-0"><i class="fas fa-list"></i>Transaction Details</div>
                            <asp:Button ID="btnPrint" runat="server" Text="Print Report" CssClass="btn btn-sm btn-dark"
                                OnClientClick="window.print(); return false;" />
                        </div>

                        <div class="table-responsive">
                            <asp:GridView ID="gvUserTickets" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-hover border-top" GridLines="None"
                                EmptyDataText="No recent bookings found.">
                                <Columns>
                                    <asp:BoundField DataField="IssueDate" HeaderText="Date" DataFormatString="{0:d}" />
                                    <asp:BoundField DataField="MovieTitle" HeaderText="Movie"
                                        ItemStyle-CssClass="fw-bold" />
                                    <asp:BoundField DataField="HallName" HeaderText="Hall" />
                                    <asp:BoundField DataField="SeatNumber" HeaderText="Seats" />
                                    <asp:BoundField DataField="TotalPrice" HeaderText="Amount"
                                        DataFormatString="Rs. {0:N2}" />
                                    <asp:TemplateField HeaderText="Status">
                                        <ItemTemplate>
                                            <span
                                                class='badge <%# Eval("Status").ToString() == "Confirmed" ? "bg-success" : (Eval("Status").ToString() == "Cancelled" ? "bg-danger" : "bg-warning text-dark") %>'>
                                                <%# Eval("Status") %>
                                            </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </asp:Panel>

                <!-- Removed vector icon from empty state -->
                <div class="text-center py-5 mt-4" id="divEmpty" runat="server">
                </div>
            </div>
        </div>
    </asp:Content>