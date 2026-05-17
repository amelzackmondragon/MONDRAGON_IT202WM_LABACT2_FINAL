using System;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using QRCoder;

namespace LostFoundQRSystem
{
    public partial class Form1 : Form
    {
        private string connectionString = "server=localhost;database=lostfounddb;uid=root;pwd=;";
        private MySqlConnection conn;

        public Form1()
        {
            InitializeComponent();
            conn = new MySqlConnection(connectionString);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ConnectToDatabase();
            LoadRecords();
            LoadDashboard();
            GenerateItemCode();
            cboStatus.Items.AddRange(new string[] { "Lost", "Found", "Claimed" });
            cboStatus.SelectedIndex = 0;
        }

        private void ConnectToDatabase()
        {
            try
            {
                conn = new MySqlConnection(connectionString);
                conn.Open();
                lblDbStatus.Text = "MySQL";
                lblDbStatus.ForeColor = Color.White;
                lblConnected.Text = "● Connected";
                lblConnected.ForeColor = Color.LimeGreen;
            }
            catch
            {
                lblDbStatus.Text = "Not Connected";
                lblDbStatus.ForeColor = Color.Red;
                lblConnected.Text = "● Disconnected";
                lblConnected.ForeColor = Color.OrangeRed;
            }
        }

        private bool IsConnected()
        {
            return conn != null && conn.State == System.Data.ConnectionState.Open;
        }

        private void GenerateItemCode()
        {
            string code = "LF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);
            txtItemCode.Text = code;
        }
        private void LoadRecords(string filter = "")
        {
            if (!IsConnected()) return;
            try
            {
                string query = "SELECT ItemID, ItemCode, ItemName, Description, LocationFound, DateReported, Status FROM LostItems";
                if (!string.IsNullOrEmpty(filter))
                    query += $" WHERE ItemName LIKE '%{filter}%' OR ItemCode LIKE '%{filter}%' OR Status LIKE '%{filter}%'";

                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvItems.DataSource = dt;
                StyleGrid();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load Error: " + ex.Message);
            }
        }

        private void StyleGrid()
        {
            dgvItems.RowHeadersVisible = false;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 235, 235);
            dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(128, 0, 0);
            dgvItems.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(128, 0, 0);
            dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }

        private void LoadDashboard()
        {
            if (!IsConnected()) return;
            try
            {
                lblLostCount.Text = GetCount("Lost");
                lblFoundCount.Text = GetCount("Found");
                lblClaimedCount.Text = GetCount("Claimed");
            }
            catch { }
        }

