<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="student_login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
     <title>Student Login - PG Management</title>
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
    <style>
        body {
            background: #B0CE88;
            height: 100vh;
        }
        .login-card {
            max-width: 400px;
            margin: auto;
            margin-top: 10%;
            background: white;
            border-radius: 12px;
            padding: 30px;
            box-shadow: 0 5px 20px rgba(0,0,0,0.2);
        }
        .btn {
            background: #043915;
            color: #FFF;
                font-weight:bold;
                transition: ease-in 0.2s;
        }
            .btn:hover {
                background:#4C763B;
                font-weight:bold;
            }

            

           .extra-links {
      text-align: center;
      margin-top: 1rem;
    }
            .extra-links p a {
      color: #0046FF;
      letter-spacing : 0.5px;
      text-decoration: none;
    }
    .extra-links a:hover {
      text-decoration: underline;
    }

    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="login-card">
            <h4 class="text-center mb-4">Student Login</h4>
            <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control mb-3" placeholder="Email"></asp:TextBox>
            <asp:TextBox ID="txtPassword" runat="server" CssClass="form-control mb-3" TextMode="Password" placeholder="Password"></asp:TextBox>
          <div class="extra-links">
      <p><a href="ForgotPassword.aspx" class="text-center d-block mt-3">Forgot Password?</a>
</p>
    </div>
            <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn w-100" OnClick="btnLogin_Click" />
            <asp:Label ID="lblMsg" runat="server" CssClass="text-danger mt-2 d-block text-center"></asp:Label>
        </div>
        
    </form>
</body>
</html>
