using AnimOfDots;
using AutocompleteMenuNS;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Versioning;
using System.Security.Policy;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using Win_CBZ.Data;
using Win_CBZ.Events;
using Win_CBZ.Helper;
using Win_CBZ.Models;
using Win_CBZ.Result;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrayNotify;

namespace Win_CBZ.Forms
{
    [SupportedOSPlatform("windows")]
    public partial class RomajiEditorForm : Form
    {

        public List<String> Lines = new List<String>();

        public EditorTypeConfig config;

        private RomajiEditorConfig romajiConfig;

        private DataValidation Validation;

        private AnimOfDots.Overlay AnimationDots;

        private string ResultText;

        public RomajiEditorForm(EditorTypeConfig editorTypeConfig, RomajiEditorConfig romajiEditorConfig)
        {
            InitializeComponent();

            this.DoubleBuffered = true;

            AnimationDots = new AnimOfDots.Overlay();
            AnimationDots.Visible = false;
            
            //DataGridResults.Controls.Add(AnimationDots);
            //this.Controls.Add(AnimationDots);
            AnimationDots.Width = 100;
            AnimationDots.Height = 100;
            AnimationDots.BackColor = DataGridResults.BackColor;
            

            AnimationDots.Location = new Point((this.Width - AnimationDots.Width) / 2, (this.Height - AnimationDots.Height) / 2);
            AnimationDots.Padding = new Padding(0, 0, 25, 0);
            AnimationDots.Margin = new Padding(0, 0, 25, 0);
            //AnimationDots.BringToFront();

            AnimationDots.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
  

            Theme.GetInstance().ApplyTheme(ItemEditorTableLayout.Controls);

            Validation = new DataValidation();

            config = editorTypeConfig;
            romajiConfig = romajiEditorConfig;

            if (config != null)
            {
                if (config.Separator != null)
                {
                    if (config.Value != null && config.Value.Length > 0)
                    {
                        Lines.AddRange(config.Value.Split(config.Separator));

                        if (Lines.Count > 0)
                        {
                            ToolStripTextBoxSearch.Text = Lines.First();
                        }
                    }

                }
                else
                {
                    ToolStripTextBoxSearch.Text = config.Value;
                }

                // 
                if (config.AutoCompleteItems != null)
                {
                    //AutoCompleteStringCollection autoCompleteStringCollection = new AutoCompleteStringCollection();
                    //autoCompleteStringCollection.AddRange(config.AutoCompleteItems);

                    //var items = new List<AutocompleteItem>();
                    //foreach (var item in config.AutoCompleteItems)
                    //    items.Add(new AutocompleteItem(item) { ImageIndex = AutocompleteIcons.Images.IndexOfKey(config.AutoCompleteImageKey) });

                    //if (config.AutoCompleteImageKey == "" || config.AutoCompleteImageKey == null)
                    //    AutoCompleteItems.LeftPadding = 2;
                    //else AutoCompleteItems.LeftPadding = 18;

                    //AutoCompleteItems.SetAutocompleteItems(items);

                    //ItemsText.AutoCompleteCustomSource = autoCompleteStringCollection;
                    //ItemsText.AutoCompleteSource = AutoCompleteSource.CustomSource;
                    //ItemsText.AutoCompleteMode = AutoCompleteMode.SuggestAppend;

                }

                if (romajiConfig == null)
                {

                    throw new Exception(Properties.Lang.Strings.ErrorInvalidRomajiCustomData);

                }

                DataGridResults.Columns.Add(new DataGridViewColumn()
                {
                    DataPropertyName = "Romaji",
                    HeaderText = Properties.Lang.Strings.ColumnHeaderRomaji,
                    CellTemplate = new DataGridViewTextBoxCell(),
                    Width = 250,
                    Frozen = true,
                    SortMode = DataGridViewColumnSortMode.Automatic,
                }); 
            }

        }

