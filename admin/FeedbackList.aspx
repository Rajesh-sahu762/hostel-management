<%@ Page Title="" Language="C#" MasterPageFile="~/admin/MasterPage.master" AutoEventWireup="true" CodeFile="FeedbackList.aspx.cs" Inherits="admin_FeedbackList" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" Runat="Server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" Runat="Server">

    
<div class="main-content1 p-4">
    <h3 class="mb-4">Student Feedbacks</h3>

    <div class="card p-3">
        <asp:GridView ID="gvFeedback" runat="server" CssClass="table table-bordered"
            AutoGenerateColumns="False" DataKeyNames="FeedbackID"
            OnRowCommand="gvFeedback_RowCommand">

            <Columns>
                <asp:TemplateField HeaderText="Image">
    <ItemTemplate>
        <img src='<%# ResolveUrl(Eval("ProfileImage").ToString()) %>' 
             style="width:45px;height:45px;border-radius:50%;object-fit:cover;" />
    </ItemTemplate>
</asp:TemplateField>


                <asp:BoundField DataField="FullName" HeaderText="Student" />
                 <asp:BoundField DataField="Email" HeaderText="Email" />
        <asp:BoundField DataField="Phone" HeaderText="Phone" />
                <asp:BoundField DataField="Category" HeaderText="Category" />
                <asp:BoundField DataField="Rating" HeaderText="Rating" />
                <asp:BoundField DataField="Message" HeaderText="Feedback" />
                <asp:BoundField DataField="SubmittedAt" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
                <asp:BoundField DataField="Status" HeaderText="Status" />

                <asp:TemplateField HeaderText="Action">
                    <ItemTemplate>
                        <asp:Button ID="btnReview" runat="server"
                            Text="Mark Reviewed" CssClass="btn btn-success btn-sm"
                            CommandName="review" CommandArgument='<%# Eval("FeedbackID") %>' />
                    </ItemTemplate>
                </asp:TemplateField>

            </Columns>
        </asp:GridView>
    </div>
</div>


</asp:Content>

