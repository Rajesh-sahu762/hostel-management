<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="Report.aspx.cs" Inherits="admin_Report" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="main-content1 p-4">
  <h3 class="mb-4">📊 Reports & Analytics</h3>

  <!-- Summary Cards -->
  <div class="row g-4 mb-4">
    <div class="col-md-3">
      <div class="card text-white border-0 shadow" style="background-color:#03A9F4;">
        <div class="card-body text-center">
          <h6>Total Students</h6>
          <h2><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></h2>
        </div>
      </div>
    </div>

    <div class="col-md-3">
      <div class="card text-white border-0 shadow" style="background-color:#4CAF50;">
        <div class="card-body text-center">
          <h6>Occupied Rooms</h6>
          <h2><asp:Label ID="lblOccupiedRooms" runat="server" Text="0"></asp:Label></h2>
        </div>
      </div>
    </div>

    <div class="col-md-3">
      <div class="card text-dark border-0 shadow" style="background-color:#FFEB3B;">
        <div class="card-body text-center">
          <h6>Pending Rent</h6>
          <h2><asp:Label ID="lblPendingRent" runat="server" Text="0"></asp:Label></h2>
        </div>
      </div>
    </div>

    <div class="col-md-3">
      <div class="card text-white border-0 shadow" style="background-color:#F44336;">
        <div class="card-body text-center">
          <h6>Open Complaints</h6>
          <h2><asp:Label ID="lblOpenComplaints" runat="server" Text="0"></asp:Label></h2>
        </div>
      </div>
    </div>
  </div>

  <!-- Rent Report -->
  <div class="card shadow-sm mb-5">
    <div class="card-header bg-white border-0 py-3">
      <h5 class="mb-0 text-secondary fw-semibold">📘 Student Rent Report</h5>
    </div>
    <div class="card-body">
      <asp:GridView ID="gvRentReport" runat="server" CssClass="table table-striped table-hover align-middle" AutoGenerateColumns="false">
        <Columns>
          <asp:BoundField DataField="FullName" HeaderText="Student Name" />
          <asp:BoundField DataField="RoomNo" HeaderText="Room No" />
          <asp:BoundField DataField="RentAmount" HeaderText="Rent Amount (₹)" />
          <asp:BoundField DataField="PaidStatus" HeaderText="Status" />
          <asp:BoundField DataField="PaymentDate" HeaderText="Payment Date" DataFormatString="{0:dd-MM-yyyy}" />
        </Columns>
      </asp:GridView>
    </div>
  </div>

  <!-- Complaints Report -->
  <div class="card shadow-sm">
    <div class="card-header bg-white border-0 py-3">
      <h5 class="mb-0 text-secondary fw-semibold">🧾 Complaints Summary</h5>
    </div>
    <div class="card-body">
      <asp:GridView ID="gvComplaints" runat="server" CssClass="table table-bordered table-hover align-middle" AutoGenerateColumns="false">
        <Columns>
          <asp:BoundField DataField="FullName" HeaderText="Student" />
          <asp:BoundField DataField="Title" HeaderText="Complaint" />
          <asp:BoundField DataField="CreatedDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
          <asp:BoundField DataField="Status" HeaderText="Status" />
        </Columns>
      </asp:GridView>
    </div>
  </div>
</div>

</asp:Content>

