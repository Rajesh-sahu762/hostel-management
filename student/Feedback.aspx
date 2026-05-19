<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="Feedback.aspx.cs" Inherits="student_Feedback" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="container mt-4">
    <h3 class="mb-4">Give Your Feedback</h3>

    <div class="card p-4 shadow-sm">

        <div class="mb-3">
            <label>Category</label>
            <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-select">
                <asp:ListItem>Mess</asp:ListItem>
                <asp:ListItem>Cleanliness</asp:ListItem>
                <asp:ListItem>Security</asp:ListItem>
                <asp:ListItem>Management</asp:ListItem>
                <asp:ListItem>Other</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="mb-3">
            <label>Rating (1-5)</label>
            <asp:DropDownList ID="ddlRating" runat="server" CssClass="form-select">
                <asp:ListItem>1</asp:ListItem>
                <asp:ListItem>2</asp:ListItem>
                <asp:ListItem>3</asp:ListItem>
                <asp:ListItem>4</asp:ListItem>
                <asp:ListItem>5</asp:ListItem>
            </asp:DropDownList>
        </div>

        <div class="mb-3">
            <label>Your Feedback</label>
            <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control" TextMode="MultiLine" Rows="4"></asp:TextBox>
        </div>

        <asp:Button ID="btnSubmit" runat="server" Text="Submit Feedback" CssClass="btn btn-success"
            OnClick="btnSubmit_Click" />

        <asp:Label ID="lblMsg" runat="server" CssClass="text-success mt-3 d-block"></asp:Label>

    </div>
</div>


</asp:Content>

