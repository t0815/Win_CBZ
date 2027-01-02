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
            DuplicatesListView = new ExtendetListView();
            ColumnPage = new System.Windows.Forms.ColumnHeader();
            ColumnDuplicateOf = new System.Windows.Forms.ColumnHeader();
            BottomPanel = new System.Windows.Forms.Panel();
            ProgressBarCheck = new System.Windows.Forms.ProgressBar();
            LabelStatus = new System.Windows.Forms.Label();
            ButtonCancelClose = new System.Windows.Forms.Button();
            MainTableLayout.SuspendLayout();
            HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)HeaderPicture).BeginInit();
            BottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // MainTableLayout
            // 
            MainTableLayout.ColumnCount = 1;
            MainTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            MainTableLayout.Controls.Add(HeaderPanel, 0, 0);
            MainTableLayout.Controls.Add(DuplicatesListView, 0, 1);
            MainTableLayout.Controls.Add(BottomPanel, 0, 2);
            MainTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            MainTableLayout.Location = new System.Drawing.Point(0, 0);
            MainTableLayout.Margin = new System.Windows.Forms.Padding(0);
            MainTableLayout.Name = "MainTableLayout";
            MainTableLayout.RowCount = 3;
            MainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 78F));
            MainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            MainTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            MainTableLayout.Size = new System.Drawing.Size(700, 480);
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
            HeaderPanel.Size = new System.Drawing.Size(700, 78);
            HeaderPanel.TabIndex = 0;
            // 
            // HeaderLabel
            // 
            HeaderLabel.AutoSize = true;
            HeaderLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            HeaderLabel.Location = new System.Drawing.Point(101, 25);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Size = new System.Drawing.Size(205, 28);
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
            // DuplicatesListView
            // 
            DuplicatesListView.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] { ColumnPage, ColumnDuplicateOf });
            DuplicatesListView.Dock = System.Windows.Forms.DockStyle.Fill;
            DuplicatesListView.FullRowSelect = true;
            DuplicatesListView.GridLines = true;
            DuplicatesListView.Location = new System.Drawing.Point(10, 86);
            DuplicatesListView.Margin = new System.Windows.Forms.Padding(10, 8, 10, 4);
            DuplicatesListView.Name = "DuplicatesListView";
            DuplicatesListView.OwnerDraw = true;
            DuplicatesListView.SelectionColor = System.Drawing.Color.Gold;
            DuplicatesListView.SelectionInactiveColor = System.Drawing.SystemColors.Control;
            DuplicatesListView.SelectionTextColor = System.Drawing.Color.White;
            DuplicatesListView.Size = new System.Drawing.Size(680, 314);
            DuplicatesListView.TabIndex = 1;
            DuplicatesListView.UseCompatibleStateImageBehavior = false;
            DuplicatesListView.View = System.Windows.Forms.View.Details;
            DuplicatesListView.DrawColumnHeader += DuplicatesListView_DrawColumnHeader;
            // 
            // ColumnPage
            // 
            ColumnPage.Text = "Page";
            ColumnPage.Width = 280;
            // 
            // ColumnDuplicateOf
            // 
            ColumnDuplicateOf.Text = "Duplicate Of";
            ColumnDuplicateOf.Width = 370;
            // 
            // BottomPanel
            // 
            BottomPanel.Controls.Add(ButtonCancelClose);
            BottomPanel.Controls.Add(LabelStatus);
            BottomPanel.Controls.Add(ProgressBarCheck);
            BottomPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            BottomPanel.Location = new System.Drawing.Point(0, 404);
            BottomPanel.Margin = new System.Windows.Forms.Padding(0);
            BottomPanel.Name = "BottomPanel";
            BottomPanel.Size = new System.Drawing.Size(700, 76);
            BottomPanel.TabIndex = 2;
            // 
            // ProgressBarCheck
            // 
            ProgressBarCheck.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            ProgressBarCheck.Location = new System.Drawing.Point(10, 8);
            ProgressBarCheck.Name = "ProgressBarCheck";
            ProgressBarCheck.Size = new System.Drawing.Size(680, 18);
            ProgressBarCheck.TabIndex = 0;
            // 
            // LabelStatus
            // 
            LabelStatus.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            LabelStatus.AutoEllipsis = true;
            LabelStatus.Location = new System.Drawing.Point(10, 40);
            LabelStatus.Name = "LabelStatus";
            LabelStatus.Size = new System.Drawing.Size(564, 22);
            LabelStatus.TabIndex = 1;
            LabelStatus.Text = "Preparing duplicate check...";
            // 
            // ButtonCancelClose
            // 
            ButtonCancelClose.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            ButtonCancelClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            ButtonCancelClose.Location = new System.Drawing.Point(586, 33);
            ButtonCancelClose.Name = "ButtonCancelClose";
            ButtonCancelClose.Size = new System.Drawing.Size(104, 35);
            ButtonCancelClose.TabIndex = 2;
            ButtonCancelClose.Text = "Cancel";
            ButtonCancelClose.UseVisualStyleBackColor = true;
            ButtonCancelClose.Click += ButtonCancelClose_Click;
            // 
            // DuplicatePagesForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(700, 480);
            Controls.Add(MainTableLayout);
            MinimumSize = new System.Drawing.Size(480, 340);
            Name = "DuplicatePagesForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Duplicate Page Check";
            FormClosing += DuplicatePagesForm_FormClosing;
            Shown += DuplicatePagesForm_Shown;
            MainTableLayout.ResumeLayout(false);
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)HeaderPicture).EndInit();
            BottomPanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        private System.Windows.Forms.TableLayoutPanel MainTableLayout;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label HeaderLabel;
        private System.Windows.Forms.PictureBox HeaderPicture;
        private ExtendetListView DuplicatesListView;
        private System.Windows.Forms.ColumnHeader ColumnPage;
        private System.Windows.Forms.ColumnHeader ColumnDuplicateOf;
        private System.Windows.Forms.Panel BottomPanel;
        private System.Windows.Forms.ProgressBar ProgressBarCheck;
        private System.Windows.Forms.Label LabelStatus;
        private System.Windows.Forms.Button ButtonCancelClose;
    }
}
