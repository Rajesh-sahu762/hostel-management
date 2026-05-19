<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="MessMenu.aspx.cs" Inherits="admin_MessMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="main-content1 p-4">
    <h3 class="mb-4">🍽 Mess Menu Management</h3>

    <div class="card p-3 mb-4">
        <h5>Add / Update Menu</h5>

        <div class="row g-3">
            <div class="col-md-3">
                <asp:DropDownList ID="ddlDay" runat="server" CssClass="form-select">
                    <asp:ListItem>Monday</asp:ListItem>
                    <asp:ListItem>Tuesday</asp:ListItem>
                    <asp:ListItem>Wednesday</asp:ListItem>
                    <asp:ListItem>Thursday</asp:ListItem>
                    <asp:ListItem>Friday</asp:ListItem>
                    <asp:ListItem>Saturday</asp:ListItem>
                    <asp:ListItem>Sunday</asp:ListItem>
                </asp:DropDownList>
            </div>

            <div class="col-md-3">
                <asp:TextBox ID="txtBreakfast" runat="server" CssClass="form-control" placeholder="Breakfast"></asp:TextBox>
            </div>

            <div class="col-md-3">
                <asp:TextBox ID="txtLunch" runat="server" CssClass="form-control" placeholder="Lunch"></asp:TextBox>
            </div>

            <div class="col-md-3">
                <asp:TextBox ID="txtDinner" runat="server" CssClass="form-control" placeholder="Dinner"></asp:TextBox>
            </div>

            <div class="col-md-3 mt-3">
                <asp:Button ID="btnSave" runat="server" Text="Save Menu" CssClass="btn btn-primary"
                    OnClick="btnSave_Click" />
            </div>
        </div>
    </div>

    <!-- Menu Table -->
    <div class="card p-3 shadow-sm">
        <h5>Weekly Menu</h5>

        <asp:GridView ID="gvMenu" runat="server" CssClass="table table-bordered table-hover mt-3"
            AutoGenerateColumns="False" DataKeyNames="MenuID"
            OnRowEditing="gvMenu_RowEditing"
            OnRowUpdating="gvMenu_RowUpdating"
            OnRowCancelingEdit="gvMenu_RowCancelingEdit">

            <Columns>
                <asp:BoundField DataField="DayName" HeaderText="Day" ReadOnly="true" />
                <asp:BoundField DataField="Breakfast" HeaderText="Breakfast" />
                <asp:BoundField DataField="Lunch" HeaderText="Lunch" />
                <asp:BoundField DataField="Dinner" HeaderText="Dinner" />
                <asp:CommandField ShowEditButton="true" />
            </Columns>

        </asp:GridView>
    </div>

</div>



</asp:Content>

