using System;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using Win_CBZ.Events;
using Win_CBZ.Hash;

namespace Win_CBZ.Forms
{
    [SupportedOSPlatform("windows")]
    internal partial class DuplicatePagesForm : Form
    {
        private const string ActionKeep = "Keep";

        private readonly List<Page> _pages;
        private CancellationTokenSource _cts;
        private bool _isRunning;

        public List<Page> PagesToDelete { get; } = new List<Page>();

        public DuplicatePagesForm(List<Page> pages)
        {
            InitializeComponent();
            _pages = pages ?? new List<Page>();

            Theme.GetInstance().Copy()
                .ApplyThemeGeneral(this)
                .ApplyThemeDataGrid(DuplicatesDataGrid)
                .ApplyTheme(Controls);

            DuplicatesDataGrid.AlternatingRowsDefaultCellStyle.BackColor = Win_CBZSettings.Default.UseAlternatingRowColor
                ? Theme.GetInstance().DataGridCellAlternateColor
                : DuplicatesDataGrid.DefaultCellStyle.BackColor;
        }

        private void DuplicatePagesForm_Shown(object sender, EventArgs e)
        {
            StartDuplicateCheck();
        }

        private void StartDuplicateCheck()
        {
            _cts?.Dispose();
            _cts = new CancellationTokenSource();
            CancellationToken token = _cts.Token;

            _isRunning = true;
            ButtonApply.Enabled = false;
            ButtonCancelClose.Text = "Cancel";
            DuplicatesDataGrid.Rows.Clear();

            int total = _pages.Count;
            ProgressBarCheck.Minimum = 0;
            ProgressBarCheck.Maximum = Math.Max(1, total);
            ProgressBarCheck.Value = 0;

            if (total == 0)
            {
                _isRunning = false;
                ButtonCancelClose.Text = "Close";
                LabelStatus.Text = "No pages to check.";
                return;
            }

            Task.Run(() =>
            {
                Dictionary<string, Page> seenHashes = new Dictionary<string, Page>(StringComparer.OrdinalIgnoreCase);
                int duplicateCount = 0;
                int processed = 0;
                bool canceled = false;

                try
                {
                    foreach (Page sourcePage in _pages)
                    {
                        token.ThrowIfCancellationRequested();

                        Page page = sourcePage;
                        processed++;

                        if (page == null || page.Deleted)
                        {
                            continue;
                        }

                        if (IsHandleCreated && !IsDisposed)
                        {
                            BeginInvoke(new Action(() =>
                            {
                                ProgressBarCheck.Value = Math.Min(processed, ProgressBarCheck.Maximum);
                                LabelStatus.Text = $"Checking page {processed} of {total}: {page.Name}";
                            }));
                        }

                        if (string.IsNullOrWhiteSpace(page.Hash))
                        {
                            try
                            {
                                HashCrc32.Calculate(ref page);
                            }
                            catch (Exception ex)
                            {
                                MessageLogger.Instance.Log(
                                    LogMessageEvent.LOGMESSAGE_TYPE_WARNING,
                                    string.Format(Properties.Lang.Strings.LogWarningFailedCalculateCrc32, page.Name, ex.Message));
                                continue;
                            }
                        }

                        string normalizedHash = page.Hash.Trim().ToUpperInvariant().PadLeft(8, '0');

                        if (seenHashes.TryGetValue(normalizedHash, out Page originalPage))
                        {
                            duplicateCount++;
                            Page duplicatePage = page;
                            Page firstPage = originalPage;
                            string duplicateName = duplicatePage.Name;
                            string originalName = firstPage.Name;
                            string indicesText = $"{duplicatePage.Number} / {firstPage.Number}";
                            string crcValue = normalizedHash;

                            if (IsHandleCreated && !IsDisposed)
                            {
                                BeginInvoke(new Action(() =>
                                {
                                    int rowIndex = DuplicatesDataGrid.Rows.Add();
                                    DataGridViewRow row = DuplicatesDataGrid.Rows[rowIndex];
                                    row.Cells[0].Value = duplicateName;
                                    row.Cells[1].Value = originalName;
                                    row.Cells[2].Value = indicesText;
                                    row.Cells[3].Value = crcValue;
                                    row.Tag = (duplicatePage, firstPage);

                                    if (row.Cells[4] is DataGridViewComboBoxCell comboCell)
                                    {
                                        comboCell.Items.Add(ActionKeep);
                                        comboCell.Items.Add(duplicatePage.Name);
                                        if (!string.Equals(firstPage.Name, duplicatePage.Name, StringComparison.Ordinal))
                                        {
                                            comboCell.Items.Add(firstPage.Name);
                                        }
                                        comboCell.Value = ActionKeep;
                                    }
                                }));
                            }
                        }
                        else
                        {
                            seenHashes[normalizedHash] = page;
                        }
                    }
                }
                catch (OperationCanceledException)
                {
                    canceled = true;
                }
                finally
                {
                    if (IsHandleCreated && !IsDisposed)
                    {
                        BeginInvoke(new Action(() =>
                        {
                            _isRunning = false;
                            ButtonCancelClose.Text = "Close";
                            ButtonApply.Enabled = duplicateCount > 0;

                            if (canceled)
                            {
                                LabelStatus.Text = $"Canceled. Checked {processed} of {total} page(s); found {duplicateCount} duplicate(s).";
                            }
                            else if (duplicateCount == 0)
                            {
                                LabelStatus.Text = $"Done. No duplicate pages found across {total} page(s).";
                            }
                            else
                            {
                                LabelStatus.Text = $"Done. Found {duplicateCount} duplicate page(s) across {total} page(s).";
                            }
                        }));
                    }
                }
            }, token);
        }

