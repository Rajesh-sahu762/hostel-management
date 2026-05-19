<%@ Page Language="C#" AutoEventWireup="true" CodeFile="login.aspx.cs" Inherits="admin_login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Hostel/PG Management - Login</title>
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet" />
  <style>
    body {
      background: linear-gradient(135deg, #00bcd4, #6a1b9a);
      height: 100vh;
      display: flex;
      justify-content: center;
      align-items: center;
      font-family: 'Segoe UI', sans-serif;
    }
    .login-card {
      background: #fff;
      border-radius: 15px;
      box-shadow: 0 8px 20px rgba(0,0,0,0.2);
      padding: 2rem;
      width: 100%;
      max-width: 400px;
    }
    .login-card h3 {
      color: #00bcd4;
      font-weight: bold;
      text-align: center;
      margin-bottom: 1.5rem;
    }
    .btn-custom {
      background: #00bcd4;
      border: none;
      color: #fff;
      transition: 0.3s;
    }
    .btn-custom:hover {
      background: #0097a7;
    }
    .form-control:focus {
      border-color: #6a1b9a;
      box-shadow: 0 0 5px rgba(106,27,154,0.5);
    }
    .extra-links {
      text-align: center;
      margin-top: 1rem;
    }
    .extra-links a {
      color: #6a1b9a;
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
    <h3>Hostel/PG Login</h3>
    
      <div class="mb-3">
        <label class="form-label">Email address</label>
        <asp:TextBox ID="txtEmail" class="form-control" placeholder="Enter your email" runat="server"></asp:TextBox>
      </div>
      <div class="mb-3">
        <label class="form-label">Password</label>
        <asp:TextBox ID="txtPassword" class="form-control" placeholder="Enter your password" runat="server"></asp:TextBox>
      </div>
      <asp:Button ID="Button1" class="btn btn-custom w-100" OnClick="Button1_Click" runat="server" Text="Login" />
         <asp:Label ID="lblMsg" runat="server" Text="Label" Visible="false"></asp:Label>
  
  </div>
    </form>
</body>
</html>
