<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Rooms.aspx.cs" Inherits="Hostel_Management.Rooms" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        h1 { color:#0f2a5c; margin-top:0; }
        .box { background:#fff; padding:25px; border-radius:14px; box-shadow:0 4px 15px rgba(0,0,0,.08); margin-bottom:25px; }
        .input { width:100%; padding:12px; margin-bottom:14px; border:1px solid #ccc; border-radius:8px; box-sizing:border-box; }
        .btn { padding:12px 28px; background:#0f2a5c; color:#fff; border:none; border-radius:8px; cursor:pointer; }
        .btn:hover { background:#1e5eff; }
        .msg { display:block; margin-top:12px; color:green; }
        .grid { width:100%; border-collapse:collapse; background:#fff; }
        .grid th { background:#0f2a5c; color:#fff; padding:12px; text-align:left; }
        .grid td { padding:12px; border-bottom:1px solid #eee; }
    </style>

    <h1>Rooms</h1>

    <div class="box">
        <asp:TextBox ID="txtRoomNo" runat="server" CssClass="input" placeholder="Room Number"></asp:TextBox>
        <asp:TextBox ID="txtCapacity" runat="server" CssClass="input" placeholder="Capacity" TextMode="Number"></asp:TextBox>
        <asp:TextBox ID="txtMonthlyFee" runat="server" CssClass="input" placeholder="Monthly Fee" TextMode="Number"></asp:TextBox>
        <asp:Button ID="btnAddRoom" runat="server" Text="Add Room" CssClass="btn" OnClick="btnAddRoom_Click" />
        <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
    </div>

    <asp:GridView ID="gvRooms" runat="server" CssClass="grid" AutoGenerateColumns="False" DataKeyNames="RoomId"
        OnRowEditing="gvRooms_RowEditing" OnRowCancelingEdit="gvRooms_RowCancelingEdit"
        OnRowUpdating="gvRooms_RowUpdating" OnRowDeleting="gvRooms_RowDeleting">
        <Columns>
            <asp:BoundField DataField="RoomId" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="RoomNo" HeaderText="Room No" />
            <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
            <asp:BoundField DataField="MonthlyFee" HeaderText="Monthly Fee" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>