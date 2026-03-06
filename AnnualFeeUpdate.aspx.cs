using ExcelDataReader;
using System;                        // Provides basic types and base classes like Exception
using System.Configuration;          // Allows reading from web.config (like connection strings)
using System.Data;                   // Provides DataTable, DataSet, DataRow, etc.
using System.Data.SqlClient;         // Provides classes to work with SQL Server (SqlConnection, SqlCommand)
using System.Data.SqlTypes;
using System.IO;                     // Provides file input/output handling
using System.Web.UI;                 // Provides base classes for ASP.NET WebForms pages
using System.Web.UI.WebControls;


// Define namespace for our page and classes
namespace AnnualFeeUpdate
{
    // Partial class for the ASP.NET page, inherits from System.Web.UI.Page
    public partial class AnnualFeeUpdate : Page
    {
        // Event triggered when the page loads
        protected void Page_Load(object sender, EventArgs e)
        {
                if (!IsPostBack)
    {

    }
            
        }


        // ================= grid view editing  =================
        protected void gvSingleUpdate_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvSingleUpdate.EditIndex = e.NewEditIndex;
            BindGrid();
        }

        protected void gvSingleUpdate_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvSingleUpdate.EditIndex = -1;
            BindGrid();
        }

        protected void gvSingleUpdate_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvSingleUpdate.Rows[e.RowIndex];
            string appNo = gvSingleUpdate.DataKeys[e.RowIndex].Value.ToString();

            // Get Institute Code from the row (assumes it's in a BoundField)
            string instituteCode = row.Cells[1].Text; // Adjust index if your GridView column order changes

            // Parse Fee safely
            decimal fee = 0;
            decimal.TryParse(((TextBox)row.FindControl("txtEditFee")).Text, out fee);
            decimal gst = Math.Round(fee * 0.18m, 0);
            decimal totalFee = fee + gst;

            // Parse Penalties safely
            decimal penalty1 = 0;
            decimal penalty2 = 0;

            TextBox txtP1 = row.FindControl("txtEditPenalty1") as TextBox;
            if (txtP1 != null)
            {
                decimal.TryParse(txtP1.Text, out penalty1);
            }

            TextBox txtP2 = row.FindControl("txtEditPenalty2") as TextBox;
            if (txtP2 != null)
            {
                decimal.TryParse(txtP2.Text, out penalty2);
            }
            string remark = ((TextBox)row.FindControl("txtEditRemark"))?.Text;

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_UpdateAnnualFee", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add all required parameters
                    cmd.Parameters.AddWithValue("@ApplicationNo", appNo);
                    cmd.Parameters.AddWithValue("@InstituteCode", instituteCode);
                    cmd.Parameters.Add("@Fee", SqlDbType.Decimal).Value = fee;
                    cmd.Parameters.AddWithValue("@GST", gst);
                    cmd.Parameters.AddWithValue("@AnnualFee", totalFee);
                    cmd.Parameters.AddWithValue("@Penalty1", penalty1);
                    cmd.Parameters.AddWithValue("@Penalty2", penalty2);
                    cmd.Parameters.AddWithValue("@Remark", remark);
                    cmd.Parameters.AddWithValue("@IpAddress", Request.UserHostAddress);
                    cmd.Parameters.AddWithValue("@UpdatedBy", "ADMIN");

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            gvSingleUpdate.EditIndex = -1;
            BindGrid();

            lblSearchMessage.Text = "Record updated successfully!";
            lblSearchMessage.ForeColor = System.Drawing.Color.Green;
        }

        // server side calculation
        protected void txtEditFee_TextChanged(object sender, EventArgs e)
        {
            TextBox txtFee = (TextBox)sender;
            GridViewRow row = (GridViewRow)txtFee.NamingContainer;

            decimal fee;
            if (decimal.TryParse(txtFee.Text, out fee))
            {
                decimal gst = fee * 0.18m;
                decimal total = fee + gst;

                ((TextBox)row.FindControl("txtEditGst")).Text = gst.ToString("0.##");
                ((TextBox)row.FindControl("txtEditTotalFee")).Text = total.ToString("0.##");
            }
        }

        // Logs previous data to a log table
        private void LogPreviousData(string applicationNo)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("AnnualFeeDtLs_Log", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@ApplicationNo", applicationNo);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }
        // ================= IP ADDRESS  =================
        private string GetIPAddress()
        {
            string ip = Request.ServerVariables["HTTP_X_FORWARDED_FOR"];

            if (string.IsNullOrEmpty(ip))
                ip = Request.ServerVariables["REMOTE_ADDR"];

            return ip;
        }

        private object ParseDecimal(object value)
        {
            if (value == null)
                return 0;

            string str = value.ToString().Trim();

            if (string.IsNullOrEmpty(str) ||
                str.ToLower() == "null" ||
                str.ToLower() == "nil" ||
                str.ToLower() == "nill" ||
                str == "—")
                return 0;

            decimal result;
            return decimal.TryParse(str, out result) ? result : 0;
        }

     
        protected void ddlOption_SelectedIndexChanged(object sender, EventArgs e)
        {
           
            pnlBulk.Visible = ddlOption.SelectedValue == "Bulk";   
            pnlSingle.Visible = ddlOption.SelectedValue == "Single"; 
            pnlSingleUpdate.Visible = ddlOption.SelectedValue == "singleUpdate";   
        }



        // ================= SINGLE INSERT =================

        protected void btnSaveSingle_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtInsCode.Text))
                {
                    lblSingleMessage.Text = "Institute Code is required.";
                    lblSingleMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                if (!decimal.TryParse(txtFee.Text, out decimal fee))
                {
                    lblSingleMessage.Text = "Invalid Fee amount";
                    return;
                }

                DataTable dt = CreateFeeDataTableStructure();
                DataRow row = dt.NewRow();

               
                row["instituteCode"] = txtInsCode.Text.Trim();
                row["year"] = 2026;
                row["fee"] = fee;
                row["gst"] = ParseDecimal(txtGst.Text);
                row["annualFee"] = ParseDecimal(txtTotalFee.Text);
                row["paidStatus"] = "N"; // optional
                row["remark"] = DBNull.Value;
                row["initialFee"] = fee;
                row["penalty_1"] = ParseDecimal(txtPenalty1.Text);
                row["penalty_2"] = ParseDecimal(txtPenalty2.Text);
                row["penalty_3"] = DBNull.Value;
                row["penalty_4"] = DBNull.Value;
                row["remark_1"] = txtRemark1.Text.Trim();
                row["remark_2"] = txtRemark2.Text.Trim();
                row["remark_3"] = DBNull.Value;
                row["remark_4"] = DBNull.Value;
                row["ipAddress"] = GetIPAddress();

                dt.Rows.Add(row);

                SaveToDatabase(dt);

                // Move staging to main table (if your SP only inserts TVP)
                ProcessAnnualFeeUpload();

                lblSingleMessage.Text = "Single Record Inserted Successfully!";
                lblSingleMessage.ForeColor = System.Drawing.Color.Green;
            }
            catch (SqlException ex)
            {
                lblSingleMessage.Text = "DB Error: " + ex.Message;
                lblSingleMessage.ForeColor = System.Drawing.Color.Red;
            }
        }

        // ================= BULK UPLOAD =================

        protected void btnUpload_Click(object sender, EventArgs e)
        {
            
            if (!fileUpload.HasFile)
            {
                lblBulkMessage.Text = "Please select a file.";
                lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

           
            string extension = Path.GetExtension(fileUpload.FileName).ToLower();

            // Only allow Excel or CSV files
            if (extension != ".xls" && extension != ".xlsx" && extension != ".csv")
            {
                lblBulkMessage.Text = "Only .xls, .xlsx or .csv files are allowed.";
                lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                // Needed for older Excel/CSV file encoding
                System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

                DataTable dtExcel; // Will hold Excel/CSV data

                // Open uploaded file as a stream
                using (var stream = fileUpload.FileContent)
                {
                    IExcelDataReader reader;

                    // Use CSV reader for .csv files
                    if (extension == ".csv")
                    {
                        reader = ExcelReaderFactory.CreateCsvReader(stream);
                    }
                    else
                    {
                        // Use Excel reader for .xls or .xlsx files
                        reader = ExcelReaderFactory.CreateReader(stream);
                    }

                    // Convert Excel/CSV content to DataSet
                    var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                    {
                        ConfigureDataTable = (_) => new ExcelDataTableConfiguration()
                        {
                            UseHeaderRow = true // Treat first row as column names
                        }
                    });

                    // Check if Excel contains any tables
                    if (result.Tables.Count == 0)
                    {
                        lblBulkMessage.Text = "File is empty.";
                        lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    // Get first sheet/table from Excel/CSV
                    dtExcel = result.Tables[0];
                }

                if (!dtExcel.Columns.Contains("InstituteCode"))
                {
                    lblBulkMessage.Text = "Invalid file format. 'InstituteCode' column missing.";
                    lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }

                if (!dtExcel.Columns.Contains("InstituteCode") || !dtExcel.Columns.Contains("Fee"))
                {
                    lblBulkMessage.Text = "Invalid Excel format.";
                    return;
                } 

                DataTable dt = CreateFeeDataTableStructure();
                foreach (DataRow excelRow in dtExcel.Rows)
                {
                    // Skip empty rows
                    if (string.IsNullOrWhiteSpace(excelRow["InstituteCode"]?.ToString()))
                        continue;

                    DataRow row = dt.NewRow();
                    row["instituteCode"] = excelRow["InstituteCode"]?.ToString().Trim();
                    row["year"] = 2026;
                    row["fee"] = ParseDecimal(excelRow["Fee"]);
                    row["gst"] = ParseDecimal(excelRow["GST"]);
                    row["annualFee"] = ParseDecimal(excelRow["totalFee"]);
                    row["paidStatus"] = "";    // Blank initially
                    row["remark"] = "";        // Blank initially
                    row["initialFee"] = ParseDecimal(excelRow["Fee"]);
                    row["penalty_1"] = ParseDecimal(excelRow["Penalty1"]);
                    row["penalty_2"] = ParseDecimal(excelRow["Penalty2"]);
                    row["penalty_3"] = ParseDecimal(excelRow["Penalty3"]);
                    row["penalty_4"] = ParseDecimal(excelRow["Penalty4"]);
                    row["remark_1"] = excelRow["Remark1"]?.ToString();
                    row["remark_2"] = excelRow["Remark2"]?.ToString();
                    row["remark_3"] = excelRow["Remark3"]?.ToString();
                    row["remark_4"] = excelRow["Remark4"]?.ToString();
                    row["ipAddress"] = GetIPAddress();      //checked

                    dt.Rows.Add(row);
                }


                // No valid records found
                if (dt.Rows.Count == 0)
                {
                    lblBulkMessage.Text = "No valid records found.";
                    lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                    return;
                }



                SaveToStaging(dt);
                ProcessAnnualFeeUpload();
                LoadDuplicateData();

                // show success only if no duplicates
                if (gvDuplicateInstitute.Rows.Count == 0)
                {
                    lblBulkMessage.Text = "Bulk Upload Successful!";
                    lblBulkMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627 || ex.Number == 2601)
                {
                    lblBulkMessage.Text = "Some records already exist and were not inserted.";
                    lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    lblBulkMessage.Text = "Database Error: " + ex.Message;
                    lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                }
            }
        }
        // =================  =================
        private void SaveToStaging(DataTable dt)
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                con.Open();

                // ⭐ CLEAR TEMP TABLE BEFORE NEW UPLOAD
                SqlCommand clearCmd = new SqlCommand("TRUNCATE TABLE AnnualFeeUploadTemp", con);
                clearCmd.ExecuteNonQuery();

                foreach (DataRow row in dt.Rows)
                {
                    using (SqlCommand cmd = new SqlCommand("SP_InsertUploadTemp", con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        cmd.Parameters.AddWithValue("@applicationNo", "");
                        cmd.Parameters.AddWithValue("@instituteCode", row["instituteCode"]);
                        cmd.Parameters.AddWithValue("@fee", row["fee"]);
                        cmd.Parameters.AddWithValue("@gst", row["gst"]);
                        cmd.Parameters.AddWithValue("@annualFee", row["annualFee"]);
                        cmd.Parameters.AddWithValue("@penalty1", row["penalty_1"]);
                        cmd.Parameters.AddWithValue("@penalty2", row["penalty_2"]);
                        cmd.Parameters.AddWithValue("@remark1", row["remark_1"]);
                        cmd.Parameters.AddWithValue("@createdBy", "ADMIN");
                        cmd.Parameters.AddWithValue("@ipAddress", GetIPAddress());

                        cmd.ExecuteNonQuery();
                    }
                }
            }
        }

        private void ProcessUploadedData()
        {
            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_ProcessAnnualFeeUpload", con);
                cmd.CommandType = CommandType.StoredProcedure;

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private void ProcessAnnualFeeUpload()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("SP_ProcessAnnualFeeUpload", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dtDuplicates = new DataTable();

                    da.Fill(dtDuplicates);

                    // Bind duplicates to GridView
                    if (dtDuplicates.Rows.Count > 0)
                    {
                        gvDuplicateInstitute.DataSource = dtDuplicates;
                        gvDuplicateInstitute.DataBind();
                        gvDuplicateInstitute.Visible = true;

                        lblBulkMessage.Text = dtDuplicates.Rows.Count + " Duplicate Records Found!";
                        lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                    }
                    else
                    {
                        gvDuplicateInstitute.DataSource = null;
                        gvDuplicateInstitute.DataBind();
                        gvDuplicateInstitute.Visible = false;

                        lblBulkMessage.Text = "Bulk Upload Successful!";
                        lblBulkMessage.ForeColor = System.Drawing.Color.Green;
                    }
                }
            }
        }


        private void LoadDuplicateData()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_GetDuplicateAnnualFee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();
                da.Fill(dt);




                if (dt.Rows.Count > 0)
                {
                    gvDuplicateInstitute.Visible = true;
                    gvDuplicateInstitute.DataSource = dt;
                    gvDuplicateInstitute.DataBind();

                    lblBulkMessage.Text = dt.Rows.Count + " Duplicate Records Found.";
                    lblBulkMessage.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    gvDuplicateInstitute.Visible = false;
                    gvDuplicateInstitute.DataSource = null;
                    gvDuplicateInstitute.DataBind();

                    lblBulkMessage.Text = "No Duplicate Records Found.";
                    lblBulkMessage.ForeColor = System.Drawing.Color.Green;
                }
            }
        }


        protected void gvDuplicateInstitute_RowEditing(object sender, GridViewEditEventArgs e)
        {
            gvDuplicateInstitute.EditIndex = e.NewEditIndex;
            LoadDuplicateData(); // Reload data to show edit controls
        }

        protected void gvDuplicateInstitute_RowCancelingEdit(object sender, GridViewCancelEditEventArgs e)
        {
            gvDuplicateInstitute.EditIndex = -1;
            LoadDuplicateData(); // Reload data to hide edit controls
        }

        protected void gvDuplicateInstitute_RowUpdating(object sender, GridViewUpdateEventArgs e)
        {
            GridViewRow row = gvDuplicateInstitute.Rows[e.RowIndex];

            // Get values from the grid (Staging Table IDs)
            string applicationNo = gvDuplicateInstitute.DataKeys[e.RowIndex].Value.ToString();
            string instituteCode = row.Cells[1].Text; // Assuming InstituteCode is in 2nd column (index 1)

            // Get values from TextBoxes in the Edit Row
            TextBox txtFee = (TextBox)row.FindControl("txtFee");
            TextBox txtGST = (TextBox)row.FindControl("txtGST");
            TextBox txtTotal = (TextBox)row.FindControl("txtTotal");
            TextBox txtPenalty1 = (TextBox)row.FindControl("txtPenalty1");
            TextBox txtPenalty2 = (TextBox)row.FindControl("txtPenalty2");
            TextBox txtRemark1 = (TextBox)row.FindControl("txtRemark1");

            // Parse values safely
            decimal fee = 0;
            decimal.TryParse(txtFee.Text, out fee);

            decimal gst = 0;
            decimal.TryParse(txtGST.Text, out gst);

            decimal annualFee = 0;
            decimal.TryParse(txtTotal.Text, out annualFee);

            decimal penalty1 = 0;
            decimal.TryParse(txtPenalty1.Text, out penalty1);

            decimal penalty2 = 0;
            decimal.TryParse(txtPenalty2.Text, out penalty2);

            string remark = txtRemark1?.Text ?? "";

            using (SqlConnection con = new SqlConnection(ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                SqlCommand cmd = new SqlCommand("SP_UpdateDuplicateAnnualFee", con);
                cmd.CommandType = CommandType.StoredProcedure;

                // Pass parameters exactly as defined in SP
                cmd.Parameters.AddWithValue("@applicationNo", applicationNo);
                cmd.Parameters.AddWithValue("@instituteCode", instituteCode);
                cmd.Parameters.AddWithValue("@fee", fee.ToString());
                cmd.Parameters.AddWithValue("@gst", gst.ToString());
                cmd.Parameters.AddWithValue("@annualFee", annualFee.ToString());
                cmd.Parameters.AddWithValue("@penalty1", penalty1.ToString());
                cmd.Parameters.AddWithValue("@penalty2", penalty2.ToString());
                cmd.Parameters.AddWithValue("@remark1", remark);
                cmd.Parameters.AddWithValue("@createdBy", "ADMIN");
                cmd.Parameters.AddWithValue("@ipAddress", Request.UserHostAddress);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();
            }

            gvDuplicateInstitute.EditIndex = -1;
            LoadDuplicateData(); // Refresh grid

            lblBulkMessage.Text = "Duplicate Record Updated Successfully!";
            lblBulkMessage.ForeColor = System.Drawing.Color.Green;
        }


        protected void gvDuplicateInstitute_RowDataBound(object sender, GridViewRowEventArgs e)
        {
            if (e.Row.RowType == DataControlRowType.DataRow)
            {
                string status = DataBinder.Eval(e.Row.DataItem, "rowStatus").ToString();

                if (status == "Inserted")
                {
                    e.Row.BackColor = System.Drawing.Color.LightGreen;
                }
            }
        }






        // ================= SEARCH & UPDATE =================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            lblSearchMessage.Text = "";
            lblSearchMessage.ForeColor = System.Drawing.Color.Red;

            if (string.IsNullOrWhiteSpace(txtSearchInstitute.Text))
            {
                lblSearchMessage.Text = "Please enter Institute Code.";
                return;
            }

            string instituteCode = txtSearchInstitute.Text.Trim();

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAnnualFeeByInstitute", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@InstituteCode", instituteCode);

                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    if (dt.Rows.Count > 0)
                    {
                        gvSingleUpdate.DataSource = dt;
                        gvSingleUpdate.DataBind();
                        gvSingleUpdate.Visible = true;

                        lblSearchMessage.Text = "Record Found Successfully.";
                        lblSearchMessage.ForeColor = System.Drawing.Color.Green;
                    }
                    else
                    {
                        gvSingleUpdate.Visible = false;
                        lblSearchMessage.Text = "Institute Code not found.";
                    }
                }
            }
        }
        // ================= COMMON METHODS =================

        // Creates a DataTable structure that matches SQL TVP (Table-Valued Parameter)
        private DataTable CreateFeeDataTableStructure()
        {
            DataTable dt = new DataTable();
           
            dt.Columns.Add("instituteCode", typeof(string));
            dt.Columns.Add("year", typeof(int));
            dt.Columns.Add("fee", typeof(decimal));
            dt.Columns.Add("gst", typeof(decimal));
            dt.Columns.Add("annualFee", typeof(decimal));
            dt.Columns.Add("paidStatus", typeof(string));
            dt.Columns.Add("remark", typeof(string));
            dt.Columns.Add("initialFee", typeof(decimal));
            dt.Columns.Add("penalty_1", typeof(decimal));
            dt.Columns.Add("penalty_2", typeof(decimal));
            dt.Columns.Add("penalty_3", typeof(decimal));
            dt.Columns.Add("penalty_4", typeof(decimal));
            dt.Columns.Add("remark_1", typeof(string));
            dt.Columns.Add("remark_2", typeof(string));
            dt.Columns.Add("remark_3", typeof(string));
            dt.Columns.Add("remark_4", typeof(string));
            dt.Columns.Add("ipAddress", typeof(string));

            return dt;
        }



        //binding data
        private void BindGrid()
        {
            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                using (SqlCommand cmd = new SqlCommand("sp_GetAnnualFeeByInstitute", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@InstituteCode",
                        txtSearchInstitute.Text.Trim());

                    con.Open();

                    using (SqlDataReader dr = cmd.ExecuteReader())
                    {
                        gvSingleUpdate.DataSource = dr;
                        gvSingleUpdate.DataBind();
                    }
                }
            }
        }

        // ================= BUTTON UPDATE CLICK =================


        // Saves the DataTable to SQL Server using TVP and stored procedure
        private void SaveToDatabase(DataTable dt)
        {

            using (SqlConnection con = new SqlConnection(
                ConfigurationManager.ConnectionStrings["AnnualFeeUpdate"].ConnectionString))
            {
                
                using (SqlCommand cmd = new SqlCommand("sp_InsertAnnualFeeOptimized", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    // Add TVP parameter
                    SqlParameter tvpParam = cmd.Parameters.Add("@FeeData", SqlDbType.Structured);
                    tvpParam.TypeName = "AnnualFeeTVP"; // SQL Server TVP type name
                    tvpParam.Value = dt;                 // Assign DataTable as TVP value

                    // Additional parameters
                    cmd.Parameters.AddWithValue("@CreatedBy", "ADMIN");

                    // Open connection and execute insert
                    con.Open();
                    cmd.ExecuteNonQuery();
                }
                
            }
        }
    }
}