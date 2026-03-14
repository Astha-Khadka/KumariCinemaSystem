<%@ Page Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Users.aspx.cs"
    Inherits="KumariCinemaSystem.Users" %>

    <asp:Content ID="Content1" ContentPlaceHolderID="TitleContent" runat="server">Users</asp:Content>
    <asp:Content ID="Content2" ContentPlaceHolderID="PageTitleContent" runat="server">User Management</asp:Content>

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
            <h5 class="fw-bold mb-4 text-primary"><i class="fas fa-edit me-2"></i>User Information Details</h5>

            <asp:Label ID="lblMessage" runat="server" CssClass="alert alert-info d-block mb-3" Visible="false">
            </asp:Label>

            <div class="row g-3">
                <div class="col-md-2">
                    <label class="form-label">User ID (Auto)</label>
                    <asp:TextBox ID="txtUserID" runat="server" CssClass="form-control bg-light" ReadOnly="true"
                        placeholder="ID"></asp:TextBox>
                </div>
                <div class="col-md-5">
                    <label class="form-label">Full Name</label>
                    <asp:TextBox ID="txtFullName" runat="server" CssClass="form-control" placeholder="Enter full name">
                    </asp:TextBox>
                </div>
                <div class="col-md-5">
                    <label class="form-label">Email</label>
                    <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Enter email address"
                        TextMode="Email"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Phone Number</label>
                    <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Enter phone number">
                    </asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Address</label>
                    <asp:TextBox ID="txtAddress" runat="server" CssClass="form-control"
                        placeholder="Enter residential address"></asp:TextBox>
                </div>
                <div class="col-md-4">
                    <label class="form-label">Registration Date</label>
                    <asp:TextBox ID="txtRegDate" runat="server" CssClass="form-control bg-light" ReadOnly="true"
                        placeholder="Auto"></asp:TextBox>
                </div>
            </div>

            <div class="mt-4 pt-3 border-top d-flex gap-2">
                <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary px-4"
                    OnClick="btnSave_Click" />
                <asp:Button ID="btnUpdate" runat="server" Text="Update" CssClass="btn btn-warning px-4 text-white"
                    OnClick="btnUpdate_Click" />
                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-danger px-4"
                    OnClick="btnDelete_Click" OnClientClick="return confirm('Confirm deletion?');" />
                <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary px-4 ms-auto"
                    OnClick="btnClear_Click" />
            </div>
        </div>

        <!-- GridView Data Card -->
        <div class="card card-custom p-4">
            <h5 class="fw-bold mb-3 text-secondary">Users List</h5>
            <div class="table-responsive">
                <asp:GridView ID="gvUsers" runat="server" AutoGenerateColumns="False"
                    CssClass="table table-hover align-middle" GridLines="None" DataKeyNames="UserId"
                    OnSelectedIndexChanged="gvUsers_SelectedIndexChanged">
                    <Columns>
                        <asp:BoundField DataField="UserId" HeaderText="ID" ItemStyle-Width="10%" />
                        <asp:BoundField DataField="UserName" HeaderText="Full Name" />
                        <asp:BoundField DataField="Email" HeaderText="Email" />
                        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                        <asp:BoundField DataField="Address" HeaderText="Address" />
                        <asp:BoundField DataField="CreatedAt" HeaderText="Reg. Date" DataFormatString="{0:d}" />
                        <asp:TemplateField>
                            <ItemTemplate>
                                <asp:LinkButton ID="btnSelect" runat="server" CommandName="Select"
                                    CssClass="btn btn-sm btn-outline-primary shadow-sm"><i class="fas fa-edit"></i> Edit
                                </asp:LinkButton>
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </asp:Content>