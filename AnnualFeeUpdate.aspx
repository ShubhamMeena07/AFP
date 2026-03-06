<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AnnualFeeUpdate.aspx.cs" Inherits="AnnualFeeUpdate.AnnualFeeUpdate" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Annual Fee Update Module</title>

<style>

/* ===== GLOBAL ===== */
body {
    margin: 0;
    font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
    background: #f7f8fa;
    color: #2a2a2a;
}

/* ===== HEADER ===== */
.header {
    background: #ffffff;
    color: #222222;
    padding: 22px 0;
    text-align: center;
    font-size: 28px;
    font-weight: 600;
    letter-spacing: 1px;
    border-bottom: 1px solid #e1e1e5;
    box-shadow: 0 4px 10px rgba(0,0,0,0.05);
}

/* ===== CONTAINER ===== */
.container-box {
    width: 95%;
    max-width: 1200px;
    margin: 30px auto;
    background: #ffffff;
    padding: 30px;
    border-radius: 12px;
    border: 1px solid #e1e1e5;
    box-shadow: 0 8px 25px rgba(0,0,0,0.08);
}

/* ===== SECTION TITLES ===== */
.section-title {
    font-size: 18px;
    font-weight: 600;
    margin-bottom: 15px;
    color: #343434;
}

/* ===== TABLE ===== */
table {
    border-collapse: collapse;
    width: 100%;
    margin-top: 20px;
    font-size: 14px;
}

th {
    background: #fafafa;
    color: #444444;
    padding: 12px;
    font-weight: 600;
    border-bottom: 1px solid #ddd;
}

td {
    padding: 10px;
    text-align: center;
    border-bottom: 1px solid #eee;
}

tr:hover {
    background: #fcfcfc;
    transition: 0.2s ease-in-out;
}

/* ===== FORM CONTROLS ===== */
input[type=text], select {
    padding: 9px 12px;
    border-radius: 8px;
    border: 1px solid #ccc;
    background: #ffffff;
    color: #333;
    width: 100%;
    box-sizing: border-box;
    font-size: 14px;
    transition: all 0.3s ease;
}

input[type=text]:focus, select:focus {
    border-color: #80caff;
    box-shadow: 0 0 8px rgba(128, 202, 255, 0.4);
    outline: none;
}

/* ===== BUTTONS ===== */
input[type=submit], .btn {
    padding: 10px 20px;
    border-radius: 25px;
    border: none;
    font-size: 15px;
    font-weight: 500;
    cursor: pointer;
    transition: all 0.3s ease;
    background: #5a72ff;     /* Primary accent */
    color: white;
    box-shadow: 0 4px 12px rgba(90,114,255,0.3);
}

input[type=submit]:hover, .btn:hover {
    transform: translateY(-2px);
    background: #4250d2;
    box-shadow: 0 6px 18px rgba(66,80,210,0.4);
}

/* Secondary Buttons */
.btn-secondary {
    background: #e3e3e3;
    color: #444;
}

.btn-secondary:hover {
    background: #cfcfcf;
}

/* ===== SUCCESS & ERROR ===== */
.message-success {
    background: #e6f7e8;
    color: #276738;
    padding: 12px;
    border-radius: 8px;
    border-left: 4px solid #28a745;
    margin-top: 12px;
    font-size: 14px;
}

.message-error {
    background: #fde8e8;
    color: #842029;
    padding: 12px;
    border-radius: 8px;
    border-left: 4px solid #dc3545;
    margin-top: 12px;
    font-size: 14px;
}

/* ===== SMALL INPUT ===== */
.smallBox {
    width: 90px;
    height: 30px;
    font-size: 14px;
    border-radius: 7px;
    padding: 4px 6px;
    border: 1px solid #ccc;
    background: #fff;
    color: #333;
}

/* ===== CARD / BOX EFFECT ===== */
.shadow-card {
    background: #ffffff;
    border-radius: 12px;
    padding: 18px;
    border: 1px solid #eaeaea;
    box-shadow: 0 8px 25px rgba(0,0,0,0.06);
    margin-bottom: 22px;
}
</style>