        private void ButtonApply_Click(object sender, EventArgs e)
        {
            DuplicatesDataGrid.EndEdit();
            PagesToDelete.Clear();

            HashSet<Page> selected = new HashSet<Page>();
            foreach (DataGridViewRow row in DuplicatesDataGrid.Rows)
            {
                if (row.Tag is not ValueTuple<Page, Page> pair)
                {
                    continue;
                }

                string action = row.Cells[4].Value as string;
                if (string.IsNullOrEmpty(action) || action == ActionKeep)
                {
                    continue;
                }

                if (action == pair.Item1.Name)
                {
                    selected.Add(pair.Item1);
                }
                else if (action == pair.Item2.Name)
                {
                    selected.Add(pair.Item2);
                }
            }

            PagesToDelete.AddRange(selected);
            DialogResult = DialogResult.OK;
            Close();
        }

        private void ButtonCancelClose_Click(object sender, EventArgs e)
        {
            if (_isRunning)
            {
                ButtonCancelClose.Enabled = false;
                LabelStatus.Text = "Canceling...";
                _cts?.Cancel();
                ButtonCancelClose.Enabled = true;
            }
            else
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void DuplicatePagesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        private void DuplicatesDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.ColumnIndex != ColumnPreview.Index)
            {
                return;
            }

            if (DuplicatesDataGrid.Rows[e.RowIndex].Tag is ValueTuple<Page, Page> pair)
            {
                using (ImagePreviewForm previewForm = new ImagePreviewForm(pair.Item1))
                {
                    previewForm.ShowDialog(this);
                }
            }
        }

        private void DuplicatesDataGrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is ComboBox comboBox)
            {
                comboBox.BackColor = e.CellStyle.BackColor;
                comboBox.FlatStyle = FlatStyle.Popup;
                comboBox.Height = DuplicatesDataGrid.RowTemplate.Height;
                comboBox.DrawMode = DrawMode.OwnerDrawFixed;
                comboBox.ItemHeight = DuplicatesDataGrid.RowTemplate.Height - 6;
                comboBox.DrawItem -= DuplicatesDataGrid_ComboBoxDrawItem;
                comboBox.DrawItem += DuplicatesDataGrid_ComboBoxDrawItem;
            }
        }

        private void DuplicatesDataGrid_ComboBoxDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || sender is not ComboBox comboBox)
            {
                return;
            }

            bool isSelected = e.State.HasFlag(DrawItemState.Selected);
            Color backColor = isSelected ? Theme.GetInstance().AccentColor : Color.White;
            Color foreColor = isSelected ? Theme.GetInstance().SelectionTextColor : Theme.GetInstance().TextColor;

            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            string text = comboBox.Items[e.Index].ToString();

            using (SolidBrush textBrush = new SolidBrush(foreColor))
            {
                e.Graphics.DrawString(text, comboBox.Font, textBrush, new PointF(e.Bounds.X, e.Bounds.Y + 2));
            }
        }
    }
}