        protected void SetLoadingState(bool isLoading)
        {
            if (isLoading)
            {
                DataGridResults.Visible = false;

                ItemEditorTableLayout.Controls.Remove(DataGridResults);

                ItemEditorTableLayout.Controls.Add(AnimationDots, 0, 2);
                //ItemEditorTableLayout.SetColumnSpan(AnimationDots, 3);

                AnimationDots.Visible = true;
                AnimationDots.Start();
            }
            else
            {
                AnimationDots.Stop();
                AnimationDots.Visible = false;

                ItemEditorTableLayout.Controls.Remove(AnimationDots);

                ItemEditorTableLayout.Controls.Add(DataGridResults, 0, 2);
                ItemEditorTableLayout.SetColumnSpan(DataGridResults, 3);

                DataGridResults.Visible = true;
            }
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void CancelButton_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void TextEditorForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            object result = null;
            List<String> duplicates = new List<String>();

            if (DialogResult == DialogResult.OK)
            {
                if (config != null)
                {
                    if (!config.AllowDuplicateValues)
                    {
                        /*
                        duplicates.AddRange(Validation.ValidateDuplicateStrings(ResetText));

                        if (duplicates.Count > 0)
                        {
                            ApplicationMessage.ShowError(string.Format(Properties.Lang.Strings.ErrorDuplicateEntryDetected, String.Join("\r\n", duplicates)), Properties.Lang.Strings.TitleInvalidValue, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);

                            DialogResult = DialogResult.None;

                            e.Cancel = true;
                        }
                        else
                        {

                        }
                        */
                    }

                    if (ResultText == null)
                    {
                        ApplicationMessage.ShowError(Properties.Lang.Strings.ErrorNullValueNotAllowed, Properties.Lang.Strings.TitleInvalidValue, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);

                        e.Cancel = true;

                        return;
                    }

                    if (ResultText.Contains('|') || ResultText.Contains(','))
                    {
                        ApplicationMessage.ShowError(string.Format(Properties.Lang.Strings.ErrorDisallowedCharacters, String.Join("\r\n", new string[] { "\",\"", "\"|\"" })), Properties.Lang.Strings.TitleInvalidValue, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);

                        e.Cancel = true;
                    }

                    if (config.ResultType == EditorTypeConfig.RESULT_TYPE_STRING)
                    {
                        result = ResultText;
                    }

                    if (config.ResultType == EditorTypeConfig.RESULT_TYPE_STRINGS)
                    {
                        result = ResultText;
                    }

                    config.Result = result;

                    DialogResult = DialogResult.OK;
                }
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            //ItemsText.Lines = ItemsText.Lines.OrderBy(s => s).ToArray();
        }

        private void toolStripButton2_Click(object sender, EventArgs e)
        {

        }

        private void ItemEditorTableLayout_Paint(object sender, PaintEventArgs e)
        {

        }

        private void TextEditorForm_Load(object sender, EventArgs e)
        {

        }

        private void ToolStripTextBoxSearch_KeyUp(object sender, KeyEventArgs e)
        {
            //String itemsText = ItemsText.Text;

            //int occurence = itemsText.IndexOf(ToolStripTextBoxSearch.Text, 0, StringComparison.CurrentCultureIgnoreCase);


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RomajiEditorForm_KeyUp(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.Cancel;
                Close();
            }
        }

        private void ToolStripButtonSearch_Click(object sender, EventArgs e)
        {
            if (ToolStripTextBoxSearch.Text.Length == 0)
            {
                ApplicationMessage.ShowError(Properties.Lang.Strings.ErrorEnterSearchTerm, Properties.Lang.Strings.TitleInvalidSearchTerm, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);
                return;
            }

            DataGridResults.Rows.Clear();

            SetLoadingState(true);

            Task<RomajiResourceResult> fetch = new Task<RomajiResourceResult>(() =>
            {
                RomajiResourceResult result = new RomajiResourceResult();
                List<String> results = new List<String>();

                if (ToolStripTextBoxSearch.Text.Length > 0)
                {
                    var client = new HttpClient();

                    var encoder = UrlEncoder.Default;

                    client.Timeout = TimeSpan.FromSeconds(15); // 15 seconds timeout
                    client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:162.0) Gecko/20100101 Firefox/162.0");
                    //client.DefaultRequestHeaders.Add("Referer", "Win_CBZ");
                    client.DefaultRequestHeaders.Add("Accept", romajiConfig.ContentType);
                    client.DefaultRequestHeaders.Add("Cache-Control", "no-cache");
                    
                    String url = romajiConfig.Url;
                    String search = ToolStripTextBoxSearch.Text;

                    if (romajiConfig.Method == RomajiEditorConfig.MethodGet)
                    {
                        search = encoder.Encode(search);
                        url = url + "?" + romajiConfig.Parameter.Replace("{0}", search);
                    }

                    var method = HttpMethod.Get;

                    switch (romajiConfig.Method)
                    {
                        case RomajiEditorConfig.MethodGet:
                            method = HttpMethod.Get;
                            break;
                        case RomajiEditorConfig.MethodPost:
                            method = HttpMethod.Post;
                            break;
                        default:
                            method = HttpMethod.Get;
                            break;
                    }

                    if (romajiConfig.AuthorizationRequired)
                    {
                        String auth = "";
                        string headerKey = "Authorization";

                        if (romajiConfig.AuthorizationType == RomajiEditorConfig.AuthorizationHeaderBearer)
                        {
                            auth = $"{RomajiEditorConfig.AuthorizationHeaderBearer} {romajiConfig.AccessToken}";
                        }
                        else if (romajiConfig.AuthorizationType == RomajiEditorConfig.AuthorizationHeaderBasic)
                        {
                            var byteArray = Encoding.ASCII.GetBytes($"{romajiConfig.Username}:{romajiConfig.Password}");
                            auth = $"{RomajiEditorConfig.AuthorizationHeaderBasic} {Convert.ToBase64String(byteArray)}";
                        }
                        else if (romajiConfig.AuthorizationType == RomajiEditorConfig.AuthorizationHeaderCustom)
                        {
                            auth = $"{romajiConfig.AccessToken}";
                            if (!string.IsNullOrWhiteSpace(romajiConfig.AuthorizationHeaderKey))
                            {
                                headerKey = romajiConfig.AuthorizationHeaderKey;
                            }
                        }

                        client.DefaultRequestHeaders.Add(headerKey, auth);
                    }

                    var request = new HttpRequestMessage(method, url);

                    if (romajiConfig.Method == RomajiEditorConfig.MethodPost)
                    {
                        var postData = new Dictionary<string, string>
                        {
                            { romajiConfig.Parameter.Split('=')[0], search }
                        };
                        request.Method = HttpMethod.Post;
                        request.Content = new FormUrlEncodedContent(postData);
                    }

                    var resultString = "";

                    try
                    {
                        using (var response = client.Send(request))
                        {
                            using (var stream = response.Content)
                            {
                                using (var reader = new System.IO.StreamReader(stream.ReadAsStream()))
                                {
                                    string responseText = reader.ReadToEnd();

                                    if (response.IsSuccessStatusCode)
                                    {
                                        if (romajiConfig.ContentType == "text/html")
                                        {
                                            var htmlDoc = new HtmlAgilityPack.HtmlDocument();
                                            htmlDoc.LoadHtml(responseText);
                                            var selectedNode = htmlDoc.DocumentNode.SelectSingleNode(HtmlSelectorHelper.GetInstance().CssSelectorToXPath(romajiConfig.HtmlElementSelector));
                                            if (selectedNode != null)
                                            {
                                                resultString = selectedNode.InnerText.Trim();
                                                results.Add(resultString);
                                            }
                                        }
                                        else if (romajiConfig.ContentType == "application/json")
                                        {
                                            using (var jsonDoc = JsonDocument.Parse(responseText))
                                            {
                                                string selector = romajiConfig.HtmlElementSelector?.Trim() ?? string.Empty;
                                                string[] segments = string.IsNullOrEmpty(selector)
                                                    ? Array.Empty<string>()
                                                    : selector.Split('.', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

                                                ExtractJsonValuesByPath(jsonDoc.RootElement, segments, 0, results);
                                            }
                                        }
                                        else if (romajiConfig.ContentType == "application/xml" || romajiConfig.ContentType == "text/xml")
                                        {
                                            var xmlDoc = System.Xml.Linq.XDocument.Parse(responseText);
                                            var selectedElement = xmlDoc.Descendants(romajiConfig.HtmlElementSelector).FirstOrDefault();
                                            if (selectedElement != null)
                                            {
                                                resultString = selectedElement.Value.Trim();
                                                results.Add(resultString);
                                            }
                                        }
                                        else
                                        {
                                            resultString = responseText.Trim();
                                            results.Add(resultString);
                                        }

                                    }
                                    else
                                    {
                                        result.Results = null;
                                        result.StatusMessage = string.Format(Properties.Lang.Strings.ErrorFetchingRomaji, response.ReasonPhrase);

                                    }

                                    result.StatusCode = ((int)response.StatusCode);
                                    result.Results = results;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        result.StatusCode = 500;
                        result.StatusMessage = string.Format(Properties.Lang.Strings.ErrorFetchingRomaji, ex.Message);                      

                        /*
                        handler?.Invoke(null, new GeneralTaskProgressEvent
                        {
                            Type = GeneralTaskProgressEvent.TASK_UPDATE_CHECK,
                            Status = GeneralTaskProgressEvent.TASK_STATUS_RUNNING,
                            Message = $"Error checking for update: {ex.Message} ({url})",
                            Current = completed,
                            Total = urls.Count,
                            InBackground = inBackground,
                            PopGlobalState = false
                        });
                        */
                    }

                    result.Results = results;

                    System.Threading.Thread.Sleep(5);
                }

                return result;
            });

            fetch.ContinueWith((t) =>
            {
                Invoke(new Action(() =>
                {
                    SetLoadingState(false);
                }));

                if (t.Result.StatusCode == 200)
                {
                    if (t.Result.Results.Count > 0)
                    {
                        ResultText = t.Result.Results.First<string>();

                        foreach (var key in t.Result.Results)
                        {

                            Invoke(new Action(() =>
                            {
                                DataGridResults.Rows.Add(key);
                            }));
                        }

                        for (int i = 0; i < DataGridResults.Rows.Count; i++)
                        {
                            Color selectionColor = Theme.GetInstance().AccentColor;

                            if (DataGridResults.Rows[i].Cells[0] is DataGridViewButtonCell)
                            {
                                selectionColor = (Win_CBZSettings.Default.UseAlternatingRowColor && (i + 1) % 2 == 0) ? Color.FromKnownColor(KnownColor.ControlLight) : Color.White;
                            }

                            DataGridResults.Rows[i].Cells[0].Style = new DataGridViewCellStyle()
                            {
                                Font = new Font("Verdana", 9f, FontStyle.Regular),
                                SelectionBackColor = selectionColor,
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                ForeColor = Color.Black,
                                BackColor = (Win_CBZSettings.Default.UseAlternatingRowColor && (i + 1) % 2 == 0) ? Color.FromKnownColor(KnownColor.ControlLight) : Color.White,
                            };
                        }
                    }
                }
                else
                {
                    Invoke(new Action(() =>
                    {
                        ApplicationMessage.ShowError(t.Result.StatusMessage, Properties.Lang.Strings.TitleRomajiFetchError, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);
                    }));
                }
            });

            fetch.Start();
        }

        private static void ExtractJsonValuesByPath(JsonElement current, string[] segments, int index, List<string> results)
        {
            if (index >= segments.Length)
            {
                if (current.ValueKind == JsonValueKind.Array)
                {
                    foreach (JsonElement item in current.EnumerateArray())
                    {
                        ExtractJsonValuesByPath(item, segments, index, results);
                    }
                }
                else if (current.ValueKind != JsonValueKind.Null && current.ValueKind != JsonValueKind.Undefined)
                {
                    string value = current.ValueKind == JsonValueKind.String
                        ? current.GetString()?.Trim()
                        : current.ToString()?.Trim();

                    if (!string.IsNullOrEmpty(value))
                    {
                        results.Add(value);
                    }
                }

                return;
            }

            string segment = segments[index];

            if (current.ValueKind == JsonValueKind.Object)
            {
                if (current.TryGetProperty(segment, out JsonElement next))
                {
                    ExtractJsonValuesByPath(next, segments, index + 1, results);
                }
            }
            else if (current.ValueKind == JsonValueKind.Array)
            {
                if (int.TryParse(segment, out int arrayIndex))
                {
                    if (arrayIndex >= 0 && arrayIndex < current.GetArrayLength())
                    {
                        ExtractJsonValuesByPath(current[arrayIndex], segments, index + 1, results);
                    }
                }
                else
                {
                    foreach (JsonElement item in current.EnumerateArray())
                    {
                        ExtractJsonValuesByPath(item, segments, index, results);
                    }
                }
            }
        }

        private void DataGridResults_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == 0 && e.RowIndex >= 0)
            {
                ResultText = DataGridResults.Rows[e.RowIndex].Cells[0].Value.ToString();
                //DialogResult = DialogResult.OK;
            }
        }
    }
}
