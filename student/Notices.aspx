<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="Notices.aspx.cs" Inherits="student_Notices" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="main-content1 p-4">

    <h3 class="mb-4">📢 Notices</h3>

    <div class="card p-3 shadow-sm">
        <asp:Repeater ID="rptNotices" runat="server">
            <HeaderTemplate>
                <ul class="list-group">
            </HeaderTemplate>

            <ItemTemplate>
                <li class="list-group-item">
                    <h5 class="mb-1"><%# Eval("Title") %></h5>
                    <p class="mb-1"><%# Eval("Message") %></p>
                    <small class="text-muted">
                        📅 <%# Convert.ToDateTime(Eval("PostedAt")).ToString("dd MMM yyyy, hh:mm tt") %>
                    </small>
                </li>
            </ItemTemplate>

            <FooterTemplate>
                </ul>
            </FooterTemplate>
        </asp:Repeater>

        <asp:Label ID="lblEmpty" runat="server" CssClass="text-danger" Visible="false"></asp:Label>
    </div>

</div>

</asp:Content>

