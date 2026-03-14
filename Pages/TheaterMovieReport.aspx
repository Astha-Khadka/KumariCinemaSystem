<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="TheaterMovieReport.aspx.cs"
    Inherits="KumariCinemaSystem.TheaterMovieReport" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Theater Hall Schedule</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">Theater Hall Schedule
    </asp:Content>

    <asp:Content ID="Content3" ContentPlaceHolderID="HeadContent" runat="server">
        <style>
            .hall-header {
                background: linear-gradient(135deg, #28a745, #1a6e30);
                color: white;
                border-radius: 12px;
                padding: 1.5rem;
            }
        </style>
    </asp:Content>

    <asp:Content ID="Content4" ContentPlaceHolderID="MainContent" runat="server">
        <div class="row g-4">
            <!-- Filter Panel -->
            <div class="col-lg-4">
                <div class="card card-custom p-4 shadow-sm border-0">
                    <h5 class="fw-bold mb-4 text-primary"><i class="fas fa-filter me-2"></i>Select Location</h5>
                    <div class="mb-3">
                        <label class="form-label small fw-bold text-muted">Theater</label>
                        <asp:DropDownList ID="ddlTheatre" runat="server" CssClass="form-select" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlTheatre_Changed">
                        </asp:DropDownList>
                    </div>
                    <div class="mb-3">
                        <label class="form-label small fw-bold text-muted">Hall</label>
                        <asp:DropDownList ID="ddlHall" runat="server" CssClass="form-select" AutoPostBack="true"
                            OnSelectedIndexChanged="ddlHall_Changed">
                            <asp:ListItem Text="-- Select Hall --" Value="0" />
                        </asp:DropDownList>
                    </div>
                </div>

                <asp:Panel ID="pnlHallSummary" runat="server" Visible="false" CssClass="mt-4">
                    <div class="hall-header shadow-sm">
                        <div class="d-flex align-items-center mb-3">
                            <div class="bg-white bg-opacity-25 rounded-circle p-3 me-3">
                                <i class="fas fa-building fa-2x"></i>
                            </div>
                            <div>
                                <h5 class="mb-0 fw-bold">
                                    <asp:Literal ID="litHallName" runat="server"></asp:Literal>
                                </h5>
                                <small class="opacity-75">
                                    <asp:Literal ID="litTheaterName" runat="server"></asp:Literal>
                                </small>
                            </div>
                        </div>
                        <div
                            class="d-flex justify-content-between small border-top border-white border-opacity-25 pt-3">
                            <span>Capacity: <strong>
                                    <asp:Literal ID="litCapacity" runat="server">0</asp:Literal>
                                </strong></span>
                            <span>Shows: <strong>
                                    <asp:Literal ID="litShowCount" runat="server">0</asp:Literal>
                                </strong></span>
                        </div>
                    </div>
                </asp:Panel>
            </div>

            <!-- Schedule Results -->
            <div class="col-lg-8">
                <asp:Panel ID="pnlResult" runat="server" Visible="false">
                    <div class="card card-custom p-4 h-100 shadow-sm border-0">
                        <div class="d-flex justify-content-between align-items-center mb-4">
                            <h5 class="fw-bold mb-0 text-primary"><i class="fas fa-calendar-alt me-2"></i>Scheduled
                                Shows</h5>
                            <asp:Button ID="btnPrint" runat="server" Text="Print Schedule"
                                CssClass="btn btn-sm btn-dark" OnClientClick="window.print(); return false;" />
                        </div>

                        <div class="table-responsive">
                            <asp:GridView ID="gvSchedule" runat="server" AutoGenerateColumns="False"
                                CssClass="table table-hover align-middle" GridLines="None"
                                EmptyDataText="No showtimes found for this hall.">
                                <Columns>
                                    <asp:TemplateField HeaderText="Movie">
                                        <ItemTemplate>
                                            <div class="d-flex align-items-center">
                                                <div class="bg-light rounded p-2 me-3"><i
                                                        class="fas fa-film text-muted"></i></div>
                                                <div>
                                                    <div class="fw-bold text-dark">
                                                        <%# Eval("MovieTitle") %>
                                                    </div>
                                                    <small class="text-muted">
                                                        <%# Eval("Genre") %> | <%# Eval("Duration") %> mins
                                                    </small>
                                                </div>
                                            </div>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                    <asp:BoundField DataField="ShowDate" HeaderText="Date"
                                        DataFormatString="{0:MMM dd, yyyy}" />
                                    <asp:BoundField DataField="ShowTime" HeaderText="Time"
                                        DataFormatString="{0:hh:mm tt}" />
                                    <asp:TemplateField HeaderText="Avg. Revenue">
                                        <ItemTemplate>
                                            <span class="fw-bold text-success">Rs. <%# Eval("Price", "{0:N2}" ) %>
                                                    </span>
                                        </ItemTemplate>
                                    </asp:TemplateField>
                                </Columns>
                            </asp:GridView>
                        </div>
                    </div>
                </asp:Panel>

                <div class="h-100 d-flex align-items-center justify-content-center opacity-10" id="divEmpty"
                    runat="server">
                    <i class="fas fa-calendar-check fa-10x"></i>
                </div>
            </div>
        </div>
    </asp:Content>