<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Dashboard.aspx.cs" Inherits="Hostel_Management.Dashboard" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
    h1 { color:#0f2a5c; margin-top:0; }
    .cards { display:grid; grid-template-columns:repeat(auto-fit,minmax(200px,1fr)); gap:20px; margin-top:25px; }
    .card { background:#fff; padding:25px; border-radius:14px; box-shadow:0 4px 15px rgba(0,0,0,.08); }
    .card h3 { margin:0; color:#666; font-size:15px; }
    .card .number { font-size:34px; font-weight:bold; color:#0f2a5c; margin-top:12px; }
</style>

<h1>Dashboard</h1>
<p>Welcome, <asp:Label ID="lblAdminName" runat="server" Text="Admin"></asp:Label></p>

<div class="cards">
    <div class="card">
        <h3>Total Students</h3>
        <div class="number"><asp:Label ID="lblTotalStudents" runat="server" Text="0"></asp:Label></div>
    </div>
    <div class="card">
        <h3>Total Rooms</h3>
        <div class="number"><asp:Label ID="lblTotalRooms" runat="server" Text="0"></asp:Label></div>
    </div>
    <div class="card">
        <h3>Fees Collected</h3>
        <div class="number">₹<asp:Label ID="lblFeesCollected" runat="server" Text="0"></asp:Label></div>
    </div>
    <div class="card">
        <h3>Pending Fees</h3>
        <div class="number">₹<asp:Label ID="lblPendingFees" runat="server" Text="0"></asp:Label></div>
    </div>
</div>
</asp:Content>
