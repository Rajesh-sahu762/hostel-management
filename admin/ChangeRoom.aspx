<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="ChangeRoom.aspx.cs" Inherits="admin_ChangeRoom" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="container mt-5">
    <div class="card p-4 shadow">
        <h3 class="mb-3">Change / Assign Room</h3>

        <asp:Label ID="lblName" runat="server" CssClass="h5"></asp:Label><br />
        <asp:Label ID="lblCurrentRoom" runat="server" CssClass="mb-3 d-block"></asp:Label>

        <div class="mb-3">
            <asp:DropDownList ID="ddlRooms" runat="server" CssClass="form-select"></asp:DropDownList>
        </div>

        <div class="mb-3">
            <asp:TextBox ID="txtReason" runat="server" CssClass="form-control" placeholder="Reason (optional)"></asp:TextBox>
        </div>

        <asp:Button ID="btnAssign" runat="server" Text="Assign Room" CssClass="btn btn-primary" OnClick="btnAssign_Click" />

        <asp:Label ID="lblMsg" runat="server" CssClass="text-success mt-3 d-block"></asp:Label>
    </div>
</div>


</asp:Content>

