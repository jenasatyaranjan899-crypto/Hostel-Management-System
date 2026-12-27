<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="StudentDashboard.aspx.cs" Inherits="Hostel_Management.StudentDashboard" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <style>
    body { margin:0; font-family:Arial; background:#f4f6fb; }
    .topbar { background:#0f2a5c; color:#fff; padding:18px 30px; display:flex; justify-content:space-between; align-items:center; }
    .topbar h2 { margin:0; }
    .logout { padding:10px 22px; background:#fff; color:#0f2a5c; border:none; border-radius:8px; cursor:pointer; font-weight:bold; }
    .main { padding:30px; }
    h1 { color:#0f2a5c; }
    .cards { display:grid; grid-template-columns:repeat(auto-fit,minmax(220px,1fr)); gap:20px; margin-top:25px; }
    .card { background:#fff; padding:25px; border-radius:14px; box-shadow:0 4px 15px rgba(0,0,0,.08); }
    .card h3 { margin:0; color:#666; font-size:15px; }
    .value { font-size:26px; font-weight:bold; color:#0f2a5c; margin-top:12px; }
</style>

<div class="topbar">
    <h2>Hostel Management</h2>
    <asp:Button ID="btnLogout" runat="server" Text="Logout" CssClass="logout" OnClick="btnLogout_Click1" />
</div>

<div class="main">
    <h1>Welcome, <asp:Label ID="lblStudentName" runat="server" Text="Student"></asp:Label></h1>

    <div class="cards">
        <div class="card">
            <h3>My Room</h3>
            <div class="value"><asp:Label ID="lblRoomNo" runat="server" Text="Not Allotted"></asp:Label></div>
        </div>
        <div class="card">
            <h3>Monthly Fee</h3>
            <div class="value">₹<asp:Label ID="lblMonthlyFee" runat="server" Text="0"></asp:Label></div>
        </div>
        <div class="card">
            <h3>Fee Status</h3>
            <div class="value"><asp:Label ID="lblFeeStatus" runat="server" Text="Pending"></asp:Label></div>
        </div>
        <div class="card">
            <h3>Join Date</h3>
            <div class="value"><asp:Label ID="lblJoinDate" runat="server" Text="-"></asp:Label></div>
        </div>
    </div>
</div>
    </form>
</body>
</html>
