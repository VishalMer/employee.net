<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="employee.aspx.cs" Inherits="employee_1.employee" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Register Employee</title>
    <style type="text/css">
        * {
            margin: 0;
            padding: 0;
            box-sizing: border-box;
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
        }

        body {
            background-color: #f4f6f9;
            min-height: 100vh;
            padding: 32px 20px;
            color: #1f2937;
        }

        .container {
            max-width: 1050px;
            margin: 0 auto;
            display: flex;
            flex-direction: column;
            gap: 28px;
        }

        .card {
            background-color: #ffffff;
            padding: 32px;
            border-radius: 12px;
            box-shadow: 0 8px 24px rgba(0, 0, 0, 0.08);
        }

        .page-header {
            display: flex;
            align-items: center;
            justify-content: space-between;
            margin-bottom: 24px;
            padding-bottom: 12px;
            border-bottom: 1px solid #e5e7eb;
        }

        .page-header h1 {
            font-size: 24px;
            font-weight: 600;
            color: #1f2937;
            margin: 0;
            padding: 0;
            border: none;
        }

        .btn-secondary {
            background-color: #e5e7eb;
            color: #1f2937;
            padding: 9px 18px;
            font-size: 14px;
            font-weight: 600;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.2s ease, transform 0.1s ease;
        }

        .btn-secondary:hover {
            background-color: #d1d5db;
        }

        .btn-secondary:active {
            transform: scale(0.98);
        }

        .form-table {
            width: 100%;
            max-width: 560px;
            border-collapse: collapse;
        }

        .form-table td {
            padding: 10px 8px;
            vertical-align: middle;
        }

        .form-table td:first-child {
            width: 140px;
            font-size: 14px;
            font-weight: 600;
            color: #374151;
        }

        .form-control {
            width: 100%;
            padding: 10px 12px;
            font-size: 14px;
            border: 1px solid #d1d5db;
            border-radius: 8px;
            outline: none;
            transition: border-color 0.2s ease, box-shadow 0.2s ease;
        }

        .form-control:focus {
            border-color: #2563eb;
            box-shadow: 0 0 0 3px rgba(37, 99, 235, 0.15);
        }

        .radio-list {
            border-collapse: collapse;
        }

        .radio-list td {
            padding: 0 16px 0 0;
            width: auto !important;
            font-weight: 400 !important;
        }

        .radio-list input[type="radio"] {
            margin-right: 6px;
            accent-color: #2563eb;
        }

        .btn-primary {
            background-color: #2563eb;
            color: #ffffff;
            padding: 11px 24px;
            font-size: 15px;
            font-weight: 600;
            border: none;
            border-radius: 8px;
            cursor: pointer;
            transition: background-color 0.2s ease, transform 0.1s ease;
        }

        .btn-primary:hover {
            background-color: #1d4ed8;
        }

        .btn-primary:active {
            transform: scale(0.98);
        }

        .table-wrapper {
            overflow-x: auto;
        }

        .grid-table {
            width: 100%;
            border-collapse: collapse;
            font-size: 14px;
        }

        .grid-table th {
            background-color: #f9fafb;
            color: #374151;
            font-weight: 600;
            text-align: left;
            padding: 12px 14px;
            border-bottom: 2px solid #e5e7eb;
            white-space: nowrap;
        }

        .grid-table td {
            padding: 12px 14px;
            border-bottom: 1px solid #e5e7eb;
            vertical-align: middle;
        }

        .grid-table tr:hover td {
            background-color: #f9fafb;
        }

        .emp-img {
            border-radius: 8px;
            object-fit: cover;
            border: 1px solid #e5e7eb;
        }

        .action-link {
            text-decoration: none;
            font-weight: 600;
            padding: 6px 12px;
            border-radius: 6px;
            display: inline-block;
            font-size: 13px;
            transition: background-color 0.2s ease;
        }

        .edit-link {
            color: #2563eb;
            background-color: #eff6ff;
        }

        .edit-link:hover {
            background-color: #dbeafe;
        }

        .delete-link {
            color: #dc2626;
            background-color: #fee2e2;
        }

        .delete-link:hover {
            background-color: #fecaca;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">

            <div class="card">
                <div class="page-header">
                    <h1>Register Employee</h1>
                    <asp:Button ID="btnDashboard" runat="server" Text="Back to Dashboard" OnClick="btnDashboard_Click" CssClass="btn-secondary" />
                </div>
                <table class="form-table">
                    <tr>
                        <td>
                            <asp:Label ID="lblNm" runat="server" Text="Full Name :"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="txtNm" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblEml" runat="server" Text="Email :"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="txtEml" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblPwd" runat="server" Text="Password :"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="txtPwd" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblGen" runat="server" Text="Gender :"></asp:Label></td>
                        <td>
                            <asp:RadioButtonList ID="rblGen" runat="server" AutoPostBack="True" RepeatDirection="Horizontal" CssClass="radio-list">
                                <asp:ListItem>Male</asp:ListItem>
                                <asp:ListItem>Female</asp:ListItem>
                            </asp:RadioButtonList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblCt" runat="server" Text="City :"></asp:Label></td>
                        <td>
                            <asp:DropDownList ID="ddlCt" runat="server" AutoPostBack="True" CssClass="form-control">
                                <asp:ListItem>Rajkot</asp:ListItem>
                                <asp:ListItem>Ahemdabad</asp:ListItem>
                                <asp:ListItem>Surat</asp:ListItem>
                                <asp:ListItem>Vadodara</asp:ListItem>
                                <asp:ListItem>Gandhinagar</asp:ListItem>
                            </asp:DropDownList>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblMbl" runat="server" Text="Mobile No. :"></asp:Label></td>
                        <td>
                            <asp:TextBox ID="txtMbl" runat="server" CssClass="form-control"></asp:TextBox>
                        </td>
                    </tr>
                    <tr>
                        <td>
                            <asp:Label ID="lblImg" runat="server" Text="Image :"></asp:Label></td>
                        <td>
                            <asp:FileUpload ID="flpImg" runat="server" CssClass="form-control" />
                        </td>
                    </tr>
                    <tr>
                        <td></td>
                        <td>
                            <asp:Button ID="btn_Save" runat="server" Text="Save Employee" OnClick="btn_Save_Click" CssClass="btn-primary" />
                        </td>
                    </tr>
                </table>
            </div>

            <div class="card">
                <div class="table-wrapper">
                    <asp:GridView ID="GridView1" runat="server" AutoGenerateColumns="False" OnRowCommand="GridView1_RowCommand" CssClass="grid-table" GridLines="None">
                        <Columns>
                            <asp:TemplateField HeaderText="ID">
                                <ItemTemplate>
                                    <asp:Label ID="Label1" runat="server" Text='<%# Eval("Id") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Name">
                                <ItemTemplate>
                                    <asp:Label ID="Label2" runat="server" Text='<%# Eval("Name") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Email">
                                <ItemTemplate>
                                    <asp:Label ID="Label3" runat="server" Text='<%# Eval("Email") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Gender">
                                <ItemTemplate>
                                    <asp:Label ID="Label4" runat="server" Text='<%# Eval("Gender") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="City">
                                <ItemTemplate>
                                    <asp:Label ID="Label5" runat="server" Text='<%# Eval("City") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Mobile No.">
                                <ItemTemplate>
                                    <asp:Label ID="Label6" runat="server" Text='<%# Eval("Mobile") %>'></asp:Label>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Image">
                                <ItemTemplate>
                                    <asp:Image ID="Image1" runat="server" Height="50" Width="50" ImageUrl='<%# Eval("Image") %>' CssClass="emp-img" />
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Edit">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LinkButton1" runat="server" Text="Edit" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_Edt" CssClass="action-link edit-link"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                            <asp:TemplateField HeaderText="Delete">
                                <ItemTemplate>
                                    <asp:LinkButton ID="LinkButton2" runat="server" Text="Delete" CommandArgument='<%# Eval("Id") %>' CommandName="cmd_Del" CssClass="action-link delete-link"></asp:LinkButton>
                                </ItemTemplate>
                            </asp:TemplateField>
                        </Columns>
                    </asp:GridView>
                </div>
            </div>

        </div>
    </form>
</body>
</html>