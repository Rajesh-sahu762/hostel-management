<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="student_Dashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="container">

    <!-- Heading -->
    <h3 class="mb-4 fw-bold">Dashboard</h3>

    <!-- Cards Row -->
    <div class="row g-4 mb-4">

        <!-- Room Number -->
        <div class="col-md-3">
            <div class="card shadow-sm p-3 text-center">
                <h6>Room No</h6>
                <h2 class="fw-bold text-primary">
                    <asp:Label ID="lblRoomNo" runat="server" Text="-"></asp:Label>
                </h2>
            </div>
        </div>

        <!-- Pending Rent -->
        <div class="col-md-3">
            <div class="card shadow-sm p-3 text-center">
                <h6>Pending Rent</h6>
                <h2 class="fw-bold text-danger">
                    <asp:Label ID="lblPendingRent" runat="server" Text="₹0"></asp:Label>
                </h2>
            </div>
        </div>

        <!-- Last Payment -->
        <div class="col-md-3">
            <div class="card shadow-sm p-3 text-center">
                <h6>Last Payment</h6>
                <h2 class="fw-bold text-success">
                    <asp:Label ID="lblLastPayment" runat="server" Text="N/A"></asp:Label>
                </h2>
            </div>
        </div>

        <!-- Total Complaints -->
        <div class="col-md-3">
            <div class="card shadow-sm p-3 text-center">
                <h6>Your Complaints</h6>
                <h2 class="fw-bold text-warning">
                    <asp:Label ID="lblComplaints" runat="server" Text="0"></asp:Label>
                </h2>
            </div>
        </div>

    </div>


    <!-- Last 5 Payments Table -->
    <div class="card p-3 shadow-sm">
        <h5 class="fw-bold mb-3">Recent Payments</h5>

        <asp:Repeater ID="rptPayments" runat="server">
            <HeaderTemplate>
                <table class="table table-striped">
                    <thead>
                        <tr>
                            <th>Month</th>
                            <th>Amount</th>
                            <th>Status</th>
                            <th>Date</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Eval("MonthName") %></td>
                    <td>₹<%# Eval("RentAmount") %></td>
                    <td>
                        <%# Eval("PaidStatus").ToString() == "Paid"
                            ? "<span class='badge bg-success'>Paid</span>"
                            : "<span class='badge bg-danger'>Pending</span>" %>
                    </td>
                    <td><%# Eval("PaymentDate") %></td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>

    </div>

</div>

</asp:Content>

