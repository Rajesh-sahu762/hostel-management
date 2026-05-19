<%@ Page Language="C#" AutoEventWireup="true" CodeFile="ForgotPassword.aspx.cs" Inherits="student_ForgotPassword" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Forgot Password - Student</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
</head>
<body>
    <form id="form1" runat="server">
   <div class="container">
    <div class="card p-4 mt-5" style="max-width:400px;margin:auto;">
        <h4 class="text-center mb-3">Forgot Password</h4>

        <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control mb-3" 
            placeholder="Enter your registered email"></asp:TextBox>

        <asp:Button ID="btnReset" runat="server" Text="Reset Password" CssClass="btn btn-success w-100" 
            OnClick="btnReset_Click" />

        <asp:Label ID="lblMsg" runat="server" CssClass="text-danger mt-2 d-block text-center"></asp:Label>
    </div>
</div>
    </form>
</body>
</html>