        private string GetCount(string status)
        {
            if (!IsConnected()) return "0";
            string query = $"SELECT COUNT(*) FROM LostItems WHERE Status='{status}'";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            object result = cmd.ExecuteScalar();
            return result != null ? result.ToString() : "0";
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsConnected()) { MessageBox.Show("Not connected to database."); return; }
            if (string.IsNullOrEmpty(txtItemName.Text)) { MessageBox.Show("Item Name is required."); return; }
            try
            {
                string qrData = txtItemCode.Text + "|" + txtItemName.Text + "|" + cboStatus.Text;
                string query = "INSERT INTO LostItems (ItemCode, ItemName, Description, LocationFound, DateReported, Status, QRCodeData) VALUES (@code,@name,@desc,@loc,@date,@status,@qr)";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@code", txtItemCode.Text);
                cmd.Parameters.AddWithValue("@name", txtItemName.Text);
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                cmd.Parameters.AddWithValue("@loc", txtLocation.Text);
                cmd.Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                cmd.Parameters.AddWithValue("@qr", qrData);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Added successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecords();
                LoadDashboard();
                ClearFields();
                GenerateItemCode();
            }
            catch (Exception ex) { MessageBox.Show("Add Error: " + ex.Message); }
        }
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!IsConnected()) { MessageBox.Show("Not connected to database"); return; }
            if (string.IsNullOrEmpty(txtItemCode.Text)) { MessageBox.Show("Select record first"); return; }
            try
            {
                string query = "UPDATE LostItems SET ItemName=@name, Description=@desc, LocationFound=@loc, DateReported=@date, Status=@status WHERE ItemCode=@code";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@name", txtItemName.Text);
                cmd.Parameters.AddWithValue("@desc", txtDescription.Text);
                cmd.Parameters.AddWithValue("@loc", txtLocation.Text);
                cmd.Parameters.AddWithValue("@date", dtpDate.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@status", cboStatus.Text);
                cmd.Parameters.AddWithValue("@code", txtItemCode.Text);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Updated successfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRecords();
                LoadDashboard();
            }
            catch (Exception ex) { MessageBox.Show("Update Error: " + ex.Message); }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!IsConnected()) { MessageBox.Show("Not connected to database"); return; }
            if (string.IsNullOrEmpty(txtItemCode.Text)) { MessageBox.Show("Select record first"); return; }
            if (MessageBox.Show("Delete this item?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    MySqlCommand cmd = new MySqlCommand("DELETE FROM LostItems WHERE ItemCode=@code", conn);
                    cmd.Parameters.AddWithValue("@code", txtItemCode.Text);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Item deleted", "Deleted", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadRecords();
                    LoadDashboard();
                    ClearFields();
                    GenerateItemCode();
                }
                catch (Exception ex) { MessageBox.Show("Delete Error: " + ex.Message); }
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            LoadRecords();
            LoadDashboard();
        }

        private void btnGenerateQR_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtItemCode.Text)) { MessageBox.Show("Item Code required"); return; }
            try
            {
                string data = txtItemCode.Text + " | " + txtItemName.Text + " | " + cboStatus.Text;
                QRCodeGenerator qrGenerator = new QRCodeGenerator();
                QRCodeData qrData = qrGenerator.CreateQrCode(data, QRCodeGenerator.ECCLevel.Q);
                QRCode qrCode = new QRCode(qrData);
                Bitmap qrBitmap = qrCode.GetGraphic(5);
                picQR.Image = qrBitmap;
                picQR.SizeMode = PictureBoxSizeMode.Zoom;
            }
            catch (Exception ex) { MessageBox.Show("QR Error: " + ex.Message); }
        }

        private void btnSaveQR_Click(object sender, EventArgs e)
        {
            if (picQR.Image == null) { MessageBox.Show("Generate QR code first"); return; }
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Image|*.png|JPEG Image|*.jpg";
                sfd.FileName = txtItemCode.Text + "_QR";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ImageFormat fmt = sfd.FilterIndex == 1 ? ImageFormat.Png : ImageFormat.Jpeg;
                    picQR.Image.Save(sfd.FileName, fmt);
                    MessageBox.Show("QR Code saved", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void btnSearchQR_Click(object sender, EventArgs e)
        {
            LoadRecords(txtQRSearch.Text);
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadRecords(txtSearch.Text);
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow row = dgvItems.Rows[e.RowIndex];
            txtItemCode.Text = row.Cells["ItemCode"].Value?.ToString() ?? "";
            txtItemName.Text = row.Cells["ItemName"].Value?.ToString() ?? "";
            txtDescription.Text = row.Cells["Description"].Value?.ToString() ?? "";
            txtLocation.Text = row.Cells["LocationFound"].Value?.ToString() ?? "";
            if (DateTime.TryParse(row.Cells["DateReported"].Value?.ToString(), out DateTime dt))
                dtpDate.Value = dt;
            cboStatus.Text = row.Cells["Status"].Value?.ToString() ?? "";
        }

        private void ClearFields()
        {
            txtItemName.Clear();
            txtDescription.Clear();
            txtLocation.Clear();
            dtpDate.Value = DateTime.Now;
            cboStatus.SelectedIndex = 0;
            picQR.Image = null;
        }
    }
}
