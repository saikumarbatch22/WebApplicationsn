<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplicationsn.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <asp:Label ID="lbluser" runat="server" Text="Username"></asp:Label>
<br />
            <asp:Button ID="btnFore" runat="server" Text="ForeColor" OnClick="btnFore_Click" />
            <asp:Button ID="btnBack" runat="server" Text="BackColor" OnClick="btnBack_Click" />
        </div>
    </form>
</body>
</html>
