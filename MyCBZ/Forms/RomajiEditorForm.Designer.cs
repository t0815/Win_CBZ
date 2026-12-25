namespace Win_CBZ.Forms
{
    partial class RomajiEditorForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RomajiEditorForm));
            ItemEditorTableLayout = new System.Windows.Forms.TableLayoutPanel();
            HeaderPanel = new System.Windows.Forms.Panel();
            HeaderLabel = new System.Windows.Forms.Label();
            HeaderPicture = new System.Windows.Forms.PictureBox();
            CancelBtn = new System.Windows.Forms.Button();
            OkButton = new System.Windows.Forms.Button();
            ItemEditorToolBar = new System.Windows.Forms.ToolStrip();
            ToolStripTextBoxSearch = new System.Windows.Forms.ToolStripTextBox();
            ToolStripButtonSearch = new System.Windows.Forms.ToolStripButton();
            DataGridResults = new System.Windows.Forms.DataGridView();
            flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            InfoLabel = new System.Windows.Forms.Label();
            AutoCompleteItems = new AutocompleteMenuNS.AutocompleteMenu();
            AutocompleteIcons = new System.Windows.Forms.ImageList(components);
            ToolbarImages = new System.Windows.Forms.ImageList(components);
            ItemEditorTableLayout.SuspendLayout();
            HeaderPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)HeaderPicture).BeginInit();
            ItemEditorToolBar.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridResults).BeginInit();
            flowLayoutPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // ItemEditorTableLayout
            // 
            ItemEditorTableLayout.ColumnCount = 3;
            ItemEditorTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            ItemEditorTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 144F));
            ItemEditorTableLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 134F));
            ItemEditorTableLayout.Controls.Add(HeaderPanel, 0, 0);
            ItemEditorTableLayout.Controls.Add(CancelBtn, 2, 5);
            ItemEditorTableLayout.Controls.Add(OkButton, 1, 5);
            ItemEditorTableLayout.Controls.Add(ItemEditorToolBar, 0, 1);
            ItemEditorTableLayout.Controls.Add(DataGridResults, 0, 2);
            ItemEditorTableLayout.Controls.Add(flowLayoutPanel1, 0, 4);
            ItemEditorTableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            ItemEditorTableLayout.Location = new System.Drawing.Point(0, 0);
            ItemEditorTableLayout.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            ItemEditorTableLayout.Name = "ItemEditorTableLayout";
            ItemEditorTableLayout.RowCount = 6;
            ItemEditorTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 94F));
            ItemEditorTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            ItemEditorTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            ItemEditorTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 76F));
            ItemEditorTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 71F));
            ItemEditorTableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 69F));
            ItemEditorTableLayout.Size = new System.Drawing.Size(731, 658);
            ItemEditorTableLayout.TabIndex = 0;
            ItemEditorTableLayout.Paint += ItemEditorTableLayout_Paint;
            // 
            // HeaderPanel
            // 
            HeaderPanel.BackColor = System.Drawing.Color.White;
            ItemEditorTableLayout.SetColumnSpan(HeaderPanel, 3);
            HeaderPanel.Controls.Add(HeaderLabel);
            HeaderPanel.Controls.Add(HeaderPicture);
            HeaderPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            HeaderPanel.Location = new System.Drawing.Point(4, 0);
            HeaderPanel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 2);
            HeaderPanel.Name = "HeaderPanel";
            HeaderPanel.Size = new System.Drawing.Size(723, 92);
            HeaderPanel.TabIndex = 2;
            // 
            // HeaderLabel
            // 
            HeaderLabel.AutoSize = true;
            HeaderLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, 0);
            HeaderLabel.Location = new System.Drawing.Point(119, 22);
            HeaderLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            HeaderLabel.Name = "HeaderLabel";
            HeaderLabel.Size = new System.Drawing.Size(155, 32);
            HeaderLabel.TabIndex = 1;
            HeaderLabel.Text = "Romaji Editor";
            // 
            // HeaderPicture
            // 
            HeaderPicture.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            HeaderPicture.Image = Properties.Resources.arrow_mix;
            HeaderPicture.Location = new System.Drawing.Point(30, 0);
            HeaderPicture.Margin = new System.Windows.Forms.Padding(4, 2, 4, 2);
            HeaderPicture.Name = "HeaderPicture";
            HeaderPicture.Size = new System.Drawing.Size(81, 90);
            HeaderPicture.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            HeaderPicture.TabIndex = 0;
            HeaderPicture.TabStop = false;
            // 
            // CancelBtn
            // 
            CancelBtn.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            CancelBtn.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            CancelBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            CancelBtn.Location = new System.Drawing.Point(602, 595);
            CancelBtn.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            CancelBtn.Name = "CancelBtn";
            CancelBtn.Size = new System.Drawing.Size(124, 44);
            CancelBtn.TabIndex = 4;
            CancelBtn.Text = "Cancel";
            CancelBtn.UseVisualStyleBackColor = true;
            CancelBtn.Click += CancelButton_Click;
            // 
            // OkButton
            // 
            OkButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            OkButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            OkButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            OkButton.Location = new System.Drawing.Point(467, 595);
            OkButton.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            OkButton.Name = "OkButton";
            OkButton.Size = new System.Drawing.Size(125, 44);
            OkButton.TabIndex = 3;
            OkButton.Text = "Ok";
            OkButton.UseVisualStyleBackColor = true;
            OkButton.Click += OkButton_Click;
            // 
            // ItemEditorToolBar
            // 
            ItemEditorToolBar.AllowMerge = false;
            ItemEditorToolBar.CanOverflow = false;
            ItemEditorTableLayout.SetColumnSpan(ItemEditorToolBar, 3);
            ItemEditorToolBar.Dock = System.Windows.Forms.DockStyle.Bottom;
            ItemEditorToolBar.GripStyle = System.Windows.Forms.ToolStripGripStyle.Hidden;
            ItemEditorToolBar.ImageScalingSize = new System.Drawing.Size(20, 20);
            ItemEditorToolBar.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { ToolStripTextBoxSearch, ToolStripButtonSearch });
            ItemEditorToolBar.Location = new System.Drawing.Point(10, 132);
            ItemEditorToolBar.Margin = new System.Windows.Forms.Padding(10, 0, 10, 2);
            ItemEditorToolBar.Name = "ItemEditorToolBar";
            ItemEditorToolBar.RenderMode = System.Windows.Forms.ToolStripRenderMode.System;
            ItemEditorToolBar.Size = new System.Drawing.Size(711, 31);
            ItemEditorToolBar.Stretch = true;
            ItemEditorToolBar.TabIndex = 7;
            ItemEditorToolBar.Text = "toolStrip1";
            // 
            // ToolStripTextBoxSearch
            // 
            ToolStripTextBoxSearch.Name = "ToolStripTextBoxSearch";
            ToolStripTextBoxSearch.Size = new System.Drawing.Size(292, 31);
            ToolStripTextBoxSearch.KeyUp += ToolStripTextBoxSearch_KeyUp;
            // 
            // ToolStripButtonSearch
            // 
            ToolStripButtonSearch.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            ToolStripButtonSearch.Image = Properties.Resources.magnifying_glass;
            ToolStripButtonSearch.ImageTransparentColor = System.Drawing.Color.Magenta;
            ToolStripButtonSearch.Name = "ToolStripButtonSearch";
            ToolStripButtonSearch.Size = new System.Drawing.Size(34, 26);
            ToolStripButtonSearch.Text = "Search Translation...";
            ToolStripButtonSearch.Click += ToolStripButtonSearch_Click;
            // 
            // DataGridResults
            // 
            DataGridResults.AllowUserToAddRows = false;
            DataGridResults.AllowUserToDeleteRows = false;
            DataGridResults.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ItemEditorTableLayout.SetColumnSpan(DataGridResults, 3);
            DataGridResults.Location = new System.Drawing.Point(4, 169);
            DataGridResults.Margin = new System.Windows.Forms.Padding(4);
            DataGridResults.Name = "DataGridResults";
            DataGridResults.ReadOnly = true;
            DataGridResults.RowHeadersWidth = 51;
            DataGridResults.Size = new System.Drawing.Size(712, 235);
            DataGridResults.TabIndex = 8;
            DataGridResults.CellClick += DataGridResults_CellClick;
            DataGridResults.CellContentClick += dataGridView1_CellContentClick;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(pictureBox1);
            flowLayoutPanel1.Controls.Add(InfoLabel);
            flowLayoutPanel1.Location = new System.Drawing.Point(2, 520);
            flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(2);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new System.Drawing.Size(448, 65);
            flowLayoutPanel1.TabIndex = 9;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new System.Drawing.Point(2, 2);
            pictureBox1.Margin = new System.Windows.Forms.Padding(2);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(50, 38);
            pictureBox1.TabIndex = 7;
            pictureBox1.TabStop = false;
            // 
            // InfoLabel
            // 
            InfoLabel.AutoSize = true;
            InfoLabel.Location = new System.Drawing.Point(68, 15);
            InfoLabel.Margin = new System.Windows.Forms.Padding(14, 15, 5, 0);
            InfoLabel.Name = "InfoLabel";
            InfoLabel.Size = new System.Drawing.Size(141, 25);
            InfoLabel.TabIndex = 6;
            InfoLabel.Text = "Select one result";
            // 
            // AutoCompleteItems
            // 
            AutoCompleteItems.Colors = (AutocompleteMenuNS.Colors)resources.GetObject("AutoCompleteItems.Colors");
            AutoCompleteItems.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            AutoCompleteItems.ImageList = AutocompleteIcons;
            AutoCompleteItems.MinFragmentLength = 1;
            AutoCompleteItems.SearchPattern = "[\\w+( +\\w+)*$]";
            AutoCompleteItems.TargetControlWrapper = null;
            // 
            // AutocompleteIcons
            // 
            AutocompleteIcons.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            AutocompleteIcons.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("AutocompleteIcons.ImageStream");
            AutocompleteIcons.TransparentColor = System.Drawing.Color.Transparent;
            AutocompleteIcons.Images.SetKeyName(0, "tag");
            AutocompleteIcons.Images.SetKeyName(1, "star");
            AutocompleteIcons.Images.SetKeyName(2, "user");
            AutocompleteIcons.Images.SetKeyName(3, "barcode");
            AutocompleteIcons.Images.SetKeyName(4, "books");
            AutocompleteIcons.Images.SetKeyName(5, "users");
            AutocompleteIcons.Images.SetKeyName(6, "book");
            AutocompleteIcons.Images.SetKeyName(7, "planet");
            AutocompleteIcons.Images.SetKeyName(8, "box");
            AutocompleteIcons.Images.SetKeyName(9, "message");
            AutocompleteIcons.Images.SetKeyName(10, "earth");
            AutocompleteIcons.Images.SetKeyName(11, "clock");
            AutocompleteIcons.Images.SetKeyName(12, "hash");
            // 
            // ToolbarImages
            // 
            ToolbarImages.ColorDepth = System.Windows.Forms.ColorDepth.Depth32Bit;
            ToolbarImages.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("ToolbarImages.ImageStream");
            ToolbarImages.TransparentColor = System.Drawing.Color.Transparent;
            ToolbarImages.Images.SetKeyName(0, "magnifying_glass.png");
            // 
            // RomajiEditorForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(731, 658);
            Controls.Add(ItemEditorTableLayout);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.SizableToolWindow;
            KeyPreview = true;
            Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            MinimizeBox = false;
            Name = "RomajiEditorForm";
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "Romaji Editor";
            FormClosing += TextEditorForm_FormClosing;
            Load += TextEditorForm_Load;
            KeyUp += RomajiEditorForm_KeyUp;
            ItemEditorTableLayout.ResumeLayout(false);
            ItemEditorTableLayout.PerformLayout();
            HeaderPanel.ResumeLayout(false);
            HeaderPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)HeaderPicture).EndInit();
            ItemEditorToolBar.ResumeLayout(false);
            ItemEditorToolBar.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)DataGridResults).EndInit();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel ItemEditorTableLayout;
        private System.Windows.Forms.Panel HeaderPanel;
        private System.Windows.Forms.Label HeaderLabel;
        private System.Windows.Forms.PictureBox HeaderPicture;
        private System.Windows.Forms.Button OkButton;
        private System.Windows.Forms.Button CancelBtn;
        private System.Windows.Forms.Label InfoLabel;
        private System.Windows.Forms.ToolStrip ItemEditorToolBar;
        private AutocompleteMenuNS.AutocompleteMenu AutoCompleteItems;
        private System.Windows.Forms.ToolStripTextBox ToolStripTextBoxSearch;
        private System.Windows.Forms.ImageList AutocompleteIcons;
        private System.Windows.Forms.ToolStripButton ToolStripButtonSearch;
        private System.Windows.Forms.DataGridView DataGridResults;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.ImageList ToolbarImages;
    }
}