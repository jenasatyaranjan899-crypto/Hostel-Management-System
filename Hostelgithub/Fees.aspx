<%@ Page Title="" Language="C#" MasterPageFile="~/Admin.Master" AutoEventWireup="true" CodeBehind="Fees.aspx.cs" Inherits="Hostel_Management.Fees" %>
<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <style>
    h1 { color:#0f2a5c; margin-top:0; }
    .box { background:#fff; padding:25px; border-radius:14px; box-shadow:0 4px 15px rgba(0,0,0,.08); margin-bottom:25px; max-width:600px; }
    .input { width:100%; padding:12px; margin-bottom:14px; border:1px solid #ccc; border-radius:8px; box-sizing:border-box; }
    .btn { padding:12px 28px; background:#0f2a5c; color:#fff; border:none; border-radius:8px; cursor:pointer; }
    .btn:hover { background:#1e5eff; }
    .msg { display:block; margin-top:12px; color:green; }
    .grid { width:100%; border-collapse:collapse; background:#fff; }
    .grid th { background:#0f2a5c; color:#fff; padding:12px; text-align:left; }
    .grid td { padding:12px; border-bottom:1px solid #eee; }
</style>

<h1>Fees</h1>

<div class="box">
    <asp:DropDownList ID="ddlStudent" runat="server" CssClass="input">
        <asp:ListItem Text="Select Student" Value="0"></asp:ListItem>
    </asp:DropDownList>

    <asp:TextBox ID="txtAmount" runat="server" CssClass="input" placeholder="Amount" TextMode="Number"></asp:TextBox>

    <asp:DropDownList ID="ddlMonth" runat="server" CssClass="input">
        <asp:ListItem Text="Select Month" Value="0"></asp:ListItem>
        <asp:ListItem Text="January" Value="January"></asp:ListItem>
        <asp:ListItem Text="February" Value="February"></asp:ListItem>
        <asp:ListItem Text="March" Value="March"></asp:ListItem>
        <asp:ListItem Text="April" Value="April"></asp:ListItem>
        <asp:ListItem Text="May" Value="May"></asp:ListItem>
        <asp:ListItem Text="June" Value="June"></asp:ListItem>
        <asp:ListItem Text="July" Value="July"></asp:ListItem>
        <asp:ListItem Text="August" Value="August"></asp:ListItem>
        <asp:ListItem Text="September" Value="September"></asp:ListItem>
        <asp:ListItem Text="October" Value="October"></asp:ListItem>
        <asp:ListItem Text="November" Value="November"></asp:ListItem>
        <asp:ListItem Text="December" Value="December"></asp:ListItem>
    </asp:DropDownList>

    <asp:TextBox ID="txtPaymentDate" runat="server" CssClass="input" TextMode="Date"></asp:TextBox>

    <asp:DropDownList ID="ddlStatus" runat="server" CssClass="input">
        <asp:ListItem Text="Paid" Value="Paid"></asp:ListItem>
        <asp:ListItem Text="Pending" Value="Pending"></asp:ListItem>
    </asp:DropDownList>

    <asp:Button ID="btnAddPayment" runat="server" Text="Add Payment" CssClass="btn" OnClick="btnAddPayment_Click" />
    <asp:Label ID="lblMessage" runat="server" CssClass="msg"></asp:Label>
</div>

<asp:GridView ID="gvPayments" runat="server" CssClass="grid" AutoGenerateColumns="False" DataKeyNames="PaymentId">
    <Columns>
        <asp:BoundField DataField="PaymentId" HeaderText="ID" ReadOnly="True" />
        <asp:BoundField DataField="FullName" HeaderText="Student" ReadOnly="True" />
        <asp:BoundField DataField="Amount" HeaderText="Amount" />
        <asp:BoundField DataField="PaymentMonth" HeaderText="Month" />
        <asp:BoundField DataField="PaymentDate" HeaderText="Date" DataFormatString="{0:dd-MM-yyyy}" />
        <asp:BoundField DataField="Status" HeaderText="Status" />
        <asp:CommandField ShowEditButton="True" ShowDeleteButton="True" />
    </Columns>
</asp:GridView>
</asp:Content>
