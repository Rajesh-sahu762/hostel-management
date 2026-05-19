<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="Rooms.aspx.cs" Inherits="admin_Rooms" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    <div class="main-content1 p-4">
    <h3 class="mb-4">Room Management</h3>

    <!-- Add Room Form -->
    <div class="card p-3 mb-4 shadow-sm">
        <h5>Add / Update Room</h5>

        <div class="row g-3">
            <div class="col-md-3">
                <asp:TextBox ID="txtRoomNo" runat="server" CssClass="form-control" Placeholder="Room No"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:TextBox ID="txtCapacity" runat="server" CssClass="form-control" Placeholder="Capacity" TextMode="Number"></asp:TextBox>
            </div>
            <div class="col-md-3">
                <asp:TextBox ID="txtRent" runat="server" CssClass="form-control" Placeholder="Rent Per Seat"></asp:TextBox>
            </div>
            <div class="col-md-2">
                <asp:DropDownList ID="ddlStatus" runat="server" CssClass="form-select">
                    <asp:ListItem Text="Available" Value="Available"></asp:ListItem>
                    <asp:ListItem Text="Full" Value="Full"></asp:ListItem>
                </asp:DropDownList>
            </div>
            <div class="col-md-2 d-flex align-items-center">
                <asp:Button ID="btnAdd" runat="server" Text="Save" CssClass="btn btn-primary w-100" OnClick="btnAdd_Click" />
            </div>
        </div>
    </div>

    <!-- Room List -->
    <div class="card p-3 shadow-sm">
        <h5>All Rooms</h5>
        <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" CssClass="table table-bordered table-hover mt-3"
            DataKeyNames="RoomID" OnRowEditing="GridView1_RowEditing"
            OnRowUpdating="GridView1_RowUpdating"
            OnRowCancelingEdit="GridView1_RowCancelingEdit"
            OnRowDeleting="GridView1_RowDeleting">
            
            <Columns>
                <asp:BoundField DataField="RoomNo" HeaderText="Room No" ReadOnly="True" />
                <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
                <asp:BoundField DataField="RentPerSeat" HeaderText="Rent Per Seat" />
                <asp:BoundField DataField="Status" HeaderText="Status" />
                <asp:CheckBoxField DataField="IsOccupied" HeaderText="Occupied" />
                <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
            </Columns>
        </asp:GridView>
    </div>
</div>



</asp:Content>

