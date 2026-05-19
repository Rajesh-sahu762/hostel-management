<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="MyProfile.aspx.cs" Inherits="student_MyProfile" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

<div class="main-content1 p-4">
    <h3 class="mb-4 d-flex align-items-center">
    <asp:Image ID="imgTitleProfile" runat="server" Width="45" Height="45"
        CssClass="rounded-circle me-2 border" />
    My Profile
</h3>

    <div class="card p-4 shadow-sm" style="max-width:650px;">

        <div class="mb-3">
            <label class="form-label">Full Name</label>
            <asp:TextBox ID="txtName" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label class="form-label">Email</label>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label class="form-label">Phone</label>
            <asp:TextBox ID="txtPhone" runat="server" CssClass="form-control"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label class="form-label">Room Number</label>
            <asp:TextBox ID="txtRoom" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
        </div>

        <div class="mb-3">
            <label class="form-label">Join Date</label>
            <asp:TextBox ID="txtJoinDate" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
        </div>
        <div class="mb-3">
    <label class="form-label">Profile Image</label>
    <asp:FileUpload ID="filePhoto" runat="server" CssClass="form-control" />
</div>

<div class="mb-3">
    <asp:Image ID="imgPreview" runat="server" Width="120" Height="120" 
               Style="border-radius:50%; object-fit:cover;" />
</div>

        <asp:Button ID="btnUpdate" runat="server" Text="Update Profile" CssClass="btn btn-primary"
            OnClick="btnUpdate_Click" />

        <asp:Label ID="lblMsg" runat="server" CssClass="mt-3 d-block"></asp:Label>
    </div>
</div>

</asp:Content>

