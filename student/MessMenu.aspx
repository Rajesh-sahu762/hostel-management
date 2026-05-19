<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="MessMenu.aspx.cs" Inherits="student_MessMenu" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">


</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">


    

      <div class="container mt-4">
            <div class="card p-3 shadow-sm">
                <h3 class="mb-3 text-center">🍽 Weekly Mess Menu</h3>

                <asp:GridView ID="gvMenu" runat="server" CssClass="table table-bordered table-hover"
                    AutoGenerateColumns="False">

                    <Columns>
                        <asp:BoundField DataField="DayName" HeaderText="Day" />
                        <asp:BoundField DataField="Breakfast" HeaderText="Breakfast" />
                        <asp:BoundField DataField="Lunch" HeaderText="Lunch" />
                        <asp:BoundField DataField="Dinner" HeaderText="Dinner" />
                    </Columns>

                </asp:GridView>
            </div>
        </div>




</asp:Content>