</head>

<body>

<form id="form1" runat="server">

<div class="header">
    Annual Fee Update Module
</div>

<div class="container-box">

<!-- DROPDOWN -->
<table>
<tr>
    <td style="width:200px;"><b>Select Option:</b></td>
    <td>
        <asp:DropDownList ID="ddlOption" runat="server" 
            AutoPostBack="true"
            OnSelectedIndexChanged="ddlOption_SelectedIndexChanged">
            <asp:ListItem Text="-- Select --" Value="0"></asp:ListItem>
            <asp:ListItem Text="Bulk Upload" Value="Bulk"></asp:ListItem>
            <asp:ListItem Text="Single Insert" Value="Single"></asp:ListItem>
            <asp:ListItem Text="Single Update" Value="singleUpdate"></asp:ListItem>
        </asp:DropDownList>
    </td>
</tr>
</table>

<!-- ================= BULK ================= -->
<asp:Panel ID="pnlBulk" runat="server" Visible="false">

<h3>Bulk Upload</h3>

<table>
<tr>
    <td style="width:200px;">Select File (CSV)</td>
    <td><asp:FileUpload ID="fileUpload" runat="server" /></td>
</tr>
<tr>
    <td colspan="2">
        <asp:Button ID="btnUpload" runat="server"
            Text="Upload"
            OnClick="btnUpload_Click" />
    </td>
</tr>
<tr>
    <td colspan="2">
        <asp:Label ID="lblBulkMessage" runat="server"></asp:Label>
    </td>
</tr>
</table>

    <br />

   <asp:GridView ID="gvDuplicateInstitute" runat="server"
    AutoGenerateColumns="false"
    CssClass="table"
    DataKeyNames="applicationNo"
    OnRowEditing="gvDuplicateInstitute_RowEditing"
    OnRowCancelingEdit="gvDuplicateInstitute_RowCancelingEdit"
    OnRowUpdating="gvDuplicateInstitute_RowUpdating"
    OnRowDataBound="gvDuplicateInstitute_RowDataBound">

<Columns>

<asp:BoundField DataField="applicationNo" HeaderText="ApplicationNo" ReadOnly="true"/>

<asp:BoundField DataField="instituteCode" HeaderText="InstituteCode" ReadOnly="true"/>



<asp:TemplateField HeaderText="Fee">
<ItemTemplate>
<%# Eval("fee") %>
</ItemTemplate>
<EditItemTemplate>
<asp:TextBox ID="txtFee" runat="server"
Text='<%# Bind("fee") %>'
CssClass="fee"
onkeyup="calculateFee(this)">
</asp:TextBox>
</EditItemTemplate>
</asp:TemplateField>



<asp:TemplateField HeaderText="GST">
<ItemTemplate>
<%# Eval("gst") %>
</ItemTemplate>
<EditItemTemplate>
<asp:TextBox ID="txtGST" runat="server"
Text='<%# Bind("gst") %>'
CssClass="gst">
</asp:TextBox>
</EditItemTemplate>
</asp:TemplateField>



<asp:TemplateField HeaderText="Total">
<ItemTemplate>
<%# Eval("annualFee") %>
</ItemTemplate>
<EditItemTemplate>
<asp:TextBox ID="txtTotal" runat="server"
Text='<%# Bind("annualFee") %>'
CssClass="total">
</asp:TextBox>
</EditItemTemplate>
</asp:TemplateField>


<asp:TemplateField HeaderText="Penalty 1">
<ItemTemplate>
<%# Eval("penalty_1") %>
</ItemTemplate>
<EditItemTemplate>
<asp:TextBox ID="txtPenalty1" runat="server"
Text='<%# Bind("penalty_1") %>'>
</asp:TextBox>
</EditItemTemplate>
</asp:TemplateField>



<asp:TemplateField HeaderText="Penalty 2">
<ItemTemplate>
<%# Eval("penalty_2") %>
</ItemTemplate>
<EditItemTemplate>
<asp:TextBox ID="txtPenalty2" runat="server"
Text='<%# Bind("penalty_2") %>'>
</asp:TextBox>
</EditItemTemplate>
</asp:TemplateField>



