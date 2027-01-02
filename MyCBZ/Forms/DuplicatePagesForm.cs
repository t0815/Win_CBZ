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
        private readonly List<Page> _pages;
        private CancellationTokenSource _cts;
        private bool _isRunning;

        public DuplicatePagesForm(List<Page> pages)
        {
            InitializeComponent();
            _pages = pages ?? new List<Page>();

            Theme.GetInstance().Copy()
                .ApplyThemeGeneral(this)
                .ApplyTheme(Controls);

            DuplicatesListView.SelectionColor = Theme.GetInstance().AccentColor;
            DuplicatesListView.SelectionTextColor = Theme.GetInstance().SelectionTextColor;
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
            ButtonCancelClose.Text = "Cancel";
            DuplicatesListView.Items.Clear();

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
                            string duplicateName = page.Name;
                            string originalInfo = $"{originalPage.Name} [{normalizedHash}]";

                            if (IsHandleCreated && !IsDisposed)
                            {
                                BeginInvoke(new Action(() =>
                                {
                                    ListViewItem item = new ListViewItem(duplicateName);
                                    item.SubItems.Add(originalInfo);
                                    DuplicatesListView.Items.Add(item);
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
                Close();
            }
        }

        private void DuplicatePagesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            _cts?.Cancel();
            _cts?.Dispose();
            _cts = null;
        }

        private void DuplicatesListView_DrawColumnHeader(object sender, DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
        }
    }
}
