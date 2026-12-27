<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="ViewStudents.aspx.cs" Inherits="Hostel_Management.ViewStudents" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
        h1 { color:#0f2a5c; margin-top:0; }
        .search { display:flex; gap:12px; margin-bottom:20px; }
        .input { flex:1; padding:12px; border:1px solid #ccc; border-radius:8px; }
        .btn { padding:12px 28px; background:#0f2a5c; color:#fff; border:none; border-radius:8px; cursor:pointer; }
        .btn:hover { background:#1e5eff; }
        .msg { display:block; margin-bottom:15px; color:green; }
        .grid { width:100%; border-collapse:collapse; background:#fff; }
        .grid th { background:#0f2a5c; color:#fff; padding:12px; text-align:left; }
        .grid td { padding:12px; border-bottom:1px solid #eee; }
    </style>

    <h1>View Students</h1>

    <div class="search">
        <asp:TextBox ID="txtSearch" runat="server" CssClass="input" placeholder="Search by student name"></asp:TextBox>
        <asp:Button ID="btnSearch" runat="server" Text="Search" CssClass="btn" OnClick="btnSearch_Click" />
    </div>
    <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>

    <asp:GridView ID="gvStudents" runat="server" CssClass="grid" AutoGenerateColumns="False" DataKeyNames="StudentId"
        OnRowEditing="gvStudents_RowEditing" OnRowCancelingEdit="gvStudents_RowCancelingEdit"
        OnRowUpdating="gvStudents_RowUpdating" OnRowDeleting="gvStudents_RowDeleting">
        <Columns>
            <asp:BoundField DataField="StudentId" HeaderText="ID" ReadOnly="True" />
            <asp:BoundField DataField="FullName" HeaderText="Name" />
            <asp:BoundField DataField="Phone" HeaderText="Phone" />
            <asp:BoundField DataField="Email" HeaderText="Email" />
            <asp:BoundField DataField="RoomNo" HeaderText="Room" ReadOnly="True" />
            <asp:BoundField DataField="JoinDate" HeaderText="Join Date" DataFormatString="{0:dd-MM-yyyy}" ReadOnly="True" />
            <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
        </Columns>
    </asp:GridView>
</asp:Content>