<asp:TemplateField HeaderText="Remark">
<ItemTemplate>
<%# Eval("remark_1") %>
</ItemTemplate>
<EditItemTemplate>
<asp:TextBox ID="txtRemark1" runat="server"
Text='<%# Bind("remark_1") %>' Width="200px">
</asp:TextBox>
</EditItemTemplate>
</asp:TemplateField>


<asp:CommandField ShowEditButton="true"/>

</Columns>

</asp:GridView>

</asp:Panel>

<!-- ================= SINGLE INSERT ================= -->
<asp:Panel ID="pnlSingle" runat="server" Visible="false">

<h3>Single Insert</h3>

<table>
<tr>
    <th>Institute Code</th>
    <th>Fee</th>
    <th>GST</th>
    <th>Total</th>
    <th>Penalty 1</th>
    <th>Penalty 2</th>
    <th>Remark 1</th>
    <th>Remark 2</th>
</tr>
<tr>
    <td><asp:TextBox ID="txtInsCode" runat="server"></asp:TextBox></td>
    <td><asp:TextBox ID="txtFee" runat="server" oninput="calculateGST()"></asp:TextBox></td>
    <td><asp:TextBox ID="txtGst" runat="server"></asp:TextBox></td>
    <td><asp:TextBox ID="txtTotalFee" runat="server"></asp:TextBox></td>
    <td><asp:TextBox ID="txtPenalty1" runat="server"></asp:TextBox></td>
    <td><asp:TextBox ID="txtPenalty2" runat="server"></asp:TextBox></td>
    <td><asp:TextBox ID="txtRemark1" runat="server"></asp:TextBox></td>
    <td><asp:TextBox ID="txtRemark2" runat="server"></asp:TextBox></td>
</tr>
<tr>
    <td colspan="8">
<asp:Button ID="btnSaveSingle" 
    runat="server"
    Text="Save"
    OnClick="btnSaveSingle_Click"
    OnClientClick="return validateSingleInsert();" />
    </td>
</tr>
<tr>
    <td colspan="8">
        <asp:Label ID="lblSingleMessage" runat="server"></asp:Label>
    </td>
</tr>
</table>

</asp:Panel>

<!-- ================= SINGLE UPDATE ================= -->
<asp:Panel ID="pnlSingleUpdate" runat="server" Visible="false">

<h3>Single Update</h3>

<table>
<tr>
    <td style="width:200px;">Institute Code</td>
    <td>
     <asp:TextBox ID="txtSearchInstitute" runat="server" 
    onkeypress="if(event.keyCode==13) return validateSearch();"></asp:TextBox></td>
    <td>
        <asp:Button ID="btnSearch" runat="server"
            Text="Search"
            OnClick="btnSearch_Click" 
            OnClientClick="return validateSearch();"/>
    </td>
</tr>
<tr>
    <td colspan="3">
        <asp:Label ID="lblSearchMessage" runat="server"></asp:Label>
    </td>
</tr>
</table>

<br />

<asp:GridView ID="gvSingleUpdate"
    runat="server"
    AutoGenerateColumns="false"
    DataKeyNames="applicationNo"
    OnRowEditing="gvSingleUpdate_RowEditing"
    OnRowCancelingEdit="gvSingleUpdate_RowCancelingEdit"
    OnRowUpdating="gvSingleUpdate_RowUpdating">

    <Columns>

        <asp:BoundField DataField="applicationNo" HeaderText="App No" ReadOnly="true" />
        <asp:BoundField DataField="instituteCode" HeaderText="Institute" ReadOnly="true" />

        <asp:TemplateField HeaderText="Fee">
            <ItemTemplate><%# Eval("fee") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditFee" runat="server"
                    Text='<%# Bind("fee") %>'
                    AutoPostBack="true"
                    OnTextChanged="txtEditFee_TextChanged">
                </asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="GST">
            <ItemTemplate><%# Eval("gst") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditGst" runat="server"
                    Text='<%# Bind("gst") %>' ReadOnly="true"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Total">
            <ItemTemplate><%# Eval("annualFee") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditTotalFee" runat="server"
                    Text='<%# Bind("annualFee") %>' ReadOnly="true"></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Penalty 1">
            <ItemTemplate><%# Eval("penalty_1") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditPenalty1" runat="server"
                    Text='<%# Bind("penalty_1") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Penalty 2">
            <ItemTemplate><%# Eval("penalty_2") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditPenalty2" runat="server"
                    Text='<%# Bind("penalty_2") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:TemplateField HeaderText="Remark">
            <ItemTemplate><%# Eval("remark") %></ItemTemplate>
            <EditItemTemplate>
                <asp:TextBox ID="txtEditRemark" runat="server"
                    Text='<%# Bind("remark") %>'></asp:TextBox>
            </EditItemTemplate>
        </asp:TemplateField>

        <asp:CommandField ShowEditButton="true" />

    </Columns>

