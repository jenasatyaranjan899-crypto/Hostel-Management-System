
<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="Hostel_Management.Register" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <style>
    body { margin:0; font-family:Arial; background:linear-gradient(135deg,#0f2a5c,#1e5eff); min-height:100vh; display:flex; align-items:center; justify-content:center; }
    .card { background:#fff; width:380px; max-width:90%; padding:35px; border-radius:16px; box-shadow:0 10px 30px rgba(0,0,0,.25); }
    .card h2 { margin:0; text-align:center; color:#0f2a5c; }
    .card p { text-align:center; color:#666; margin:8px 0 25px; }
    .input { width:100%; padding:12px; margin-bottom:14px; border:1px solid #ccc; border-radius:8px; box-sizing:border-box; }
    .btn { width:100%; padding:12px; background:#0f2a5c; color:#fff; border:none; border-radius:8px; font-size:16px; cursor:pointer; }
    .btn:hover { background:#1e5eff; }
    .link { display:block; text-align:center; margin-top:16px; color:#1e5eff; text-decoration:none; }
    .error { display:block; text-align:center; color:red; margin-top:12px; }
</style>

<div class="card">
    <h2>Student Register</h2>
    <p>Create your hostel account</p>

    <asp:TextBox ID="txtName" runat="server" CssClass="input" placeholder="Full Name"></asp:TextBox>
    <asp:TextBox ID="txtPhone" runat="server" CssClass="input" placeholder="Phone Number"></asp:TextBox>
    <asp:TextBox ID="txtEmail" runat="server" CssClass="input" placeholder="Email"></asp:TextBox>
    <asp:TextBox ID="txtPassword" runat="server" CssClass="input" placeholder="Password" TextMode="Password"></asp:TextBox>
    <asp:TextBox ID="txtConfirmPassword" runat="server" CssClass="input" placeholder="Confirm Password" TextMode="Password"></asp:TextBox>
    <asp:Button ID="btnRegister" runat="server" Text="Register" CssClass="btn" OnClick="btnRegister_Click" />
    <asp:Label ID="lblError" runat="server" CssClass="error"></asp:Label>
    <a class="link" href="Login.aspx">Already have an account? Login</a>
</div>
    </form>
</body>
</html>
