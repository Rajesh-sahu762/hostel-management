<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="StudentPayments.aspx.cs" Inherits="student_StudentPayments" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="main-content1 p-4">
    <h3 class="mb-4">💰 My Payments</h3>

    <div class="card p-3 shadow-sm">
        <h5>Payment History</h5>

        <asp:Repeater ID="rptPayments" runat="server">
            <HeaderTemplate>
                <table class="table table-hover mt-3">
                    <thead class="table-dark">
                        <tr>
                            <th>Month</th>
                            <th>Rent Amount (₹)</th>
                            <th>Status</th>
                            <th>Payment Date</th>
                            <th>Invoice</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Eval("MonthName") %></td>
                    <td>₹ <%# Eval("RentAmount") %></td>
                    <td>
                        <%# Eval("PaidStatus").ToString() == "Paid"
                        ? "<span class='badge bg-success'>Paid</span>"
                        : "<span class='badge bg-danger'>Pending</span>" %>
                    </td>
                    <td><%# Eval("PaymentDate") %></td>
                    <td>
                        <%# Eval("PaidStatus").ToString() == "Paid" 
                        ? "<a href='Invoice.aspx?pid=" + Eval("PaymentID") + "' class=\"btn btn-sm btn-primary\">Download</a>"
                        : "<span class='text-muted'>--</span>" %>
                    </td>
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

