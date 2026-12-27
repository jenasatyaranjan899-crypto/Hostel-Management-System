<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="Hostel_Management.Login" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <style>
    body { margin:0; font-family:Arial; background:linear-gradient(135deg,#0f2a5c,#1e5eff); min-height:100vh; display:flex; align-items:center; justify-content:center; }
    .login-card { background:#fff; width:360px; max-width:90%; padding:35px; border-radius:16px; box-shadow:0 10px 30px rgba(0,0,0,.25); }
    .login-card h2 { margin:0; text-align:center; color:#0f2a5c; }
    .login-card p { text-align:center; color:#666; margin:8px 0 25px; }
    .input { width:100%; padding:12px; margin-bottom:15px; border:1px solid #ccc; border-radius:8px; box-sizing:border-box; }
    .btn { width:100%; padding:12px; background:#0f2a5c; color:#fff; border:none; border-radius:8px; font-size:16px; cursor:pointer; }
    .btn:hover { background:#1e5eff; }
    .error { display:block; text-align:center; color:red; margin-top:12px; }
</style>

<div class="login-card">
    <h2>Hostel Management</h2>
    <p>Admin Login</p>

    <asp:TextBox ID="txtUsername" runat="server" CssClass="input" placeholder="Username"></asp:TextBox>
    <asp:TextBox ID="txtPassword" runat="server" CssClass="input" placeholder="Password" TextMode="Password"></asp:TextBox>
    <asp:Button ID="btnLogin" runat="server" Text="Login" CssClass="btn" OnClick="btnLogin_Click" />
    <a href="Register.aspx" style="display:block;text-align:center;margin-top:16px;color:#1e5eff;text-decoration:none;">New student? Register</a>
    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
</div>
    </form>
</body>
</html>
