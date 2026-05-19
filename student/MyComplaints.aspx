<%@ Page Title="" Language="C#" MasterPageFile="~/student/site1.master" AutoEventWireup="true" CodeFile="MyComplaints.aspx.cs" Inherits="student_MyComplaints" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="main-content1 p-4">

    <h3 class="mb-4">🛠 My Complaints</h3>

    <!-- Add Complaint Form -->
    <div class="card p-3 mb-4 shadow-sm">
        <h5>Raise New Complaint</h5>

        <div class="row g-3 mt-2">
            <div class="col-md-6">
                <asp:TextBox ID="txtTitle" runat="server" CssClass="form-control"
                    placeholder="Complaint Title"></asp:TextBox>
            </div>
            <div class="col-md-12">
                <asp:TextBox ID="txtMessage" runat="server" CssClass="form-control"
                    TextMode="MultiLine" Rows="3" placeholder="Complaint Details"></asp:TextBox>
            </div>
            <div class="col-md-12">
                <asp:Button ID="btnSubmit" runat="server" Text="Submit Complaint"
                    CssClass="btn btn-primary" OnClick="btnSubmit_Click" />
            </div>
        </div>
    </div>

    <!-- List of Complaints -->
    <div class="card p-3 shadow-sm">
        <h5>My Complaint History</h5>

        <asp:Repeater ID="rptComplaints" runat="server">
            <HeaderTemplate>
                <table class="table table-striped mt-3">
                    <thead>
                        <tr>
                            <th>Title</th>
                            <th>Date</th>
                            <th>Status</th>
                            <th>Admin Remarks</th>
                        </tr>
                    </thead>
                    <tbody>
            </HeaderTemplate>

            <ItemTemplate>
                <tr>
                    <td><%# Eval("Title") %></td>
                    <td><%# Convert.ToDateTime(Eval("CreatedDate")).ToString("dd MMM yyyy") %></td>

                    <td>
                        <%# Eval("Status").ToString() == "Open" 
                            ? "<span class='badge bg-warning text-dark'>Open</span>" 
                            : "<span class='badge bg-success'>Resolved</span>" %>
                    </td>

                    <td><%# Eval("AdminRemarks") %></td>
                </tr>
            </ItemTemplate>

            <FooterTemplate>
                    </tbody>
                </table>
            </FooterTemplate>
        </asp:Repeater>

    </div>

</div>


</asp:Content>

