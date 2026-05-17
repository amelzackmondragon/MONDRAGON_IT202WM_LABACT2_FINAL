namespace LostFoundQRSystem
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            pnlHeader = new Panel();
            lblTitle = new Label();
            pnlDashboard = new Panel();
            lblDashTitle = new Label();
            pnlLost = new Panel();
            lblLostTitle = new Label();
            lblLostCount = new Label();
            pnlFound = new Panel();
            lblFoundTitle = new Label();
            lblFoundCount = new Label();
            pnlClaimed = new Panel();
            lblClaimedTitle = new Label();
            lblClaimedCount = new Label();
            pnlDB = new Panel();
            lblDbIcon = new Label();
            lblDbStatus = new Label();
            grpDetails = new GroupBox();
            lblItemCode = new Label();
            txtItemCode = new TextBox();
            lblReadOnly = new Label();
            lblItemName = new Label();
            txtItemName = new TextBox();
            lblDesc = new Label();
            txtDescription = new TextBox();
            lblLocation = new Label();
            txtLocation = new TextBox();
            lblDate = new Label();
            dtpDate = new DateTimePicker();
            lblStatus = new Label();
            cboStatus = new ComboBox();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            grpQR = new GroupBox();
            picQR = new PictureBox();
            btnGenerateQR = new Button();
            btnSaveQR = new Button();
            grpQRSearch = new GroupBox();
            txtQRSearch = new TextBox();
            btnSearchQR = new Button();
            grpGrid = new GroupBox();
            lblSearchLive = new Label();
            txtSearch = new TextBox();
            dgvItems = new DataGridView();
            pnlStatus = new Panel();
            lblConnected = new Label();
            pnlHeader.SuspendLayout();
            pnlDashboard.SuspendLayout();
            pnlLost.SuspendLayout();
            pnlFound.SuspendLayout();
            pnlClaimed.SuspendLayout();
            pnlDB.SuspendLayout();
            grpDetails.SuspendLayout();
            grpQR.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picQR).BeginInit();
            grpQRSearch.SuspendLayout();
            grpGrid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlStatus.SuspendLayout();
            SuspendLayout();
            // 
            // pnlHeader
            // 
            pnlHeader.BackColor = Color.FromArgb(128, 0, 0);
            pnlHeader.Controls.Add(lblTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(0, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(970, 45);
            pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(970, 45);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Smart Lost & Found QR Tracking System (WinForms + Database + QR Code Integration)";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDashboard
            // 
            pnlDashboard.BackColor = Color.FromArgb(245, 240, 240);
            pnlDashboard.Controls.Add(lblDashTitle);
            pnlDashboard.Controls.Add(pnlLost);
            pnlDashboard.Controls.Add(pnlFound);
            pnlDashboard.Controls.Add(pnlClaimed);
            pnlDashboard.Controls.Add(pnlDB);
            pnlDashboard.Location = new Point(8, 52);
            pnlDashboard.Name = "pnlDashboard";
            pnlDashboard.Size = new Size(954, 110);
            pnlDashboard.TabIndex = 1;
            // 
            // lblDashTitle
            // 
            lblDashTitle.AutoSize = true;
            lblDashTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblDashTitle.ForeColor = Color.FromArgb(80, 0, 0);
            lblDashTitle.Location = new Point(3, 3);
            lblDashTitle.Name = "lblDashTitle";
            lblDashTitle.Size = new Size(122, 15);
            lblDashTitle.TabIndex = 0;
            lblDashTitle.Text = "Dashboard Summary";
            // 
            // pnlLost
            // 
            pnlLost.BackColor = Color.FromArgb(192, 57, 43);
            pnlLost.Controls.Add(lblLostTitle);
            pnlLost.Controls.Add(lblLostCount);
            pnlLost.Location = new Point(3, 22);
            pnlLost.Name = "pnlLost";
            pnlLost.Size = new Size(220, 80);
            pnlLost.TabIndex = 1;
            // 
            // lblLostTitle
            // 
            lblLostTitle.Dock = DockStyle.Top;
            lblLostTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblLostTitle.ForeColor = Color.White;
            lblLostTitle.Location = new Point(0, 0);
            lblLostTitle.Name = "lblLostTitle";
            lblLostTitle.Size = new Size(220, 28);
            lblLostTitle.TabIndex = 0;
            lblLostTitle.Text = "Total Lost Items";
            lblLostTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblLostCount
            // 
            lblLostCount.Dock = DockStyle.Fill;
            lblLostCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblLostCount.ForeColor = Color.White;
            lblLostCount.Location = new Point(0, 0);
            lblLostCount.Name = "lblLostCount";
            lblLostCount.Size = new Size(220, 80);
            lblLostCount.TabIndex = 1;
            lblLostCount.Text = "0";
            lblLostCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlFound
            // 
            pnlFound.BackColor = Color.FromArgb(211, 84, 0);
            pnlFound.Controls.Add(lblFoundTitle);
            pnlFound.Controls.Add(lblFoundCount);
            pnlFound.Location = new Point(233, 22);
            pnlFound.Name = "pnlFound";
            pnlFound.Size = new Size(220, 80);
            pnlFound.TabIndex = 2;
            // 
            // lblFoundTitle
            // 
            lblFoundTitle.Dock = DockStyle.Top;
            lblFoundTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblFoundTitle.ForeColor = Color.White;
            lblFoundTitle.Location = new Point(0, 0);
            lblFoundTitle.Name = "lblFoundTitle";
            lblFoundTitle.Size = new Size(220, 28);
            lblFoundTitle.TabIndex = 0;
            lblFoundTitle.Text = "Total Found Items";
            lblFoundTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblFoundCount
            // 
            lblFoundCount.Dock = DockStyle.Fill;
            lblFoundCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblFoundCount.ForeColor = Color.White;
            lblFoundCount.Location = new Point(0, 0);
            lblFoundCount.Name = "lblFoundCount";
            lblFoundCount.Size = new Size(220, 80);
            lblFoundCount.TabIndex = 1;
            lblFoundCount.Text = "0";
            lblFoundCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlClaimed
            // 
            pnlClaimed.BackColor = Color.FromArgb(39, 174, 96);
            pnlClaimed.Controls.Add(lblClaimedTitle);
            pnlClaimed.Controls.Add(lblClaimedCount);
            pnlClaimed.Location = new Point(463, 22);
            pnlClaimed.Name = "pnlClaimed";
            pnlClaimed.Size = new Size(220, 80);
            pnlClaimed.TabIndex = 3;
            // 
            // lblClaimedTitle
            // 
            lblClaimedTitle.Dock = DockStyle.Top;
            lblClaimedTitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblClaimedTitle.ForeColor = Color.White;
            lblClaimedTitle.Location = new Point(0, 0);
            lblClaimedTitle.Name = "lblClaimedTitle";
            lblClaimedTitle.Size = new Size(220, 28);
            lblClaimedTitle.TabIndex = 0;
            lblClaimedTitle.Text = "Total Claimed Items";
            lblClaimedTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblClaimedCount
            // 
            lblClaimedCount.Dock = DockStyle.Fill;
            lblClaimedCount.Font = new Font("Segoe UI", 22F, FontStyle.Bold, GraphicsUnit.Point);
            lblClaimedCount.ForeColor = Color.White;
            lblClaimedCount.Location = new Point(0, 0);
            lblClaimedCount.Name = "lblClaimedCount";
            lblClaimedCount.Size = new Size(220, 80);
            lblClaimedCount.TabIndex = 1;
            lblClaimedCount.Text = "0";
            lblClaimedCount.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // pnlDB
            // 
            pnlDB.BackColor = Color.FromArgb(41, 128, 185);
            pnlDB.Controls.Add(lblDbIcon);
            pnlDB.Controls.Add(lblDbStatus);
            pnlDB.Location = new Point(693, 22);
            pnlDB.Name = "pnlDB";
            pnlDB.Size = new Size(258, 80);
            pnlDB.TabIndex = 4;
            // 
            // lblDbIcon
            // 
            lblDbIcon.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            lblDbIcon.ForeColor = Color.White;
            lblDbIcon.Location = new Point(5, 5);
            lblDbIcon.Name = "lblDbIcon";
            lblDbIcon.Size = new Size(248, 20);
            lblDbIcon.TabIndex = 0;
            lblDbIcon.Text = "Database Connected";
            lblDbIcon.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblDbStatus
            // 
            lblDbStatus.Font = new Font("Segoe UI", 13F, FontStyle.Bold, GraphicsUnit.Point);
            lblDbStatus.ForeColor = Color.White;
            lblDbStatus.Location = new Point(5, 28);
            lblDbStatus.Name = "lblDbStatus";
            lblDbStatus.Size = new Size(248, 45);
            lblDbStatus.TabIndex = 1;
            lblDbStatus.Text = "MySQL";
            lblDbStatus.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // grpDetails
            // 
            grpDetails.BackColor = Color.White;
            grpDetails.Controls.Add(lblItemCode);
            grpDetails.Controls.Add(txtItemCode);
            grpDetails.Controls.Add(lblReadOnly);
            grpDetails.Controls.Add(lblItemName);
            grpDetails.Controls.Add(txtItemName);
            grpDetails.Controls.Add(lblDesc);
            grpDetails.Controls.Add(txtDescription);
            grpDetails.Controls.Add(lblLocation);
            grpDetails.Controls.Add(txtLocation);
            grpDetails.Controls.Add(lblDate);
            grpDetails.Controls.Add(dtpDate);
            grpDetails.Controls.Add(lblStatus);
            grpDetails.Controls.Add(cboStatus);
            grpDetails.Controls.Add(btnAdd);
            grpDetails.Controls.Add(btnUpdate);
            grpDetails.Controls.Add(btnDelete);
            grpDetails.Controls.Add(btnLoad);
            grpDetails.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            grpDetails.ForeColor = Color.FromArgb(128, 0, 0);
            grpDetails.Location = new Point(8, 170);
            grpDetails.Name = "grpDetails";
            grpDetails.Size = new Size(520, 280);
            grpDetails.TabIndex = 2;
            grpDetails.TabStop = false;
            grpDetails.Text = "Item Details & CRUD";
            // 
            // lblItemCode
            // 
            lblItemCode.AutoSize = true;
            lblItemCode.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblItemCode.ForeColor = Color.Black;
            lblItemCode.Location = new Point(10, 28);
            lblItemCode.Name = "lblItemCode";
            lblItemCode.Size = new Size(62, 15);
            lblItemCode.TabIndex = 0;
            lblItemCode.Text = "Item Code";
            // 
            // txtItemCode
            // 
            txtItemCode.BackColor = Color.FromArgb(245, 240, 240);
            txtItemCode.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtItemCode.Location = new Point(130, 25);
            txtItemCode.Name = "txtItemCode";
            txtItemCode.ReadOnly = true;
            txtItemCode.Size = new Size(180, 23);
            txtItemCode.TabIndex = 0;
            // 
            // lblReadOnly
            // 
            lblReadOnly.AutoSize = true;
            lblReadOnly.Font = new Font("Segoe UI", 8F, FontStyle.Regular, GraphicsUnit.Point);
            lblReadOnly.ForeColor = Color.Gray;
            lblReadOnly.Location = new Point(316, 28);
            lblReadOnly.Name = "lblReadOnly";
            lblReadOnly.Size = new Size(65, 13);
            lblReadOnly.TabIndex = 1;
            lblReadOnly.Text = "(Read-only)";
            // 
            // lblItemName
            // 
            lblItemName.AutoSize = true;
            lblItemName.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblItemName.ForeColor = Color.Black;
            lblItemName.Location = new Point(10, 58);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new Size(66, 15);
            lblItemName.TabIndex = 2;
            lblItemName.Text = "Item Name";
            // 
            // txtItemName
            // 
            txtItemName.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtItemName.Location = new Point(130, 55);
            txtItemName.Name = "txtItemName";
            txtItemName.Size = new Size(370, 23);
            txtItemName.TabIndex = 1;
            // 
            // lblDesc
            // 
            lblDesc.AutoSize = true;
            lblDesc.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDesc.ForeColor = Color.Black;
            lblDesc.Location = new Point(10, 88);
            lblDesc.Name = "lblDesc";
            lblDesc.Size = new Size(67, 15);
            lblDesc.TabIndex = 3;
            lblDesc.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtDescription.Location = new Point(130, 85);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.ScrollBars = ScrollBars.Vertical;
            txtDescription.Size = new Size(370, 55);
            txtDescription.TabIndex = 2;
            // 
            // lblLocation
            // 
            lblLocation.AutoSize = true;
            lblLocation.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblLocation.ForeColor = Color.Black;
            lblLocation.Location = new Point(10, 150);
            lblLocation.Name = "lblLocation";
            lblLocation.Size = new Size(90, 15);
            lblLocation.TabIndex = 4;
            lblLocation.Text = "Location Found";
            // 
            // txtLocation
            // 
            txtLocation.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtLocation.Location = new Point(130, 147);
            txtLocation.Name = "txtLocation";
            txtLocation.Size = new Size(370, 23);
            txtLocation.TabIndex = 3;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblDate.ForeColor = Color.Black;
            lblDate.Location = new Point(10, 180);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(82, 15);
            lblDate.TabIndex = 5;
            lblDate.Text = "Date Reported";
            // 
            // dtpDate
            // 
            dtpDate.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            dtpDate.Location = new Point(130, 177);
            dtpDate.Name = "dtpDate";
            dtpDate.Size = new Size(250, 23);
            dtpDate.TabIndex = 4;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblStatus.ForeColor = Color.Black;
            lblStatus.Location = new Point(10, 210);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(39, 15);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status";
            // 
            // cboStatus
            // 
            cboStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboStatus.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            cboStatus.Location = new Point(130, 207);
            cboStatus.Name = "cboStatus";
            cboStatus.Size = new Size(180, 23);
            cboStatus.TabIndex = 5;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(39, 174, 96);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(10, 245);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 28);
            btnAdd.TabIndex = 6;
            btnAdd.Text = "✚  Add Item";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.BackColor = Color.FromArgb(52, 152, 219);
            btnUpdate.FlatAppearance.BorderSize = 0;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.Location = new Point(128, 245);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(100, 28);
            btnUpdate.TabIndex = 7;
            btnUpdate.Text = "⟳  Update";
            btnUpdate.UseVisualStyleBackColor = false;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(231, 76, 60);
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(236, 245);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(100, 28);
            btnDelete.TabIndex = 8;
            btnDelete.Text = "✖  Delete";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = Color.FromArgb(128, 0, 0);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            btnLoad.ForeColor = Color.White;
            btnLoad.Location = new Point(344, 245);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 28);
            btnLoad.TabIndex = 9;
            btnLoad.Text = "⊞  Load Records";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // grpQR
            // 
            grpQR.BackColor = Color.White;
            grpQR.Controls.Add(picQR);
            grpQR.Controls.Add(btnGenerateQR);
            grpQR.Controls.Add(btnSaveQR);
            grpQR.Controls.Add(grpQRSearch);
            grpQR.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            grpQR.ForeColor = Color.FromArgb(128, 0, 0);
            grpQR.Location = new Point(538, 170);
            grpQR.Name = "grpQR";
            grpQR.Size = new Size(424, 280);
            grpQR.TabIndex = 3;
            grpQR.TabStop = false;
            grpQR.Text = "QR Code Management";
            // 
            // picQR
            // 
            picQR.BackColor = Color.White;
            picQR.BorderStyle = BorderStyle.FixedSingle;
            picQR.Location = new Point(10, 22);
            picQR.Name = "picQR";
            picQR.Size = new Size(180, 180);
            picQR.SizeMode = PictureBoxSizeMode.Zoom;
            picQR.TabIndex = 0;
            picQR.TabStop = false;
            // 
            // btnGenerateQR
            // 
            btnGenerateQR.BackColor = Color.FromArgb(128, 0, 0);
            btnGenerateQR.FlatAppearance.BorderSize = 0;
            btnGenerateQR.FlatStyle = FlatStyle.Flat;
            btnGenerateQR.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnGenerateQR.ForeColor = Color.White;
            btnGenerateQR.Location = new Point(200, 22);
            btnGenerateQR.Name = "btnGenerateQR";
            btnGenerateQR.Size = new Size(210, 32);
            btnGenerateQR.TabIndex = 1;
            btnGenerateQR.Text = "⊞  Generate QR Code";
            btnGenerateQR.UseVisualStyleBackColor = false;
            btnGenerateQR.Click += btnGenerateQR_Click;
            // 
            // btnSaveQR
            // 
            btnSaveQR.BackColor = Color.FromArgb(52, 152, 219);
            btnSaveQR.FlatAppearance.BorderSize = 0;
            btnSaveQR.FlatStyle = FlatStyle.Flat;
            btnSaveQR.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnSaveQR.ForeColor = Color.White;
            btnSaveQR.Location = new Point(200, 62);
            btnSaveQR.Name = "btnSaveQR";
            btnSaveQR.Size = new Size(210, 32);
            btnSaveQR.TabIndex = 2;
            btnSaveQR.Text = "💾  Save QR Image";
            btnSaveQR.UseVisualStyleBackColor = false;
            btnSaveQR.Click += btnSaveQR_Click;
            // 
            // grpQRSearch
            // 
            grpQRSearch.BackColor = Color.White;
            grpQRSearch.Controls.Add(txtQRSearch);
            grpQRSearch.Controls.Add(btnSearchQR);
            grpQRSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            grpQRSearch.ForeColor = Color.FromArgb(128, 0, 0);
            grpQRSearch.Location = new Point(200, 105);
            grpQRSearch.Name = "grpQRSearch";
            grpQRSearch.Size = new Size(210, 90);
            grpQRSearch.TabIndex = 3;
            grpQRSearch.TabStop = false;
            grpQRSearch.Text = "QR-based Search";
            // 
            // txtQRSearch
            // 
            txtQRSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtQRSearch.ForeColor = Color.Gray;
            txtQRSearch.Location = new Point(10, 22);
            txtQRSearch.Name = "txtQRSearch";
            txtQRSearch.PlaceholderText = "Enter Item Code";
            txtQRSearch.Size = new Size(190, 23);
            txtQRSearch.TabIndex = 0;
            // 
            // btnSearchQR
            // 
            btnSearchQR.BackColor = Color.FromArgb(128, 0, 0);
            btnSearchQR.FlatAppearance.BorderSize = 0;
            btnSearchQR.FlatStyle = FlatStyle.Flat;
            btnSearchQR.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            btnSearchQR.ForeColor = Color.White;
            btnSearchQR.Location = new Point(10, 52);
            btnSearchQR.Name = "btnSearchQR";
            btnSearchQR.Size = new Size(190, 28);
            btnSearchQR.TabIndex = 1;
            btnSearchQR.Text = "⊞  Search by QR";
            btnSearchQR.UseVisualStyleBackColor = false;
            btnSearchQR.Click += btnSearchQR_Click;
            // 
            // grpGrid
            // 
            grpGrid.BackColor = Color.White;
            grpGrid.Controls.Add(lblSearchLive);
            grpGrid.Controls.Add(txtSearch);
            grpGrid.Controls.Add(dgvItems);
            grpGrid.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
            grpGrid.ForeColor = Color.FromArgb(128, 0, 0);
            grpGrid.Location = new Point(8, 460);
            grpGrid.Name = "grpGrid";
            grpGrid.Size = new Size(954, 205);
            grpGrid.TabIndex = 4;
            grpGrid.TabStop = false;
            grpGrid.Text = "DataGridView";
            // 
            // lblSearchLive
            // 
            lblSearchLive.AutoSize = true;
            lblSearchLive.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            lblSearchLive.ForeColor = Color.Black;
            lblSearchLive.Location = new Point(680, 20);
            lblSearchLive.Name = "lblSearchLive";
            lblSearchLive.Size = new Size(66, 15);
            lblSearchLive.TabIndex = 0;
            lblSearchLive.Text = "Live Search";
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            txtSearch.Location = new Point(760, 17);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Items";
            txtSearch.Size = new Size(185, 23);
            txtSearch.TabIndex = 0;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.ColumnHeadersHeight = 30;
            dgvItems.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            dgvItems.GridColor = Color.FromArgb(220, 210, 210);
            dgvItems.Location = new Point(5, 45);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.RowHeadersVisible = false;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(942, 155);
            dgvItems.TabIndex = 1;
            dgvItems.CellClick += dgvItems_CellClick;
            // 
            // pnlStatus
            // 
            pnlStatus.BackColor = Color.FromArgb(128, 0, 0);
            pnlStatus.Controls.Add(lblConnected);
            pnlStatus.Dock = DockStyle.Bottom;
            pnlStatus.Location = new Point(0, 677);
            pnlStatus.Name = "pnlStatus";
            pnlStatus.Size = new Size(970, 28);
            pnlStatus.TabIndex = 5;
            // 
            // lblConnected
            // 
            lblConnected.Dock = DockStyle.Right;
            lblConnected.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
            lblConnected.ForeColor = Color.LimeGreen;
            lblConnected.Location = new Point(770, 0);
            lblConnected.Name = "lblConnected";
            lblConnected.Size = new Size(200, 28);
            lblConnected.TabIndex = 0;
            lblConnected.Text = "● Connected";
            lblConnected.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(245, 240, 240);
            ClientSize = new Size(970, 705);
            Controls.Add(pnlHeader);
            Controls.Add(pnlDashboard);
            Controls.Add(grpDetails);
            Controls.Add(grpQR);
            Controls.Add(grpGrid);
            Controls.Add(pnlStatus);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Smart Lost & Found QR Tracking System";
            Load += Form1_Load;
            pnlHeader.ResumeLayout(false);
            pnlDashboard.ResumeLayout(false);
            pnlDashboard.PerformLayout();
            pnlLost.ResumeLayout(false);
            pnlFound.ResumeLayout(false);
            pnlClaimed.ResumeLayout(false);
            pnlDB.ResumeLayout(false);
            grpDetails.ResumeLayout(false);
            grpDetails.PerformLayout();
            grpQR.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picQR).EndInit();
            grpQRSearch.ResumeLayout(false);
            grpQRSearch.PerformLayout();
            grpGrid.ResumeLayout(false);
            grpGrid.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlStatus.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Control declarations
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Panel pnlDashboard;
        private System.Windows.Forms.Label lblDashTitle;
        private System.Windows.Forms.Panel pnlLost;
        private System.Windows.Forms.Label lblLostTitle;
        private System.Windows.Forms.Label lblLostCount;
        private System.Windows.Forms.Panel pnlFound;
        private System.Windows.Forms.Label lblFoundTitle;
        private System.Windows.Forms.Label lblFoundCount;
        private System.Windows.Forms.Panel pnlClaimed;
        private System.Windows.Forms.Label lblClaimedTitle;
        private System.Windows.Forms.Label lblClaimedCount;
        private System.Windows.Forms.Panel pnlDB;
        private System.Windows.Forms.Label lblDbIcon;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.GroupBox grpDetails;
        private System.Windows.Forms.Label lblItemCode;
        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.Label lblReadOnly;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.Label lblDesc;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblLocation;
        private System.Windows.Forms.TextBox txtLocation;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnLoad;
        private System.Windows.Forms.GroupBox grpQR;
        private System.Windows.Forms.PictureBox picQR;
        private System.Windows.Forms.Button btnGenerateQR;
        private System.Windows.Forms.Button btnSaveQR;
        private System.Windows.Forms.GroupBox grpQRSearch;
        private System.Windows.Forms.TextBox txtQRSearch;
        private System.Windows.Forms.Button btnSearchQR;
        private System.Windows.Forms.GroupBox grpGrid;
        private System.Windows.Forms.Label lblSearchLive;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Panel pnlStatus;
        private System.Windows.Forms.Label lblConnected;
    }
}
