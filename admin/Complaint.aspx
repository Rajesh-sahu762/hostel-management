<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="Complaint.aspx.cs" Inherits="admin_Complaint" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    <div class="main-content1 p-4">
  <h3 class="mb-4">Complaints & Notices</h3>

  <div class="row">
    <!-- Complaints Section -->
    <div class="col-md-7">
      <div class="card p-3 mb-4 shadow-sm">
        <h5 class="mb-3">Student Complaints</h5>
        <table class="table table-hover">
          <thead class="table-dark">
            <tr>
              <th>Student</th>
              <th>Title</th>
              <th>Status</th>
              <th>Action</th>
            </tr>
          </thead>
          <tbody id="complaintTable" runat="server">
            <tr><td colspan="4" class="text-center text-muted">Loading...</td></tr>
          </tbody>
        </table>
      </div>
    </div>

    <!-- Notices Section -->
    <div class="col-md-5">
      <div class="card p-3 shadow-sm">
        <h5>Add New Notice</h5>
        <div class="mb-2">
          <asp:TextBox ID="txtNoticeTitle" runat="server" CssClass="form-control mb-2" Placeholder="Notice Title"></asp:TextBox>
          <asp:TextBox ID="txtNoticeMsg" runat="server" CssClass="form-control mb-2" TextMode="MultiLine" Rows="3" Placeholder="Notice Message"></asp:TextBox>
          <asp:Button ID="btnAddNotice" runat="server" Text="Add Notice" CssClass="btn btn-primary w-100" OnClick="btnAddNotice_Click" />
        </div>
        <hr />
        <h6>Recent Notices</h6>
        <ul id="noticeList" runat="server" class="list-group mt-2"></ul>
      </div>
    </div>
  </div>
</div>

<!-- AJAX -->
<script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
<script>
    function markResolved(id) {
        if (confirm("Mark this complaint as resolved?")) {
            $.ajax({
                type: "POST",
                url: "Complaint.aspx/ResolveComplaint",
                data: JSON.stringify({ complaintId: id }),
                contentType: "application/json; charset=utf-8",
                dataType: "json",
                success: function (response) {
                    alert("Complaint marked as resolved!");
                    location.reload();
                },
                error: function () {
                    alert("Error updating complaint.");
                }
            });
        }
    }
</script>


</asp:Content>

