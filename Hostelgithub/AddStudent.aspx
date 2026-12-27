<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="AddStudent.aspx.cs" Inherits="Hostel_Management.AddStudent" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
    h1 { color:#0f2a5c; margin-top:0; }
    .box { background:#fff; padding:25px; border-radius:14px; box-shadow:0 4px 15px rgba(0,0,0,.08); max-width:600px; }
    .input { width:100%; padding:12px; margin-bottom:14px; border:1px solid #ccc; border-radius:8px; box-sizing:border-box; }
    .btn { padding:12px 28px; background:#0f2a5c; color:#fff; border:none; border-radius:8px; cursor:pointer; }
    .btn:hover { background:#1e5eff; }
    .msg { display:block; margin-top:12px; color:green; }
</style>

<h1>Add Student</h1>

<div class="box">
    <asp:TextBox ID="txtName" runat="server" CssClass="input" placeholder="Full Name"></asp:TextBox>
    <asp:TextBox ID="txtPhone" runat="server" CssClass="input" placeholder="Phone Number"></asp:TextBox>
    <asp:TextBox ID="txtEmail" runat="server" CssClass="input" placeholder="Email"></asp:TextBox>
    <asp:TextBox ID="txtAddress" runat="server" CssClass="input" placeholder="Address" TextMode="MultiLine" Rows="3"></asp:TextBox>

    <asp:DropDownList ID="ddlRoom" runat="server" CssClass="input">
        <asp:ListItem Text="Select Room" Value="0"></asp:ListItem>
    </asp:DropDownList>

    <asp:TextBox ID="txtJoinDate" runat="server" CssClass="input" TextMode="Date"></asp:TextBox>

    <asp:Button ID="btnAddStudent" runat="server" Text="Add Student" CssClass="btn" OnClick="btnAddStudent_Click" />
    <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
</div>
</asp:Content>