</asp:GridView>
</asp:Panel>

</div>

<script>
    function calculateFee(txt) {

        var row = txt.closest("tr");

        var fee = parseFloat(row.querySelector(".fee").value) || 0;

        var gst = fee * 0.18;

        row.querySelector(".gst").value = gst.toFixed(0);

        row.querySelector(".total").value = (fee + gst).toFixed(0);
    }


function calculateGST() {
    var feeBox = document.getElementById('<%= txtFee.ClientID %>');
    var gstBox = document.getElementById('<%= txtGst.ClientID %>');
    var totalBox = document.getElementById('<%= txtTotalFee.ClientID %>');

        var fee = parseFloat(feeBox.value);

        if (!isNaN(fee)) {
            var gst = fee * 0.18;
            var total = fee + gst;
            gstBox.value = parseFloat(gst.toFixed(2));
            totalBox.value = parseFloat(total.toFixed(2));
        } else {
            gstBox.value = "";
            totalBox.value = "";
        }
    }

    function validateSingleInsert() {

        
        if (insCode === "") {
            document.getElementById('<%= lblSingleMessage.ClientID %>').innerHTML = "<div class='message-error'>Institute Code is required.</div>";
           /* alert("Institute Code is required.");*/
            return false;
        }

        
        if (fee === "") {
            document.getElementById('<%= lblSingleMessage.ClientID %>').innerHTML = "<div class='message-error'>Fee is required.</div>";
           /* alert("Fee is required.");*/
            return false;
        }

        
        if (isNaN(fee)) {
            document.getElementById('<%= lblSingleMessage.ClientID %>').innerHTML = "<div class='message-error'>Fee must be a valid number.</div>";
           /* alert("Fee must be a valid number.");*/
            return false;
        }

        
        if (penalty1 !== "" && isNaN(penalty1)) {
            document.getElementById('<%= lblSingleMessage.ClientID %>').innerHTML = "<div class='message-error'>Penalty 1 must be numeric.</div>";
            /*alert("Penalty 1 must be numeric.");*/
            return false;
        }

        
        if (penalty2 !== "" && isNaN(penalty2)) {
            document.getElementById('<%= lblSingleMessage.ClientID %>').innerHTML = "<div class='message-error'>Penalty 2 must be numeric.</div>";
            /*alert("Penalty 2 must be numeric.");*/
            return false;
        }

        if (insCode === "") {
            document.getElementById('<%= lblSingleMessage.ClientID %>').innerHTML =
                "<div class='message-error'>Institute Code is required.</div>";
            return false;
        }

        return true; 
    }

    // search validation
    function validateSearch() {

    var searchBox = document.getElementById('<%= txtSearchInstitute.ClientID %>');
    var messageLabel = document.getElementById('<%= lblSearchMessage.ClientID %>');

    var value = searchBox.value.trim();

    if (value === "") {
        messageLabel.innerHTML =
            "<div class='message-error'>Institute Code is required.</div>";
        return false; // STOP postback
    }
equired.</div>";
    messageLabel.innerHTML = ""; 
    return true; 
}


</script>

</form>
</body>
</html>