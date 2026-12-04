<%@ Page Language="C#" ValidateRequest="false" AutoEventWireup="true"  CodeFile="Default.aspx.cs" Inherits="Default" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Transitional//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-transitional.dtd">
<html xmlns="http://www.w3.org/1999/xhtml" >
    <head runat="server">
        <title>Business Partner End Point: Staff Hire [TEST PAGE]</title>
    </head>
    <body>
        <form id="frmMain" runat="server">
            <div>
                <h2>STAFF HIRE TEST PAGE</h2>
                <p>This test will mimic business partnes workflow</p>
                <p>
                    <asp:Button ID="btnStaffHire" runat="server" Text="Staff Hire Submit" OnClick="btnStaffHire_Click" />
                </p>
                <p>
                    <asp:Button ID="btnDisconnect" runat="server" Text="Disconnect Submit" OnClick="btnDisconnect_Click" />
                </p>
                <hr />
                <p><asp:TextBox ID="txtResponseObject" runat="server" TextMode="MultiLine" Rows="2" Columns="100"></asp:TextBox></p>
                <p><asp:TextBox ID="txtStaffDataContainer" runat="server" TextMode="MultiLine" Rows="30" Columns="100"></asp:TextBox></p>
            </div>
        </form>
    </body>
</html>