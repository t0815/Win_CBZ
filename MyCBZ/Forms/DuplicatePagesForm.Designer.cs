namespace Win_CBZ.Forms
{
    partial class DuplicatePagesForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            MainTableLayout = new System.Windows.Forms.TableLayoutPanel();
            HeaderPanel = new System.Windows.Forms.Panel();
            HeaderLabel = new System.Windows.Forms.Label();
            HeaderPicture = new System.Windows.Forms.PictureBox();
            DuplicatesDataGrid = new System.Windows.Forms.DataGridView();
            ColumnPage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColumnDuplicateOf = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColumnIndices = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColumnCrc32 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ColumnAction = new System.Windows.Forms.DataGridViewComboBoxColumn();
            ColumnPreview = new System.Windows.Forms.DataGridViewButtonColumn();
            BottomPanel = new System.Windows.Forms.Panel();
            ButtonApply = new System.Windows.Forms.Button();
            ButtonCancelClose = new System.Windows.Forms.Button();
            LabelStatus = new System.Windows.Forms.Label();
            ProgressBarCheck = new System.Windows.Forms.ProgressBar();
            MainTableLayout.SuspendLayout();
            HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)HeaderPicture).BeginInit();
            ((System.ComponentModel.ISupportInitialize)DuplicatesDataGrid).BeginInit();
            BottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainTableLayout
            // 
            MainTableLayout.ColumnCount = 1;
            MainTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            MainTableLayout.Controls.Add(HeaderPanel, 0, 0);
            MainTableLayout.Controls.Add(DuplicatesDataGrid, 0, 1);
            MainTableLayout.Controls.Add(BottomPanel, 0, 2);
            MainTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            MainTableLayout.Location = new System.Drawing.Point(0, 0);
            MainTableLayout.Margin = new System.Windows.Forms.Padding(0);
            MainTableLayout.Name = "MainTableLayout";
            MainTableLayout.RowCount = 3;
            MainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            MainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            MainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            MainTableLayout.Size = new System.Drawing.Size(760, 480);
            MainTableLayout.TabIndex = 0;
            // 
            // HeaderPanel
            // 
            HeaderPanel.BackColor = System.Drawing.Color.White;
            HeaderPanel.Controls.Add(HeaderLabel);
            HeaderPanel.Controls.Add(HeaderPicture);
            HeaderPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            HeaderPanel.Location = new System.Drawing.Point(0, 0);
            HeaderPanel.Margin = new System.Windows.Forms.Padding(0);
            HeaderPanel.Name = "HeaderPanel";
            HeaderPanel.Size = new System.Drawing.Size(760, 78);
            HeaderPanel.TabIndex = 0;
            // 
            // HeaderLabel
            // 
            HeaderLabel.AutoSize = true;
            HeaderLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            HeaderLabel.Location = new System.Drawing.Point(101, 25);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Size = new System.Drawing.Size(199, 28);
            HeaderLabel.TabIndex = 1;
            HeaderLabel.Text = "Duplicate Page Check";
            // 
            // HeaderPicture
            // 
            HeaderPicture.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            HeaderPicture.Image = Properties.Resources.clipboard_check_edit_large;
            HeaderPicture.Location = new System.Drawing.Point(24, 4);
            HeaderPicture.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            HeaderPicture.Name = "HeaderPicture";
            HeaderPicture.Size = new System.Drawing.Size(65, 70);
            HeaderPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            HeaderPicture.TabIndex = 0;
            HeaderPicture.TabStop = false;
            // 
            // DuplicatesDataGrid
            // 
            DuplicatesDataGrid.AllowUserToAddRows = false;
            DuplicatesDataGrid.AllowUserToDeleteRows = false;
            DuplicatesDataGrid.AllowUserToResizeRows = false;
            DuplicatesDataGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            DuplicatesDataGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DuplicatesDataGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { ColumnPage, ColumnDuplicateOf, ColumnIndices, ColumnCrc32, ColumnAction, ColumnPreview });
            DuplicatesDataGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            DuplicatesDataGrid.EditMode = System.Windows.Forms.DataGridViewEditMode.EditOnEnter;
            DuplicatesDataGrid.Location = new System.Drawing.Point(10, 86);
            DuplicatesDataGrid.Margin = new System.Windows.Forms.Padding(10, 8, 10, 4);
            DuplicatesDataGrid.Name = "DuplicatesDataGrid";
            DuplicatesDataGrid.RowHeadersVisible = false;
            DuplicatesDataGrid.RowHeadersWidth = 51;
            DuplicatesDataGrid.RowTemplate.Height = 28;
            DuplicatesDataGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            DuplicatesDataGrid.Size = new System.Drawing.Size(740, 314);
            DuplicatesDataGrid.TabIndex = 1;
            DuplicatesDataGrid.CellContentClick += DuplicatesDataGrid_CellContentClick;
            DuplicatesDataGrid.EditingControlShowing += DuplicatesDataGrid_EditingControlShowing;
            // 
            // ColumnPage
            // 
            ColumnPage.FillWeight = 24F;
            ColumnPage.HeaderText = "Page";
            ColumnPage.MinimumWidth = 6;
            ColumnPage.Name = "ColumnPage";
            ColumnPage.ReadOnly = true;
            // 
            // ColumnDuplicateOf
            // 
            ColumnDuplicateOf.FillWeight = 24F;
            ColumnDuplicateOf.HeaderText = "Duplicate Of";
            ColumnDuplicateOf.MinimumWidth = 6;
            ColumnDuplicateOf.Name = "ColumnDuplicateOf";
            ColumnDuplicateOf.ReadOnly = true;
            // 
            // ColumnIndices
            // 
            ColumnIndices.FillWeight = 12F;
            ColumnIndices.HeaderText = "Indices";
            ColumnIndices.MinimumWidth = 6;
            ColumnIndices.Name = "ColumnIndices";
            ColumnIndices.ReadOnly = true;
            // 
            // ColumnCrc32
            // 
            ColumnCrc32.FillWeight = 14F;
            ColumnCrc32.HeaderText = "CRC32";
            ColumnCrc32.MinimumWidth = 6;
            ColumnCrc32.Name = "ColumnCrc32";
            ColumnCrc32.ReadOnly = true;
            // 
            // ColumnAction
            // 
            ColumnAction.DisplayStyle = System.Windows.Forms.DataGridViewComboBoxDisplayStyle.ComboBox;
            ColumnAction.FillWeight = 16F;
            ColumnAction.HeaderText = "Delete";
            ColumnAction.MinimumWidth = 6;
            ColumnAction.Name = "ColumnAction";
            // 
            // ColumnPreview
            // 
            ColumnPreview.FillWeight = 10F;
            ColumnPreview.HeaderText = "Preview";
            ColumnPreview.MinimumWidth = 6;
            ColumnPreview.Name = "ColumnPreview";
            ColumnPreview.Text = "Preview";
            ColumnPreview.UseColumnTextForButtonValue = true;
            // 
            // BottomPanel
            // 
            BottomPanel.Controls.Add(ButtonApply);
            BottomPanel.Controls.Add(ButtonCancelClose);
            BottomPanel.Controls.Add(LabelStatus);
            BottomPanel.Controls.Add(ProgressBarCheck);
            BottomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            BottomPanel.Location = new System.Drawing.Point(0, 404);
            BottomPanel.Margin = new System.Windows.Forms.Padding(0);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new System.Drawing.Size(760, 76);
            BottomPanel.TabIndex = 2;
            // 
            // ButtonApply
            // 
            ButtonApply.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ButtonApply.Enabled = false;
            ButtonApply.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ButtonApply.Location = new System.Drawing.Point(536, 33);
            ButtonApply.Name = "ButtonApply";
            ButtonApply.Size = new System.Drawing.Size(104, 35);
            ButtonApply.TabIndex = 2;
            ButtonApply.Text = "Apply";
            ButtonApply.UseVisualStyleBackColor = true;
            ButtonApply.Click += ButtonApply_Click;
            // 
            // ButtonCancelClose
            // 
            ButtonCancelClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ButtonCancelClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ButtonCancelClose.Location = new System.Drawing.Point(646, 33);
            ButtonCancelClose.Name = "ButtonCancelClose";
            ButtonCancelClose.Size = new System.Drawing.Size(104, 35);
            ButtonCancelClose.TabIndex = 3;
            ButtonCancelClose.Text = "Cancel";
            ButtonCancelClose.UseVisualStyleBackColor = true;
            ButtonCancelClose.Click += ButtonCancelClose_Click;
            // 
            // LabelStatus
            // 
            LabelStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            LabelStatus.AutoEllipsis = true;
            LabelStatus.Location = new System.Drawing.Point(10, 40);
            LabelStatus.Name = "LabelStatus";
            LabelStatus.Size = new System.Drawing.Size(514, 22);
            LabelStatus.TabIndex = 1;
            LabelStatus.Text = "Preparing duplicate check...";
            // 
            // ProgressBarCheck
            // 
            ProgressBarCheck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ProgressBarCheck.Location = new System.Drawing.Point(10, 8);
            ProgressBarCheck.Name = "ProgressBarCheck";
            ProgressBarCheck.Size = new System.Drawing.Size(740, 18);
            ProgressBarCheck.TabIndex = 0;
            // 
            // DuplicatePagesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(760, 480);
            Controls.Add(MainTableLayout);
            MinimumSize = new System.Drawing.Size(520, 340);
            Name = "DuplicatePagesForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Duplicate Page Check";
            FormClosing += DuplicatePagesForm_FormClosing;
            Shown += DuplicatePagesForm_Shown;
            MainTableLayout.ResumeLayout(false);
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)HeaderPicture).EndInit();
            ((System.ComponentModel.ISupportInitialize)DuplicatesDataGrid).EndInit();
            BottomPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel MainTableLayout;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label HeaderLabel;
        private System.Windows.Forms.PictureBox HeaderPicture;
        private System.Windows.Forms.DataGridView DuplicatesDataGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnPage;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnDuplicateOf;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnIndices;
        private System.Windows.Forms.DataGridViewTextBoxColumn ColumnCrc32;
        private System.Windows.Forms.DataGridViewComboBoxColumn ColumnAction;
        private System.Windows.Forms.DataGridViewButtonColumn ColumnPreview;
        private System.Windows.Forms.Panel BottomPanel;
        private System.Windows.Forms.ProgressBar ProgressBarCheck;
        private System.Windows.Forms.Label LabelStatus;
        private System.Windows.Forms.Button ButtonApply;
        private System.Windows.Forms.Button ButtonCancelClose;
    }
}
