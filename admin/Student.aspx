<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="Student.aspx.cs" Inherits="admin_Student" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="main-content1 p-4">
  <h3 class="mb-4">👨‍🎓 Student Management</h3>

  <!-- Add New Student -->
  <div class="card p-3 mb-4">
    <h5>Add New Student</h5>

    <div class="row g-3 mb-3">
      <div class="col-md-4">
        <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Full Name"></asp:TextBox>
      </div>
      <div class="col-md-4">
        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="Email"></asp:TextBox>
      </div>
      <div class="col-md-4">
        <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control" placeholder="Phone Number"></asp:TextBox>
      </div>
    </div>

    <div class="row g-3 mb-3">
      <div class="col-md-4">
        <asp:DropDownList ID="ddlRoom" runat="server" CssClass="form-select"></asp:DropDownList>
      </div>
      <div class="col-md-4">
        <asp:TextBox ID="txtJoinDate" runat="server" CssClass="form-control" TextMode="Date"></asp:TextBox>
      </div>
      <div class="col-md-4 d-flex align-items-center">
        <asp:Button ID="btnSave" runat="server" Text="Save" CssClass="btn btn-primary me-2" OnClick="btnSave_Click" />
        <asp:Button ID="btnClear" runat="server" Text="Clear" CssClass="btn btn-secondary" OnClick="btnClear_Click" />
      </div>
    </div>
  </div>

  <!-- Student List -->
  <div class="card p-3">
    <h5>All Students</h5>
    <asp:GridView ID="gvStudents" runat="server" CssClass="table table-bordered table-hover"
      AutoGenerateColumns="False" DataKeyNames="StudentID"
      OnRowDeleting="gvStudents_RowDeleting" OnRowCommand="gvStudents_RowCommand"
>
     <Columns>
    <asp:BoundField DataField="FullName" HeaderText="Name" />
    <asp:BoundField DataField="Email" HeaderText="Email" />
    <asp:BoundField DataField="Phone" HeaderText="Phone" />
    <asp:BoundField DataField="RoomNo" HeaderText="Room No" />
    <asp:BoundField DataField="JoinDate" HeaderText="Join Date" DataFormatString="{0:dd-MM-yyyy}" />
    <asp:BoundField DataField="IsActive" HeaderText="Active" />


    <asp:TemplateField HeaderText="Action">
        <ItemTemplate>

            <!-- Deactivate Button (only if active) -->
            <asp:Button ID="btnDeactivate"
                        runat="server"
                        Text="Deactivate"
                        CssClass="btn btn-danger btn-sm"
                        Visible='<%# Eval("IsActive").ToString() == "Yes" %>'
                        CommandName="Deactivate"
                        CommandArgument='<%# Eval("StudentID") %>' />

            <!-- Reactivate Button (only if inactive) -->
            <asp:Button ID="btnReactivate"
                        runat="server"
                        Text="Reactivate"
                        CssClass="btn btn-success btn-sm"
                        Visible='<%# Eval("IsActive").ToString() == "No" %>'
                        CommandName="Reactivate"
                        CommandArgument='<%# Eval("StudentID") %>' />

        <a href='ChangeRoom.aspx?id=<%# Eval("StudentID") %>' class="btn btn-primary btn-sm">
            Change Room
        </a>



        </ItemTemplate>
    </asp:TemplateField>


</Columns>

    </asp:GridView>
  </div>
</div>

</asp:Content>

