<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="Dashboard.aspx.cs" Inherits="admin_Default" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

   <div class="main-content1"> 
  <h3 class="mb-4">Admin Dashboard</h3>

  <!-- Dashboard Cards -->
  <div class="row g-4 mb-4">
    <div class="col-md-3">
      <div class="card text-white bg-info p-3 rounded-3 shadow">
        <h5>Total Students</h5>
        <h2><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></h2>
      </div>
    </div>
    <div class="col-md-3">
      <div class="card text-white bg-success p-3 rounded-3 shadow">
        <h5>Rooms Occupied</h5>
        <h2><asp:Label ID="lblRoomsOccupied" runat="server" Text="0"></asp:Label></h2>
      </div>
    </div>
    <div class="col-md-3">
      <div class="card text-white bg-warning p-3 rounded-3 shadow">
        <h5>Pending Payments</h5>
        <h2><asp:Label ID="lblPendingPayments" runat="server" Text="0"></asp:Label></h2>
      </div>
    </div>
    <div class="col-md-3">
      <div class="card text-white bg-danger p-3 rounded-3 shadow">
        <h5>Open Complaints</h5>
        <h2><asp:Label ID="lblPendingComplaints" runat="server" Text="0"></asp:Label></h2>
      </div>
    </div>
  </div>

  <!-- Recent Students -->
  <div class="card p-3 shadow-sm">
    <h5>Recent Students</h5>
    <asp:Repeater ID="rptStudents" runat="server">
      <HeaderTemplate>
        <table class="table mt-3 table-hover">
          <thead class="table-light">
            <tr>
              <th>Name</th>
              <th>Room No</th>
              <th>Payment</th>
              <th>Phone</th>
            </tr>
          </thead>
          <tbody>
      </HeaderTemplate>
      <ItemTemplate>
        <tr>
          <td><%# Eval("FullName") %></td>
          <td><%# Eval("RoomNo") %></td>
          <td>
            <%# Eval("PaidStatus").ToString() == "Paid"
                ? "<span class='badge bg-success'>Paid</span>"
                : "<span class='badge bg-danger'>Pending</span>" %>
          </td>
          <td><%# Eval("Phone") %></td>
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

