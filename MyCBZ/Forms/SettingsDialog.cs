
using AutocompleteMenuNS;
using SharpCompress.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Media;
using System.Xml.Linq;
using Win_CBZ.Data;
using Win_CBZ.Events;
using Win_CBZ.Extensions;
using Win_CBZ.Helper;
using Win_CBZ.Models;
using static System.Net.Mime.MediaTypeNames;
using Color = System.Drawing.Color;
using Font = System.Drawing.Font;
using Image = System.Drawing.Image;
using Pen = System.Drawing.Pen;

namespace Win_CBZ.Forms
{
    [SupportedOSPlatform("windows")]
    internal partial class SettingsDialog : Form
    {

        public String[] NewDefaults;

        public String[] NewValidTagList;

        public String[] CustomFieldTypesCollection;

        public List<String> ImageFileExtensions;

        public List<String> FilteredFileNames;

        public List<MetaDataFieldType> CustomFieldTypesSettings;


        public String MetaDataFilename;

        public bool ValidateTagsSetting;

        public bool TagValidationIgnoreCase;

        public int ConversionQualityValue;

        public bool WriteXMLPageIndex;

        public bool OmitEmptyXMLTags;

        public int ConversionModeValue;

        public int MetaPageIndexWriteVersion;

        public bool DeleteTempFilesImediately;

        public bool SkipIndexCheck;

        public bool DetectDoublePages;

        public bool CalculateCrc32;

        public string InterpolationMode;

        public string TempPath;

        public bool FilterNewPagesByExt;

        public bool FilterNewPagesSpecificName;

        public bool MetadataGridEditMode;

        public bool MetadataGridEditModeValueCol;

        public int CompressionLevel;

        public bool CompatibilityMode;

        public bool IgnoreErrors;

        public bool RestoreWindowPosition;

        public bool JumpToSelectedPage;

        public bool UseAlternatingRowColor;

        public bool DisableMru;

        public bool LogValidationErrors;

        public int MinSplitPercentageMatch;

        public bool SkipArchiveSubfolders;

        public bool AutoUpdateCheck;

        public int AutoUpdateCheckIntervalType;

        // Appearance settings

        public string AccentColor = Colors.COLOR_GOLD;

        public string ButtonColor = HTMLColor.ToHexColor(SystemColors.ButtonFace);

        public string ButtonHighlightColor = HTMLColor.ToHexColor(SystemColors.ButtonHighlight);

        public string ButtonPressedColor = HTMLColor.ToHexColor(SystemColors.Control);

        public string ButtonBorderColor = HTMLColor.ToHexColor(SystemColors.ControlDark);

        public string ButtonTextColor = HTMLColor.ToHexColor(SystemColors.ControlText);

        public string TextColor = HTMLColor.ToHexColor(SystemColors.ControlText);

        public string InputFieldColor = HTMLColor.ToHexColor(SystemColors.Window);

        public string WindowBackgroundColor = HTMLColor.ToHexColor(SystemColors.Control);

        public string ListBackgroundColor = HTMLColor.ToHexColor(SystemColors.Window);

        public string TabBackgroundColor = HTMLColor.ToHexColor(SystemColors.Window);

        public string SelectionTextColor = HTMLColor.ToHexColor(SystemColors.ControlText);

        public string AlternatingCellColor = HTMLColor.ToHexColor(SystemColors.Control);

        public string CaretColor = HTMLColor.ToHexColor(Color.Black);

        public RomajiEditorConfig RomajiEditorConfig;

        // --------------------

        DataValidation validation;

        private int lastSearchOccurence = 0;

        private int occurence = 0;

        private int nextOccurence = 0;

        private int LastSelectedThemeColorIndex = 0;

        private string colorNameErrorKey = "";

        private string colorNameErrorMessage = "";

        private List<string> errorCategories = new List<string>();

        private List<ThemeColorMapping> ThemeColorMappings = new List<ThemeColorMapping>()
        {
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_ACCENT,
                Label = Properties.Lang.Strings.ThemeLabelAccentColor,
                ColorValue = Colors.COLOR_GOLD,
                Description = Properties.Lang.Strings.ThemeDescAccentColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Highlight),
                Category = "Main",
                ExampleValues = new List<string>() {HTMLColor.ToHexColor(SystemColors.Highlight), Colors.COLOR_GOLD,
                    Colors.COLOR_CRYOLA, Colors.COLOR_TANGERINE,
                    Colors.COLOR_NEON_GREEN, Colors.COLOR_MANGO,
                    Colors.COLOR_GRAPE_LIGHT_PINK, Colors.COLOR_LAVENDAR_PINKISH,
                    Colors.COLOR_SKY_BLUE, Colors.COLOR_BABY_BLUE, Colors.COLOR_BABY_PINK,
                    Colors.COLOR_BANANA_YELLOW, Colors.COLOR_PLUM, "#D33FA4",
                }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_SELECTION_TEXT,
                Label = Properties.Lang.Strings.ThemeLabelSelectionTextColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Window),
                Description = Properties.Lang.Strings.ThemeDescSelectionTextColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Window),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.ControlText), Colors.COLOR_WHITE }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_ALTERNATING_CELL_COLOR,
                Label = Properties.Lang.Strings.ThemeLabelAlternatingCellColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Control),
                Description = Properties.Lang.Strings.ThemeDescAlternatingCellColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Control),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Control), Colors.COLOR_BABY_BLUE, Colors.COLOR_BABY_PINK }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_CARET,
                Label = Properties.Lang.Strings.ThemeLabelCaretColor,
                ColorValue = HTMLColor.ToHexColor(Color.Black),
                Description = Properties.Lang.Strings.ThemeDescCaretColor,
                DefaultValue = HTMLColor.ToHexColor(Color.Black),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(Color.Black), HTMLColor.ToHexColor(SystemColors.Highlight), Colors.COLOR_GOLD, Colors.COLOR_CRYOLA, Colors.COLOR_SKY_BLUE }
            },
            /*
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_WINDOW_BACKGROUND,
                Label = Properties.Lang.Strings.ThemeLabelWindowBackgroundColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Control),
                Description = Properties.Lang.Strings.ThemeDescWindowBackgroundColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Control),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Control), Colors.COLOR_WHITE }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_TEXT,
                Label = Properties.Lang.Strings.ThemeLabelTextColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.ControlText),
                Description = Properties.Lang.Strings.ThemeDescTextColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.ControlText),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.ControlText), Colors.COLOR_DARK_GRAY_TEXT_COLOR }
            },
            */
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_BUTTON,
                Label = Properties.Lang.Strings.ThemeLabelButtonColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Control),
                Description = Properties.Lang.Strings.ThemeDescButtonColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Control),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Control), Colors.COLOR_DARK_GRAY_BUTTON_FACE, Colors.COLOR_WHITE, Colors.COLOR_SKY_BLUE, Colors.COLOR_GOLD }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_BUTTON_TEXT,
                Label = Properties.Lang.Strings.ThemeLabelButtonTextColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.ControlText),
                Description = Properties.Lang.Strings.ThemeDescButtonTextColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.ControlText),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.ControlText), Colors.COLOR_DARK_GRAY_TEXT_COLOR, HTMLColor.ToHexColor(SystemColors.HotTrack), Colors.COLOR_GOLD, Colors.COLOR_TANGERINE }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_BUTTON_HIGHLIGHT,
                Label = Properties.Lang.Strings.ThemeLabelButtonHighlightColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.ButtonHighlight),
                Description = Properties.Lang.Strings.ThemeDescButtonHighlightColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.ButtonHighlight),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Control), Colors.COLOR_WHITE, Colors.COLOR_GOLD }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_BUTTON_PRESSED,
                Label = Properties.Lang.Strings.ThemeLabelButtonPressedColor,
                ColorValue = "#E3E3E3",
                Description = Properties.Lang.Strings.ThemeDescButtonPressedColor,
                DefaultValue = "#E3E3E3",
                Category = "Main",
                ExampleValues = new List<string>() { "#E3E3E3", HTMLColor.ToHexColor(SystemColors.Control), Colors.COLOR_SKY_BLUE, Colors.COLOR_GOLD, Colors.COLOR_TANGERINE }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_BUTTON_BORDER,
                Label = Properties.Lang.Strings.ThemeLabelButtonBorderColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.ControlDark),
                Description = Properties.Lang.Strings.ThemeDescButtonBorderColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.ControlDarkDark),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.ControlDarkDark), HTMLColor.ToHexColor(SystemColors.ControlDark), Colors.COLOR_DARK_GRAY_BUTTON_FACE_ACTIVE, Colors.COLOR_PLUM }
            },
            /*
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_LIST_BACKGROUND,
                Label = Properties.Lang.Strings.ThemeLabelListsBackgroundColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Window),
                Description = Properties.Lang.Strings.ThemeDescListsBackgroundColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Window),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Window), Colors.COLOR_DARK_GRAY_LIST_CONTROL_BG }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_INPUT_FIELD,
                Label = Properties.Lang.Strings.ThemeLabelInputBackgroundColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Window),
                Description = Properties.Lang.Strings.ThemeDescInputBackgroundColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Window),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Window), Colors.COLOR_DARK_GRAY_TEXT_CONTROL_BG }
            },
            new ThemeColorMapping()
            {
                ColorName = Theme.COLOR_NAME_TAB_BACKGROUND,
                Label = Properties.Lang.Strings.ThemeLabelTabPageBackgroundColor,
                ColorValue = HTMLColor.ToHexColor(SystemColors.Window),
                Description = Properties.Lang.Strings.ThemeDescTabPageBackgroundColor,
                DefaultValue = HTMLColor.ToHexColor(SystemColors.Window),
                Category = "Main",
                ExampleValues = new List<string>() { HTMLColor.ToHexColor(SystemColors.Window), Colors.COLOR_DARK_GRAY_ACTIVE_TAB }
            },
           */
        };

        private List<RomajiEditorConfig> RomajiServicesConfigs = new List<RomajiEditorConfig>()
        {
            new RomajiEditorConfig()
            {
                Label = "romajidesu.com",
                Url = "https://www.romajidesu.com/romaji_kana",
                Method = RomajiEditorConfig.MethodGet,
                Parameter = "text={0}",
                Description = Properties.Lang.Strings.RomajiServiceDefaultDescription,
                ContentType = "text/html",
                HtmlElementSelector = "#main-content .page-read dl div:nth-child(3) dd span",
                AuthorizationRequired = false,
            },
            new RomajiEditorConfig()
            {
                Label = "<Custom>",
                Url = "",
                Method = RomajiEditorConfig.MethodPost,
                Parameter = "q={0}",
                Description = Properties.Lang.Strings.RomajiServiceCustomDescription,
                ContentType = "application/json",
                HtmlElementSelector = "romaji",
                AuthorizationRequired = false,
            }
        };

        public SettingsDialog()
        {
            InitializeComponent();

            MetaDataConfigTabControl.Dock = DockStyle.Fill;
            ImageProcessingTabControl.Dock = DockStyle.Fill;
            AppSettingsTabControl.Dock = DockStyle.Fill;
            CBZSettingsTabControl.Dock = DockStyle.Fill;
            UpdatesTabControl.Dock = DockStyle.Fill;
            AppearanceTabControl.Dock = DockStyle.Fill;
            EditorSettingsTabControl.Dock = DockStyle.Fill;
            PrivacyTabControl.Dock = DockStyle.Fill;

            MetaDataConfigTabControl.Visible = true;
            ImageProcessingTabControl.Visible = false;
            AppSettingsTabControl.Visible = false;
            CBZSettingsTabControl.Visible = false;
            UpdatesTabControl.Visible = false;
            AppearanceTabControl.Visible = false;
            EditorSettingsTabControl.Visible = false;
            PrivacyTabControl.Visible = false;




            // Load settings  ------------------------

            CustomFieldTypesSettings = new List<MetaDataFieldType>();
            ImageFileExtensions = new List<String>();
            FilteredFileNames = new List<String>();

            if (Win_CBZSettings.Default.CustomDefaultProperties != null)
            {
                NewDefaults = Win_CBZSettings.Default.CustomDefaultProperties.OfType<String>().ToArray();
            }

            if (Win_CBZSettings.Default.ImageExtenstionList != null)
            {
                string[] exts = Win_CBZSettings.Default.ImageExtenstionList.Split('|').Where(s => s.Length > 0).ToArray<string>();
                ImageFileExtensions.AddRange(exts);
            }

            if (Win_CBZSettings.Default.FilteredFilenamesList != null)
            {
                string[] exts = Win_CBZSettings.Default.FilteredFilenamesList.Split('|').Where(s => s.Length > 0).ToArray<string>();
                FilteredFileNames.AddRange(exts);
            }

            if (Win_CBZSettings.Default.ValidKnownTags != null)
            {
                NewValidTagList = Win_CBZSettings.Default.ValidKnownTags.OfType<String>().ToArray();
            }

            AutoUpdateCheck = Win_CBZSettings.Default.AutoUpdate;
            AutoUpdateCheckIntervalType = Win_CBZSettings.Default.AutoupdateType;

            ConversionQualityValue = Win_CBZSettings.Default.ImageConversionQuality;
            ConversionModeValue = Win_CBZSettings.Default.ImageConversionMode;

            ValidateTagsSetting = Win_CBZSettings.Default.ValidateTags;
            TagValidationIgnoreCase = Win_CBZSettings.Default.TagValidationIgnoreCase;

            MetaPageIndexWriteVersion = Win_CBZSettings.Default.MetaDataPageIndexVersionToWrite;

            MetaDataFilename = Win_CBZSettings.Default.MetaDataFilename;

            OmitEmptyXMLTags = Win_CBZSettings.Default.OmitEmptyXMLTags;

            DetectDoublePages = Win_CBZSettings.Default.DetectDoublePages;

            DeleteTempFilesImediately = Win_CBZSettings.Default.AutoDeleteTempFiles;
            SkipIndexCheck = Win_CBZSettings.Default.SkipIndexCheck;
            CalculateCrc32 = Win_CBZSettings.Default.CalculateHash;

            InterpolationMode = Win_CBZSettings.Default.InterpolationMode;
            WriteXMLPageIndex = Win_CBZSettings.Default.WriteXmlPageIndex;

            MetadataGridEditMode = Win_CBZSettings.Default.MetadataGridInstantEditMode;
            MetadataGridEditModeValueCol = Win_CBZSettings.Default.MetadataGridInstantEditModeValueCol;

            TempPath = Win_CBZSettings.Default.TempFolderPath;
            FilterNewPagesByExt = Win_CBZSettings.Default.FilterByExtension;
            FilterNewPagesSpecificName = Win_CBZSettings.Default.FilterSpecificFilenames;

            CompressionLevel = Win_CBZSettings.Default.CompressionLevel;
            CompatibilityMode = Win_CBZSettings.Default.CompatMode;
            IgnoreErrors = Win_CBZSettings.Default.IgnoreErrorsOnSave;

            SkipArchiveSubfolders = Win_CBZSettings.Default.SkipFilesInSubDirectories;

            JumpToSelectedPage = Win_CBZSettings.Default.JumpToPage;
            UseAlternatingRowColor = Win_CBZSettings.Default.UseAlternatingRowColor;
            DisableMru = Win_CBZSettings.Default.DisableMru;

            RestoreWindowPosition = Win_CBZSettings.Default.RestoreWindowLayout;
            LogValidationErrors = Win_CBZSettings.Default.LogValidationErrors;

            AccentColor = Win_CBZSettings.Default.AccentColor;
            SelectionTextColor = Win_CBZSettings.Default.SelectionTextColor;
            ButtonHighlightColor = Win_CBZSettings.Default.ButtonHighlightColor;
            ButtonBorderColor = Win_CBZSettings.Default.ButtonBorderColor;
            ButtonColor = Win_CBZSettings.Default.ButtonColor;
            ButtonTextColor = Win_CBZSettings.Default.ButtonTextColor;
            ButtonPressedColor = Win_CBZSettings.Default.ButtonPressedColor;
            AlternatingCellColor = Win_CBZSettings.Default.AlternatingCellColor;
            CaretColor = Win_CBZSettings.Default.CaretColor;

            string[] romajiConfigXml = Win_CBZSettings.Default.RomajiEditorConfig != null
                ? Win_CBZSettings.Default.RomajiEditorConfig.OfType<string>().ToArray()
                : Array.Empty<string>();

            RomajiEditorConfig = ConfigObjectHelper.GetInstance().GetEditorConfig<RomajiEditorConfig>(romajiConfigXml);

            MinSplitPercentageMatch = Win_CBZSettings.Default.SplitMinPercentageMatch;

            if (RomajiEditorConfig != null && RomajiEditorConfig.Label == "<Custom>")
            {
                RomajiEditorConfig customConfig = RomajiServicesConfigs.FirstOrDefault(c => c.Label == "<Custom>");
                if (customConfig != null)
                {
                    customConfig.Url = RomajiEditorConfig.Url;
                    customConfig.Method = RomajiEditorConfig.Method;
                    customConfig.Parameter = RomajiEditorConfig.Parameter;
                    customConfig.Description = RomajiEditorConfig.Description;
                    customConfig.ContentType = RomajiEditorConfig.ContentType;
                    customConfig.HtmlElementSelector = RomajiEditorConfig.HtmlElementSelector;
                    customConfig.AuthorizationRequired = RomajiEditorConfig.AuthorizationRequired;
                    customConfig.AuthorizationType = RomajiEditorConfig.AuthorizationType;
                    customConfig.AuthorizationHeaderKey = RomajiEditorConfig.AuthorizationHeaderKey;
                    customConfig.AccessToken = RomajiEditorConfig.AccessToken;
                    customConfig.Username = RomajiEditorConfig.Username;
                    customConfig.Password = RomajiEditorConfig.Password;
                }
            }

            /*
             
            WindowBackgroundColor = Win_CBZSettings.Default.WindowBackgroundColor;
            InputFieldColor = Win_CBZSettings.Default.InputFieldColor;
             */


            //ListBackgroundColor = Win_CBZSettings.Default.ListBackgroundColor;           
            //TabBackgroundColor = Win_CBZSettings.Default.TabBackgroundColor;
            //TextColor = Win_CBZSettings.Default.TextColor;
            //SelectionTextColor = Win_CBZSettings.Default.SelectionTextColor;

            //CustomFieldTypesCollection = Win_CBZSettings.Default.CustomMetadataFields.OfType<String>().ToArray();

            CustomFieldTypesSettings = MetaDataFieldConfig.GetInstance().GetAllTypes();

            if (WriteXMLPageIndex == false)
            {
                CompatibilityMode = true;
                CheckBoxCompatibilityMode.Enabled = false;
            }

            //----------------------------------------

            foreach (ThemeColorMapping mapping in ThemeColorMappings)
            {
                switch (mapping.ColorName)
                {
                    case Theme.COLOR_NAME_ACCENT:
                        mapping.ColorValue = Win_CBZSettings.Default.AccentColor;
                        break;

                    case Theme.COLOR_NAME_SELECTION_TEXT:
                        mapping.ColorValue = Win_CBZSettings.Default.SelectionTextColor;
                        break;

                    case Theme.COLOR_NAME_ALTERNATING_CELL_COLOR:
                        mapping.ColorValue = Win_CBZSettings.Default.AlternatingCellColor;
                        break;

                    case Theme.COLOR_NAME_CARET:
                        mapping.ColorValue = Win_CBZSettings.Default.CaretColor;
                        break;

                    case Theme.COLOR_NAME_BUTTON:
                        mapping.ColorValue = Win_CBZSettings.Default.ButtonColor;
                        break;

                    case Theme.COLOR_NAME_BUTTON_HIGHLIGHT:
                        mapping.ColorValue = Win_CBZSettings.Default.ButtonHighlightColor;
                        break;

                    case Theme.COLOR_NAME_BUTTON_BORDER:
                        mapping.ColorValue = Win_CBZSettings.Default.ButtonBorderColor;
                        break;

                    case Theme.COLOR_NAME_BUTTON_TEXT:
                        mapping.ColorValue = Win_CBZSettings.Default.ButtonTextColor;
                        break;

                    case Theme.COLOR_NAME_BUTTON_PRESSED:
                        mapping.ColorValue = Win_CBZSettings.Default.ButtonPressedColor;
                        break;
                        /*    
                        case Theme.COLOR_NAME_LIST_BACKGROUND:
                            mapping.ColorValue = Win_CBZSettings.Default.ListBackgroundColor;
                            break;

                        case Theme.COLOR_NAME_TAB_BACKGROUND:
                            mapping.ColorValue = Win_CBZSettings.Default.TabBackgroundColor;
                            break;

                        case Theme.COLOR_NAME_TEXT:
                            mapping.ColorValue = Win_CBZSettings.Default.TextColor;
                            break;

                        case Theme.COLOR_NAME_WINDOW_BACKGROUND:
                            mapping.ColorValue = Win_CBZSettings.Default.WindowBackgroundColor;
                            break;

                        case Theme.COLOR_NAME_INPUT_FIELD:
                            mapping.ColorValue = Win_CBZSettings.Default.InputFieldColor;
                            break;
                        */

                }

            }

            Theme.GetInstance().Copy()
                .ApplyThemeGeneral(this)
                .ApplyThemeDataGrid(CustomFieldsDataGrid)
                .ApplyThemeTab(MetaDataConfigTabControl)
                .ApplyThemeTab(ImageProcessingTabControl)
                .ApplyThemeTab(AppSettingsTabControl)
                .ApplyThemeTab(CBZSettingsTabControl)
                .ApplyThemeTab(UpdatesTabControl)
                .ApplyThemeTab(AppearanceTabControl)
                .ApplyThemeTab(EditorSettingsTabControl)
                .ApplyThemeTab(PrivacyTabControl)
                .ApplyTheme(SettingsTablePanel.Controls)
                .ApplyTheme(MetadataDefaultsTable.Controls)
                .ApplyTheme(TableLayoutColorSettings.Controls)
                .ApplyTheme(CustomFieldTypesTablePanel.Controls)
                .ApplyTheme(EssentialTableLayoutPanel.Controls);

            ThemeColorsListbox.Items.Clear();

            foreach (ThemeColorMapping mapping in ThemeColorMappings)
            {
                ThemeColorsListbox.Items.Add(mapping);
            }

            foreach (RomajiEditorConfig cfg in RomajiServicesConfigs)
            {
                ComboBoxRomajiServices.Items.Add(cfg);
            }

            ComboBoxRomajiServices.SelectedIndex = ComboBoxRomajiServices.Items.IndexOf(RomajiServicesConfigs.FirstOrDefault(c => c.Label == RomajiEditorConfig?.Label, RomajiServicesConfigs[0]));

            // ----------------------------------------

            CheckboxAutoUpdate.Checked = AutoUpdateCheck;
            ComboBoxAutoUpdateInterval.SelectedIndex = AutoUpdateCheckIntervalType;

            ValidTags.Lines = NewValidTagList;
            CustomDefaultKeys.Lines = NewDefaults;

            CheckBoxValidateTags.Checked = ValidateTagsSetting;
            CheckBoxTagValidationIgnoreCase.Checked = !TagValidationIgnoreCase;

            ComboBoxPageIndexVersionWrite.SelectedIndex = MetaPageIndexWriteVersion - 1;
            ComboBoxConvertPages.SelectedIndex = ConversionModeValue;
            ImageQualityTrackBar.Value = ConversionQualityValue;

            CheckBoxPruneEmplyTags.Checked = OmitEmptyXMLTags;
            CheckBoxSkipIndexCheck.Checked = SkipIndexCheck;
            CheckBoxCalculateCrc.Checked = CalculateCrc32;
            CheckBoxJumpToPage.Checked = JumpToSelectedPage;
            CheckBoxUseAlternatingRowColor.Checked = UseAlternatingRowColor;
            CheckBoxDisableMru.Checked = DisableMru;

            CheckboxDetectDoublePages.Checked = DetectDoublePages;

            ComboBoxFileName.Text = MetaDataFilename;
            CheckboxAlwaysInEditMode.Checked = MetadataGridEditMode;
            CheckBoxEditModeOnlyValueCol.Checked = MetadataGridEditModeValueCol;
            CheckBoxWriteIndex.Checked = WriteXMLPageIndex;

            ComboBoxCompressionLevel.SelectedIndex = CompressionLevel;
            CheckBoxCompatibilityMode.Checked = CompatibilityMode;
            CheckBoxIgnoreErrorsOnSave.Checked = IgnoreErrors;

            CheckBoxSkipSubfolders.Checked = SkipArchiveSubfolders;

            CheckBoxSaveWindowLayout.Checked = RestoreWindowPosition;
            CheckBoxLogValidationErrors.Checked = LogValidationErrors;

            TextBoxSplitMinPercentage.Text = MinSplitPercentageMatch.ToString();

            FilterNewPagesByExtCheckBox.Checked = FilterNewPagesByExt;
            CheckboxFilterFilenames.Checked = FilterNewPagesSpecificName;

            CheckBoxDeleteTempFiles.Checked = DeleteTempFilesImediately;

            if (ComboBoxInterpolationModes.Items.IndexOf(InterpolationMode) > -1)
            {
                ComboBoxInterpolationModes.SelectedIndex = ComboBoxInterpolationModes.Items.IndexOf(InterpolationMode);
            }
            else
            {
                try
                {
                    ComboBoxInterpolationModes.SelectedIndex = int.Parse(InterpolationMode);
                }
                catch
                {
                    ComboBoxInterpolationModes.SelectedIndex = 0;
                }

            }


            TextBoxTempPath.Text = TempPath;

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "Name",
                HeaderText = Properties.Lang.Strings.ColumnHeaderKeyName,
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 100,
                Frozen = true,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "Type",
                HeaderText = Properties.Lang.Strings.ColumnHeaderFieldType,
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 120,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "Editor",
                HeaderText = Properties.Lang.Strings.ColumnHeaderEditor,
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 120,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "Items",
                HeaderText = Properties.Lang.Strings.ColumnHeaderItemsAutocomplete,
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 140,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "AutocompleteIcon",
                HeaderText = Properties.Lang.Strings.ColumnHeaderIcontype,
                ToolTipText = Properties.Lang.Strings.ToolTipAutocompleteIcon,
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 70,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "MultiValued",
                HeaderText = Properties.Lang.Strings.ColumnHeaderMultiValued,
                ToolTipText = Properties.Lang.Strings.ToolTipMultiValuedField,
                CellTemplate = new DataGridViewCheckBoxCell(),
                Width = 30,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "ValueSeparator",
                HeaderText = Properties.Lang.Strings.ColumnHeaderValueSeparator,
                ToolTipText = Properties.Lang.Strings.ToolTipMultiValuedSeparator,
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 70,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "AutoAddNew",
                HeaderText = "[+]",
                ToolTipText = Properties.Lang.Strings.ToolTipAutoUpdateItemList,
                CellTemplate = new DataGridViewCheckBoxCell(),
                Width = 30,
                SortMode = DataGridViewColumnSortMode.Automatic,
            });

            CustomFieldsDataGrid.Columns.Add(new DataGridViewColumn()
            {
                DataPropertyName = "",
                HeaderText = "",
                CellTemplate = new DataGridViewTextBoxCell(),
                Width = 30,
                SortMode = DataGridViewColumnSortMode.NotSortable,
                Resizable = DataGridViewTriState.False,


            });

            PopulateFieldTypeEditor();

            validation = new DataValidation();

            DialogResult = DialogResult.Cancel;
        }

        private void PopulateFieldTypeEditor()
        {

            CustomFieldsDataGrid.Rows.Clear();
            foreach (MetaDataFieldType type in CustomFieldTypesSettings)
            {

                CustomFieldsDataGrid.Rows.Add(type.Name, type.FieldType, type.EditorType, type.Options, type.AutoCompleteImageKey, type.MultiValued, type.MultiValueSeparator, type.AutoUpdate);
            }


            for (int i = 0; i < CustomFieldsDataGrid.RowCount; i++)
            {
                CustomFieldsDataGrid.Rows[i].Cells[6].ReadOnly = true;

                foreach (MetaDataFieldType type in CustomFieldTypesSettings)
                {
                    var key = CustomFieldsDataGrid.Rows[i].Cells[0].Value;
                    if (key != null)
                    {
                        if (type.Name == key.ToString())
                        {
                            int selectedIndex = Array.IndexOf(MetaDataFieldType.FieldTypes, type.FieldType);

                            // Keyname
                            DataGridViewTextBoxCell tb = new DataGridViewTextBoxCell();
                            tb.Value = type.Name;
                            tb.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                BackColor = Color.White,
                                Font = CustomFieldsDataGrid.DefaultCellStyle.Font
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[0] = tb;

                            // FieldType
                            DataGridViewComboBoxCell cc = new DataGridViewComboBoxCell();
                            cc.Items.AddRange(MetaDataFieldType.FieldTypes);
                            cc.Value = type.FieldType; // selectedIndex > -1 ? selectedIndex : 0;
                            cc.Tag = MetaDataFieldType.MakeComboBoxField("", "");    //new EditorTypeConfig("ComboBox", "String", "", " ", false);
                            cc.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                            cc.DisplayStyleForCurrentCellOnly = false;
                            cc.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                BackColor = Color.White,
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[1] = cc;

                            // Editor type
                            cc = new DataGridViewComboBoxCell();
                            cc.Items.AddRange(EditorTypeConfig.Editors);
                            cc.Value = type.EditorType; // selectedIndex > -1 ? selectedIndex : 0;
                            cc.Tag = MetaDataFieldType.MakeComboBoxField("", ""); //new EditorTypeConfig("ComboBox", "String", "", " ", false);
                            cc.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                            cc.DisplayStyleForCurrentCellOnly = false;
                            cc.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                BackColor = Color.White,
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[2] = cc;

                            // AutoComplete Options
                            tb = new DataGridViewTextBoxCell();
                            tb.Value = type.Options;
                            tb.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                //BackColor = Color.White,
                                Font = CustomFieldsDataGrid.DefaultCellStyle.Font
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[3] = tb;

                            if (type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE ||
                                type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX)
                            {
                                DataGridViewComboBoxCell ci = new DataGridViewComboBoxCell();
                                int maxIndex = AutocompleteIcons.Images.Keys.Count - 1;
                                ci.Items.Add("");
                                foreach (string imgKey in AutocompleteIcons.Images.Keys)
                                {
                                    ci.Items.Add(imgKey.ToString());
                                }

                                ci.Value = type.AutoCompleteImageKey.ToString(); // selectedIndex > -1 ? selectedIndex : 0;
                                                                                 //ci.Tag = MetaDataFieldType.MakeComboBoxField("", "");    //new EditorTypeConfig("ComboBox", "String", "", " ", false);
                                ci.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                                ci.DisplayStyleForCurrentCellOnly = false;
                                ci.Style = new DataGridViewCellStyle()
                                {
                                    SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                    SelectionBackColor = Theme.GetInstance().AccentColor,
                                    //BackColor = Color.White,
                                };
                                ci.Tag = MetaDataFieldType.MakeComboBoxField("", "");

                                CustomFieldsDataGrid.Rows[i].Cells[4].ReadOnly = false;
                                CustomFieldsDataGrid.Rows[i].Cells[4] = ci;
                            }
                            else
                            {
                                CustomFieldsDataGrid.Rows[i].Cells[4].ReadOnly = true;
                                CustomFieldsDataGrid.Rows[i].Cells[4].Value = "";
                            }

                            DataGridViewCheckBoxCell cb = new DataGridViewCheckBoxCell();
                            cb.Value = type.MultiValued;

                            if (type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX)
                            {
                                cb.Value = false;

                            }

                            cb.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                //BackColor = Color.White,
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[5] = cb;

                            bool disable =
                                type.EditorType == EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR ||
                                type.EditorType == EditorTypeConfig.EDITOR_TYPE_TAG_EDITOR ||
                                type.EditorType == EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR ||
                                type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX;

                            if (type.MultiValued)
                            {
                                if (type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX)
                                {
                                    CustomFieldsDataGrid.Rows[i].Cells[5].Value = false;
                                }
                            }

                            CustomFieldsDataGrid.Rows[i].Cells[5].ReadOnly = disable;

                            tb = new DataGridViewTextBoxCell();
                            tb.Value = type.MultiValueSeparator;

                            tb.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                //BackColor = Color.White,
                                Font = CustomFieldsDataGrid.DefaultCellStyle.Font
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[6] = tb;
                            CustomFieldsDataGrid.Rows[i].Cells[6].ReadOnly = !type.MultiValued;

                            cb = new DataGridViewCheckBoxCell();
                            cb.Value = type.AutoUpdate;
                            cb.Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                SelectionBackColor = Theme.GetInstance().AccentColor,
                                //BackColor = Color.White,
                                Font = CustomFieldsDataGrid.DefaultCellStyle.Font
                            };

                            CustomFieldsDataGrid.Rows[i].Cells[7] = cb;

                            if (type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX ||
                                type.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE)
                            {
                                DataGridViewButtonCell bc = new DataGridViewButtonCell
                                {
                                    Value = "...",
                                    Tag = new EditorTypeConfig(EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR, EditorTypeConfig.RESULT_TYPE_STRING, ",", "", false),
                                    Style = new DataGridViewCellStyle()
                                    {
                                        SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                                        SelectionBackColor = Theme.GetInstance().AccentColor,
                                        Font = CustomFieldsDataGrid.DefaultCellStyle.Font   
                                    }
                                };

                                CustomFieldsDataGrid.Rows[i].Cells[8] = bc;
                            }
                            else
                            {
                                CustomFieldsDataGrid.Rows[i].Cells[8].ReadOnly = true;
                            }

                            if (type.EditorType == EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR)
                            {
                                string[] variables = Win_CBZSettings.Default.RenamerPlaceholders.OfType<String>().ToArray();

                                DataGridViewButtonCell bc = new DataGridViewButtonCell
                                {
                                    Value = "...",
                                    Tag = new EditorTypeConfig(EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR, EditorTypeConfig.RESULT_TYPE_STRING, "", "", false, variables)
                                };
                                CustomFieldsDataGrid.Rows[i].Cells[8] = bc;

                            }
                        }
                    }
                }
            }
        }

        private void ButtonCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
        }

        private void ButtonOk_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.OK;
        }

        private void SettingsDialog_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (DialogResult == DialogResult.OK)
            {
                //errorCategories.Clear();
                colorNameErrorKey = "";

                Program.ProjectModel.MetaData.CustomDefaultProperties = new List<String>(CustomDefaultKeys.Lines.ToArray<String>());
                try
                {
                    Program.ProjectModel.MetaData.MakeDefaultKeys(Program.ProjectModel.MetaData.CustomDefaultProperties);

                    Program.ProjectModel.MetaData.ValidateDefaults();

                    string defaultKeys = String.Join("", Program.ProjectModel.MetaData.GetDefaultEntries().Select(k => k.Key).ToArray());
                    if (!Regex.IsMatch(defaultKeys, @"^[a-z]+$", RegexOptions.IgnoreCase))
                    {
                        MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, Properties.Lang.Strings.LogValidationDefaultMetaKeysAlpha);

                        throw new MetaDataValidationException("", defaultKeys, "CustomDefaultKeys", Properties.Lang.Strings.ValidationDefaultMetaKeysAlpha, true, false);
                    }

                    if (CheckBoxValidateTags.Checked)
                    {
                        List<String> test = new List<String>(ValidTags.Lines);
                        String[] duplicateTags = validation.ValidateDuplicateStrings(test.ToArray());
                        if (duplicateTags.Length > 0)
                        {
                            //ApplicationMessage.ShowWarning("Validateion Error! Duplicate Tags [" + duplicateTags.Select(r => r + ", ") + "] not allowed!", "Validation Error", ApplicationMessage.DialogType.MT_WARNING, ApplicationMessage.DialogButtons.MB_OK);
                            MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, string.Format(Properties.Lang.Strings.LogValidationDuplicateTags, String.Join(",", duplicateTags)));

                            throw new MetaDataValidationException("", ValidTags.Text, "ValidTags", string.Format(Properties.Lang.Strings.ValidationDuplicateTags, String.Join(",", duplicateTags)));
                        }
                    }

                    if (ComboBoxFileName.Text.Length == 0)
                    {
                        throw new MetaDataValidationException("", ComboBoxFileName.Text, "ComboBoxFileName", Properties.Lang.Strings.ValidationEmptyMetadataFilename);
                    }
                    else
                    {

                    }

                    int rowIndex = 0;
                    int checkRowÍndex = 0;
                    foreach (MetaDataFieldType t in CustomFieldTypesSettings)
                    {
                        if (t.Name.Length == 0)
                        {
                            throw new MetaDataValidationException("", t.Name, "CustomFieldsDataGrid." + rowIndex.ToString(), Properties.Lang.Strings.ValidationEmptyMetadataEditorKey);
                        }

                        if (!Regex.IsMatch(t.Name, @"^[a-z]+$", RegexOptions.IgnoreCase))
                        {
                            MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, Properties.Lang.Strings.LogValidationDefaultMetaKeysAlpha);

                            throw new MetaDataValidationException("", t.Name, "CustomFieldsDataGrid." + rowIndex.ToString(), Properties.Lang.Strings.ValidationMetadataEditorKeyAlpha, true, false);
                        }

                        int checkedRows = 0;
                        foreach (DataGridViewRow row in CustomFieldsDataGrid.Rows)
                        {
                            if (row.Cells[0].Value != null)
                            {
                                if (row.Cells[0].Value.ToString() == t.Name)
                                {
                                    checkedRows++;
                                }
                            }

                            if (checkedRows > 1)
                            {
                                throw new MetaDataValidationException("", t.Name, "CustomFieldsDataGrid." + checkRowÍndex.ToString(), Properties.Lang.Strings.ValidationDuplicateMetadataEditorKey);
                            }

                            checkRowÍndex++;
                        }

                        rowIndex++;
                    }

                    if (TextBoxTempPath.Text.Length == 0)
                    {
                        throw new MetaDataValidationException("", TextBoxTempPath.Text, "TextBoxTempPath", Properties.Lang.Strings.ValidationEmptyTempPath);
                    }

                    if (!System.IO.Directory.Exists(PathHelper.ResolvePath(TextBoxTempPath.Text)))
                    {
                        throw new MetaDataValidationException("", TextBoxTempPath.Text, "TextBoxTempPath", string.Format(Properties.Lang.Strings.ValidationTempPathNotExists, PathHelper.ResolvePath(TextBoxTempPath.Text)));
                    }

                    if (FilterNewPagesByExtCheckBox.Checked && ImageFileExtensions.Count == 0)
                    {
                        throw new MetaDataValidationException("", "", "FilterNewPagesByExtCheckBox", Properties.Lang.Strings.ValidationNoImageExtensions);
                    }

                    ImageFileExtensions.ForEach(ext =>
                    {
                        if (ext.Length == 0)
                        {
                            throw new MetaDataValidationException("", ext, "ExtensionList", Properties.Lang.Strings.ValidationEmptyImageExtension);
                        }

                        if (!Regex.IsMatch(ext, @"^[a-z0-9]+$", RegexOptions.IgnoreCase))
                        {
                            //MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, "Validateion Error! Image-Extensions must contain only values between ['a-zA-Z0-9']");
                            throw new MetaDataValidationException("", ext, "ExtensionList", Properties.Lang.Strings.ValidationImageExtensionAlphaNum, true, false);
                        }
                    });

                    FilteredFileNames.ForEach(name =>
                    {
                        if (name.Length == 0)
                        {
                            throw new MetaDataValidationException("", name, "FilenameList", Properties.Lang.Strings.ValidationEmptyFilteredFilename);
                        }

                        if (Regex.IsMatch(name, @"^[+|;\\]+", RegexOptions.IgnoreCase))
                        {
                            //MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, "Validateion Error! Filtered-Filenames must not contain ['|\\+;']");
                            throw new MetaDataValidationException("", name, "FilenameList", Properties.Lang.Strings.ValidationFilteredFilenameChars, true, false);
                        }
                    });

                    if (TextBoxRomajiServiceUrl.Text.Length == 0)
                    {
                        throw new MetaDataValidationException("", TextBoxRomajiServiceUrl.Text, "TextBoxRomajiServiceUrl", string.Format(Properties.Lang.Strings.ValidationUrlEmpty, TextBoxRomajiServiceUrl.Text));

                    }

                    if (!Regex.IsMatch(TextBoxRomajiServiceUrl.Text, @"^(http|https){1}(\:\/\/){1}(.*)+$", RegexOptions.IgnoreCase))
                    {
                        throw new MetaDataValidationException("", TextBoxRomajiServiceUrl.Text, "TextBoxRomajiServiceUrl", string.Format(Properties.Lang.Strings.ValidationUrlInvalid, TextBoxRomajiServiceUrl.Text), true, false);
                    }

                    if (TextBoxRomajiServiceParameter.Text.IndexOf("{0}") < 0)
                    {
                        throw new MetaDataValidationException("", TextBoxRomajiServiceParameter.Text, "TextBoxRomajiServiceParameter", string.Format(Properties.Lang.Strings.ValidationParameterPlaceholderMissing, "{0}", TextBoxRomajiServiceParameter.Text), true, false);

                    }

                    foreach (ThemeColorMapping mapping in ThemeColorMappings)
                    {
                        if (!Regex.IsMatch(mapping.ColorValue, @"^(\#{1}[0-9ABCDEF]{6})$"))
                        {
                            throw new MetaDataValidationException(mapping.ColorName, mapping.ColorValue, "TextboxSelectedThemeColorValue", string.Format(Properties.Lang.Strings.ValidationColorValueInvalid, mapping.ColorName, mapping.ColorValue), true, false);

                        }
                    }

                    if (CheckBoxDisableMru.Checked && 
                        !Win_CBZSettings.Default.DisableMru && 
                        Win_CBZSettings.Default.MruFiles != null && 
                        Win_CBZSettings.Default.MruFiles.Count > 0)
                    {
                        DialogResult mruWarningResult = ApplicationMessage.ShowConfirmation(
                            Properties.Lang.Strings.WarningDisableMruConfirm,
                            Properties.Lang.Strings.TitleDisableMruWarning,
                            ApplicationMessage.DialogType.MT_WARNING,
                            ApplicationMessage.DialogButtons.MB_YES | ApplicationMessage.DialogButtons.MB_NO);

                        if (mruWarningResult != DialogResult.Yes)
                        {
                            DialogResult = DialogResult.Cancel;
                            e.Cancel = true;
                            return;
                        }
                    }

                    // -------------- DANGER!  All validation goes above this line --------------------


                    if (Win_CBZSettings.Default.CustomDefaultProperties != null)
                    {
                        Win_CBZSettings.Default.CustomDefaultProperties.Clear();
                    }
                    else
                    {
                        Win_CBZSettings.Default.CustomDefaultProperties = new StringCollection();
                    }

                    if (Win_CBZSettings.Default.ValidKnownTags != null)
                    {
                        Win_CBZSettings.Default.ValidKnownTags.Clear();
                    }
                    else
                    {
                        Win_CBZSettings.Default.ValidKnownTags = new StringCollection();
                    }

                    NewDefaults = CustomDefaultKeys.Lines.ToArray<String>();
                    NewValidTagList = ValidTags.Lines.ToArray<String>();
                    ValidateTagsSetting = CheckBoxValidateTags.Checked;
                    TagValidationIgnoreCase = !CheckBoxTagValidationIgnoreCase.Checked;
                    ConversionModeValue = ComboBoxConvertPages.SelectedIndex;
                    ConversionQualityValue = ImageQualityTrackBar.Value;
                    MetaDataFilename = ComboBoxFileName.Text;
                    MetaPageIndexWriteVersion = ComboBoxPageIndexVersionWrite.SelectedIndex + 1;
                    OmitEmptyXMLTags = CheckBoxPruneEmplyTags.Checked;

                    DetectDoublePages = CheckboxDetectDoublePages.Checked;

                    DeleteTempFilesImediately = CheckBoxDeleteTempFiles.Checked;
                    SkipIndexCheck = CheckBoxSkipIndexCheck.Checked;
                    CalculateCrc32 = CheckBoxCalculateCrc.Checked;
                    JumpToSelectedPage = CheckBoxJumpToPage.Checked;
                    UseAlternatingRowColor = CheckBoxUseAlternatingRowColor.Checked;
                    DisableMru = CheckBoxDisableMru.Checked;

                    InterpolationMode = ComboBoxInterpolationModes.SelectedItem.ToString();// ComboBoxInterpolationModes.SelectedIndex;
                    TempPath = TextBoxTempPath.Text;

                    FilterNewPagesByExt = FilterNewPagesByExtCheckBox.Checked;
                    FilterNewPagesSpecificName = CheckboxFilterFilenames.Checked;

                    MetadataGridEditMode = CheckboxAlwaysInEditMode.Checked;
                    MetadataGridEditModeValueCol = CheckBoxEditModeOnlyValueCol.Checked;
                    WriteXMLPageIndex = CheckBoxWriteIndex.Checked;

                    CompressionLevel = ComboBoxCompressionLevel.SelectedIndex;
                    CompatibilityMode = CheckBoxCompatibilityMode.Checked;
                    IgnoreErrors = CheckBoxIgnoreErrorsOnSave.Checked;

                    SkipArchiveSubfolders = CheckBoxSkipSubfolders.Checked;

                    RestoreWindowPosition = CheckBoxSaveWindowLayout.Checked;
                    LogValidationErrors = CheckBoxLogValidationErrors.Checked;

                    AutoUpdateCheck = CheckboxAutoUpdate.Checked;
                    AutoUpdateCheckIntervalType = ComboBoxAutoUpdateInterval.SelectedIndex;

                    MinSplitPercentageMatch = int.Parse(TextBoxSplitMinPercentage.Text);

                    List<String> fieldConfigItems = new List<string>();
                    foreach (MetaDataFieldType fieldTypeCnf in CustomFieldTypesSettings)
                    {
                        fieldConfigItems.Add(fieldTypeCnf.ToString());

                    }
                    CustomFieldTypesCollection = fieldConfigItems.ToArray();

                    RomajiEditorConfig selectedConfig = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;
                    RomajiEditorConfig = selectedConfig ?? ConfigObjectHelper.GetInstance().GetDefaultRomajiEditorConfig<RomajiEditorConfig>();

                    //
                    foreach (ThemeColorMapping mapping in ThemeColorMappings)
                    {
                        switch (mapping.ColorName)
                        {
                            case Theme.COLOR_NAME_ACCENT:
                                AccentColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_BUTTON:
                                ButtonColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_BUTTON_HIGHLIGHT:
                                ButtonHighlightColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_BUTTON_BORDER:
                                ButtonBorderColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_BUTTON_TEXT:
                                ButtonTextColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_BUTTON_PRESSED:
                                ButtonPressedColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_LIST_BACKGROUND:
                                ListBackgroundColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_TEXT:
                                TextColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_WINDOW_BACKGROUND:
                                WindowBackgroundColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_INPUT_FIELD:
                                InputFieldColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_TAB_BACKGROUND:
                                TabBackgroundColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_SELECTION_TEXT:
                                SelectionTextColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_ALTERNATING_CELL_COLOR:
                                AlternatingCellColor = mapping.ColorValue;
                                break;

                            case Theme.COLOR_NAME_CARET:
                                CaretColor = mapping.ColorValue;
                                break;
                        }

                    }

                    if (!Path.EndsInDirectorySeparator(TempPath))
                    {
                        TempPath += Path.DirectorySeparatorChar;
                    }
                }
                catch (MetaDataValidationException mv)
                {
                    string controlName = mv.ControlName;
                    string row = null;

                    if (controlName.Contains("."))
                    {
                        string[] parts = controlName.Split('.');
                        controlName = parts[0];
                        row = parts[1];
                    }

                    Dictionary<string, List<string>> sectionControlMap = new Dictionary<string, List<string>>() {
                        { "metadata", new List<string>() { "CustomDefaultKeys", "ValidTags", "ComboBoxFileName" } },
                        { "application", new List<string>() { "CustomFieldsDataGrid", "TextBoxTempPath", "FilterNewPagesByExtCheckBox",
                            "CheckboxFilterFilenames", "ExtensionList", "FilenameList" }  },
                        { "editors", new List<string>() { "TextBoxRomajiServiceUrl", "TextBoxRomajiServiceParameter" } },
                        { "appearance", new List<string>() { "TextboxSelectedThemeColorValue" } },
                    };

                    string errorSection = "";

                    foreach (string key in sectionControlMap.Keys) 
                    {
                        if (sectionControlMap[key].Contains(controlName))
                        {
                            errorSection = key;
                            break;
                        }
                    }

                    if (errorSection.Length > 0)
                    {
                        if (errorCategories.Contains(errorSection) == false)
                        {
                            errorCategories.Add(errorSection);
                        }


                        SettingsSectionList.Refresh();
                    }

                    try
                    {
                        SettingsValidationErrorProvider.SetError(this.Controls.Find(controlName, true)[0], mv.Message);
                    }
                    catch
                    {
                        ApplicationMessage.ShowError(string.Format(Properties.Lang.Strings.ErrorAssignErrorToControl, controlName), Properties.Lang.Strings.TitleError, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);

                    }

                    if (row != null && row.Length > 0)
                    {
                        CustomFieldsDataGrid.Rows[int.Parse(row)].ErrorText = mv.Message;
                    }

                    if (mv.Item.Key != null)
                    {
                        if (controlName == "TextboxSelectedThemeColorValue")
                        {
                            colorNameErrorKey = mv.Item.Key;
                            colorNameErrorMessage = mv.Message;
                        }
                    }

                    DialogResult = DialogResult.Cancel;
                    e.Cancel = true;

                    if (Win_CBZSettings.Default.LogValidationErrors)
                    {
                        MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_ERROR, mv.Message);
                    }

                    ApplicationMessage.ShowWarning(mv.Message, Properties.Lang.Strings.TitleValidationError, ApplicationMessage.DialogType.MT_WARNING, ApplicationMessage.DialogButtons.MB_OK);
                }
            }
        }

        private void ClearError(string controlName)
        {
            try
            {
                SettingsValidationErrorProvider.SetError(this.Controls.Find(controlName, true)[0], null);
            }
            catch
            {
                //ApplicationMessage.ShowError(string.Format(Properties.Lang.Strings.ErrorAssignErrorToControl, controlName), Properties.Lang.Strings.TitleError, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);

            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (CustomDefaultKeys.Text.Length > 0)
            {
                DialogResult r = ApplicationMessage.ShowConfirmation(Properties.Lang.Strings.ConfirmResetMetadataKeys, Properties.Lang.Strings.TitlePleaseConfirm, ApplicationMessage.DialogType.MT_CONFIRMATION, ApplicationMessage.DialogButtons.MB_YES | ApplicationMessage.DialogButtons.MB_NO);
                if (r == DialogResult.Yes)
                {
                    CustomDefaultKeys.Text = Program.ProjectModel.MetaData.GetDefaultKeys();
                }
            }
            else
            {
                CustomDefaultKeys.Text = Program.ProjectModel.MetaData.GetDefaultKeys();
            }
        }

        private void CheckBoxValidateTags_CheckStateChanged(object sender, EventArgs e)
        {
            CheckBoxTagValidationIgnoreCase.Enabled = CheckBoxValidateTags.CheckState == CheckState.Checked;
        }

        private void ToolButtonSortAscending_Click(object sender, EventArgs e)
        {
            ValidTags.Lines = ValidTags.Lines.OrderBy(s => s).ToArray();
        }

        private void SettingsSectionList_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (SettingsSectionList.SelectedIndex == -1)
            {
                SettingsSectionList.SelectedIndex = 0;
            }

            string section = SettingsSectionList.SelectedItem.ToString().ToLower();

            if (section == "application")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = true;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = false;
            }

            if (section == "metadata")
            {
                MetaDataConfigTabControl.Visible = true;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = false;
            }

            if (section == "editors")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = true;
                PrivacyTabControl.Visible = false;
            }

            if (section == "appearance")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = true;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = false;

                ThemeColorsListbox.SelectedIndex = -1;
                ThemeColorsListbox.SelectedIndex = LastSelectedThemeColorIndex;
                ThemeColorsListbox.Invalidate();
            }

            if (section == "cbz")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = true;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = false;
            }

            if (section == "image processing")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = true;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = false;
            }

            if (section == "privacy")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = false;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = true;
            }

            if (section == "updates")
            {
                MetaDataConfigTabControl.Visible = false;
                ImageProcessingTabControl.Visible = false;
                AppSettingsTabControl.Visible = false;
                CBZSettingsTabControl.Visible = false;
                UpdatesTabControl.Visible = true;
                AppearanceTabControl.Visible = false;
                EditorSettingsTabControl.Visible = false;
                PrivacyTabControl.Visible = false;
            }
        }

        private void CustomFieldsDataGrid_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = (DataGridView)sender;

            if (e.RowIndex > -1)
            {
                if ((senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewButtonCell ||
                    senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell ||
                    senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewCheckBoxCell
                    ) &&
                    e.RowIndex >= 0)
                {
                    object value = null;
                    String valueText = "";
                    EditorTypeConfig editorConfig = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Tag as EditorTypeConfig;
                    if (e.ColumnIndex == 8)
                    {
                        value = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex - 5].Value;
                        if (value != null)
                        {
                            valueText = value.ToString();
                        }
                    }
                    else
                    {
                        value = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value;
                        if (value != null)
                        {
                            valueText += value.ToString();
                        }
                    }

                    if (e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 4)
                    {
                        if (senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell)
                        {
                            // && fieldType.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX) {
                            DataGridViewComboBoxCell comboCell = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewComboBoxCell;
                            senderGrid.BeginEdit(true);
                        }
                    }

                    if (senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewCheckBoxCell)
                    {
                        senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = !Boolean.Parse(valueText);
                    }

                    if (editorConfig != null)
                    {
                        editorConfig.Value = valueText;
                        switch (editorConfig.Type)
                        {
                            case EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR:
                                {
                                    TextEditorForm textEditor = new TextEditorForm(editorConfig);
                                    DialogResult r = textEditor.ShowDialog();
                                    if (r == DialogResult.OK)
                                    {
                                        if (textEditor.Config.Result != null)
                                        {
                                            senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex - 5].Value = textEditor.Config.Result.ToString();
                                        }
                                    }
                                }
                                break;
                            case EditorTypeConfig.EDITOR_TYPE_LANGUAGE_EDITOR:
                                {
                                    LanguageEditorForm langEditor = new LanguageEditorForm(editorConfig);
                                    DialogResult r = langEditor.ShowDialog();
                                    if (r == DialogResult.OK)
                                    {
                                        if (langEditor.config.Result != null)
                                        {
                                            senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex - 5].Value = langEditor.config.Result.ToString();
                                        }
                                    }
                                }
                                break;
                            case EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR:
                                {
                                    VariableInsertionEditorConfigForm varEditor = new VariableInsertionEditorConfigForm(editorConfig);
                                    DialogResult r = varEditor.ShowDialog();
                                    if (r == DialogResult.OK)
                                    {
                                        if (varEditor.Config.Result != null)
                                        {
                                            senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex - 5].Value = varEditor.Config.Result.ToString();
                                        }
                                    }
                                }
                                break;
                            default:
                                {
                                    DataGridViewComboBoxCell comboCell = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewComboBoxCell;
                                    comboCell.Style = new DataGridViewCellStyle()
                                    {
                                        SelectionForeColor = Color.Black,
                                        SelectionBackColor = Color.White,
                                    };
                                    CustomFieldsDataGrid.BeginEdit(false);

                                }
                                break;


                        }
                    }
                }
            }
        }

        private void CustomFieldsDataGrid_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            if (e.Exception != null)
            {
                //MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_ERROR, e.Exception.Message);
            }
        }

        private void CustomFieldsDataGrid_RowsAdded(object sender, DataGridViewRowsAddedEventArgs e)
        {
            int newIndex = e.RowIndex;
            //for (int i = 0; i < e.RowCount; i++)
            //{
            //NewIndex = NewIndex + i;

            //foreach (String line in CustomFieldTypesCollection)
            //{
            //String[] typeParts = line.Split('|');
            //var key = CustomFieldsDataGrid.Rows[i].Cells[0].Value;
            //if (key != null)
            //{

            /*
            if (CustomFieldsDataGrid.Rows[e.RowIndex].Cells.Count == 0)
            {
                
                MetaDataFieldType updatedEntry;
                try
                {
                    object Name = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[0].Value;
                    object FieldType = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1].Value;
                    object EditorType = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[2].Value;
                    object Options = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[3].Value;

                    if (CustomFieldTypesSettings.Count > e.RowIndex)
                    {
                        updatedEntry = CustomFieldTypesSettings[e.RowIndex];
                        if (updatedEntry == null)
                        {
                            updatedEntry = new MetaDataFieldType(Name?.ToString(), FieldType?.ToString(), EditorType?.ToString(), Options?.ToString());
                            CustomFieldTypesSettings.Add(updatedEntry);
                        }
                    } else
                    {
                        updatedEntry = new MetaDataFieldType(Name?.ToString(), FieldType?.ToString(), EditorType?.ToString(), Options?.ToString());
                        CustomFieldTypesSettings.Add(updatedEntry);
                    }

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4].ReadOnly = true;

                    int selectedIndex = -1;
                    DataGridViewComboBoxCell cc = new DataGridViewComboBoxCell();
                    cc.Items.AddRange(FieldTypes);
                    cc.Value = updatedEntry.FieldType; // selectedIndex > -1 ? selectedIndex : 0;
                    cc.Tag = new EditorConfig("ComboBox", "String", "", " ", false);

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1] = cc;

                    selectedIndex = -1;
                    cc = new DataGridViewComboBoxCell();
                    cc.Items.AddRange(EditorConfig.Editors);
                    cc.Value = updatedEntry.EditorType; // selectedIndex > -1 ? selectedIndex : 0;
                    cc.Tag = new EditorConfig("ComboBox", "String", "", " ", false);

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[2] = cc;

                    if (updatedEntry.FieldType == EditorFieldMapping.METADATA_FIELD_TYPE_COMBO_BOX)
                    {
                        DataGridViewButtonCell bc = new DataGridViewButtonCell
                        {
                            Value = "...",
                            Tag = new EditorConfig("MultiLineTextEditor", "String", ",", " ", false),
                            Style = new DataGridViewCellStyle()
                            {
                                SelectionForeColor = Color.White,
                                SelectionBackColor = Color.White,
                            }
                        };

                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4] = bc;
                    }
                }
                catch
                {

                }
            }
            */

        }

        private void CustomFieldsDataGrid_ComboBoxDrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || sender is not ComboBox comboBox)
            {
                return;
            }

            MetaDataFieldType fieldType = comboBox.Tag as MetaDataFieldType;
            bool isSelected = e.State.HasFlag(DrawItemState.Selected);
            Color backColor = isSelected ? Theme.GetInstance().AccentColor : Color.White;
            Color foreColor = isSelected ? Theme.GetInstance().SelectionTextColor : Theme.GetInstance().TextColor;

            using (SolidBrush backBrush = new SolidBrush(backColor))
            {
                e.Graphics.FillRectangle(backBrush, e.Bounds);
            }

            string text = comboBox.Items[e.Index].ToString();
            float textX = e.Bounds.X;

            if (fieldType != null && !string.IsNullOrEmpty(fieldType.AutoCompleteImageKey))
            {
                int imageIndex = AutocompleteIcons.Images.IndexOfKey(fieldType.AutoCompleteImageKey);
                if (imageIndex >= 0)
                {
                    AutocompleteIcons.Draw(e.Graphics, e.Bounds.X, e.Bounds.Y, imageIndex);
                    textX += 18;
                }
            }

            using (SolidBrush textBrush = new SolidBrush(foreColor))
            {
                e.Graphics.DrawString(text, comboBox.Font, textBrush, new PointF(textX, e.Bounds.Y));
            }
        }

        private void CustomFieldsDataGrid_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            DataGridView grid = sender as DataGridView;

            DataGridViewCellStyle dataGridViewCellStyle = new DataGridViewCellStyle
            {
                ForeColor = e.CellStyle.ForeColor,
                BackColor = e.CellStyle.BackColor, //HTMLColor.ToColor(Colors.COLOR_LIGHT_BLUE);
                SelectionForeColor = Color.Black,
                SelectionBackColor = e.CellStyle.SelectionBackColor
            };

            int height = 17; // Set the desired height for the editing control

            e.CellStyle = dataGridViewCellStyle;

            Font dgFont = CustomFieldsDataGrid.DefaultCellStyle.Font;

            if (CustomFieldsDataGrid.SelectedCells.Count == 1)
            {

                MetaDataFieldType fieldType = CustomFieldsDataGrid.SelectedCells[0].Tag as MetaDataFieldType;
                if (fieldType != null)
                {

                    if (fieldType.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX)
                    {
                        ComboBox comboBox = e.Control as ComboBox;
                        if (comboBox != null)
                        {

                            comboBox.Font = dgFont; //new Font("Verdana", 9f, FontStyle.Regular);
                            comboBox.BackColor = dataGridViewCellStyle.BackColor;
                            comboBox.FlatStyle = FlatStyle.Popup;
                            comboBox.Height = height;
                            comboBox.DrawMode = DrawMode.OwnerDrawFixed;
                            comboBox.ItemHeight = height;
                            comboBox.DrawItem -= CustomFieldsDataGrid_ComboBoxDrawItem;
                            comboBox.DrawItem += CustomFieldsDataGrid_ComboBoxDrawItem;
                            comboBox.Tag = fieldType;
                        }
                    }
                    else if (fieldType.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_TEXT_BOX)
                    {
                        TextBox textBox = e.Control as TextBox;
                        if (textBox != null)
                        {
                            textBox.Font = dgFont; //new Font("Verdana", 9f, FontStyle.Regular);
                            textBox.BackColor = dataGridViewCellStyle.BackColor;
                            textBox.Height = height;
                        }
                    }
                    else if (fieldType.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE)
                    {
                        TextBox textBox = e.Control as TextBox;
                        if (textBox != null)
                        {
                            textBox.Font = dgFont; //new Font("Verdana", 9f, FontStyle.Regular);
                            textBox.BackColor = dataGridViewCellStyle.BackColor;
                            //textBox.KeyDown += DataGridTextBoxKeyDown;

                            var items = new List<AutocompleteItem>();
                            foreach (var item in fieldType.EditorConfig.AutoCompleteItems)
                                items.Add(new AutocompleteItem(item) { ImageIndex = AutocompleteIcons.Images.IndexOfKey(fieldType.AutoCompleteImageKey) });
                            /*
                           if (fieldType.AutoCompleteImageKey == "" || fieldType.AutoCompleteImageKey == null)
                                AutoCompleteItems.LeftPadding = 2;
                            else AutoCompleteItems.LeftPadding = 18;
                            */
                            //AutoCompleteItems.SetAutocompleteItems(items);
                            //AutoCompleteItems.SetAutocompleteMenu(textBox, AutoCompleteItems);
                        }
                    }
                    else
                    {
                        TextBox textBox = e.Control as TextBox;
                        if (textBox != null)
                        {
                            textBox.Font = dgFont; //new Font("Verdana", 9f, FontStyle.Regular);
                            textBox.BackColor = dataGridViewCellStyle.BackColor;
                            //AutoCompleteItems.Items = new string[0];
                            //AutoCompleteItems.SetAutocompleteMenu(textBox, AutoCompleteItems);
                        }
                    }
                }
                else
                {
                    TextBox textBox = e.Control as TextBox;
                    if (textBox != null)
                    {
                        textBox.Font = dgFont; //new Font("Verdana", 9f, FontStyle.Regular);
                        textBox.BackColor = dataGridViewCellStyle.BackColor;
                        //AutoCompleteItems.Items = new string[0];
                        //AutoCompleteItems.SetAutocompleteMenu(textBox, AutoCompleteItems);
                    }
                }
            }
        }

        private void CustomFieldsDataGrid_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            try
            {

                string Key = "";
                string FieldType = "";
                string EditorType = "";
                bool AutoUpdate = false;
                string AutoCompleteImageKey = null;
                string Val = "";
                bool Multivalued = false;
                string MultivalueSeparator = "";

                object value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[0].Value;
                if (value == null)
                {
                    value = "";
                }

                Key = value.ToString();

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1].Value;
                if (value == null)
                {
                    value = "";
                }

                FieldType = value.ToString();

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[2].Value;
                if (value == null)
                {
                    value = "";
                }

                EditorType = value.ToString();

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[3].Value;
                if (value == null)
                {
                    value = "";
                }

                Val = value.ToString();

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4].Value;
                if (value == null || (string)value == "")
                {
                    value = "";
                }

                AutoCompleteImageKey = value.ToString();

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[7].Value;
                if (value == null)
                {
                    value = "False";
                }

                AutoUpdate = Boolean.Parse(value.ToString());

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[5].Value;
                if (value == null)
                {
                    value = "False";
                }

                Multivalued = Boolean.Parse(value.ToString());

                value = CustomFieldsDataGrid.Rows[e.RowIndex].Cells[6].Value;
                if (value == null)
                {
                    value = "";
                }

                MultivalueSeparator = value.ToString();

                MetaDataFieldType updatedEntry = CustomFieldTypesSettings[e.RowIndex];
                CustomFieldsDataGrid.Rows[e.RowIndex].ErrorText = null;
                CustomFieldsDataGrid.Invalidate();


                if (updatedEntry != null)
                {
                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[6].ReadOnly = true;
                    updatedEntry.Options = Val;
                    updatedEntry.FieldType = FieldType;
                    updatedEntry.Name = Key;
                    updatedEntry.EditorType = EditorType;
                    updatedEntry.AutoUpdate = AutoUpdate;
                    updatedEntry.AutoCompleteImageKey = AutoCompleteImageKey;
                    updatedEntry.MultiValued = Multivalued;
                    updatedEntry.MultiValueSeparator = MultivalueSeparator;

                    int selectedIndex = Array.IndexOf(MetaDataFieldType.FieldTypes, FieldType);

                    DataGridViewTextBoxCell tb = new DataGridViewTextBoxCell();
                    tb.Value = Key;
                    tb.Style = new DataGridViewCellStyle()
                    {
                        SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                        SelectionBackColor = Theme.GetInstance().AccentColor,
                        BackColor = Color.White,
                        Font = CustomFieldsDataGrid.DefaultCellStyle.Font
                    };

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[0] = tb;

                    DataGridViewComboBoxCell cc = new DataGridViewComboBoxCell();
                    cc.Items.AddRange(MetaDataFieldType.FieldTypes);
                    cc.Value = FieldType; // selectedIndex > -1 ? selectedIndex : 0;
                    cc.Tag = MetaDataFieldType.MakeComboBoxField("", ""); // new EditorTypeConfig("ComboBox", "String", "", " ", false);
                    cc.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                    cc.DisplayStyleForCurrentCellOnly = false;
                    cc.Style = new DataGridViewCellStyle()
                    {
                        SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                        SelectionBackColor = Theme.GetInstance().AccentColor,
                        //BackColor = Color.White,
                    };

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1] = cc;

                    //selectedIndex = Array.IndexOf(EditorTypeConfig.Editors, EditorType);
                    cc = new DataGridViewComboBoxCell();
                    cc.Items.AddRange(EditorTypeConfig.Editors);
                    cc.Value = EditorType; // selectedIndex > -1 ? selectedIndex : 0;
                    cc.Tag = MetaDataFieldType.MakeComboBoxField("", ""); //updatedEntry; // new EditorTypeConfig("ComboBox", "String", "", " ", false);
                    cc.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                    cc.DisplayStyleForCurrentCellOnly = false;
                    cc.Style = new DataGridViewCellStyle()
                    {
                        SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                        SelectionBackColor = Theme.GetInstance().AccentColor,
                        //BackColor = Color.White,
                    };

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[2] = cc;

                    tb = new DataGridViewTextBoxCell();
                    tb.Value = Val;
                    tb.Style = new DataGridViewCellStyle()
                    {
                        SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                        SelectionBackColor = Theme.GetInstance().AccentColor,
                        //BackColor = Color.White,
                        Font = CustomFieldsDataGrid.DefaultCellStyle.Font
                    };

                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[3] = tb;

                    if (updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE ||
                        updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX
                      )
                    {
                        DataGridViewComboBoxCell ci = new DataGridViewComboBoxCell();
                        int maxIndex = AutocompleteIcons.Images.Keys.Count - 1;
                        ci.Items.Add("");
                        foreach (string key in AutocompleteIcons.Images.Keys)
                        {
                            ci.Items.Add(key.ToString());
                        }
                        ci.Value = updatedEntry.AutoCompleteImageKey; // selectedIndex > -1 ? selectedIndex : 0;
                                                                      //ci.Tag = MetaDataFieldType.MakeComboBoxField("", "");    //new EditorTypeConfig("ComboBox", "String", "", " ", false);
                        ci.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                        ci.DisplayStyleForCurrentCellOnly = false;
                        ci.Style = new DataGridViewCellStyle()
                        {
                            SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                            SelectionBackColor = Theme.GetInstance().AccentColor,
                            //BackColor = Color.White,
                        };

                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4].ReadOnly = false;
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4] = ci;
                    }
                    else
                    {
                        DataGridViewTextBoxCell tc = new DataGridViewTextBoxCell();
                        tc.Value = "";
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4] = tc;

                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4].ReadOnly = true;

                    }

                    if (updatedEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR)
                    {
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[5].Value = true;
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[6].ReadOnly = false;
                        updatedEntry.MultiValued = true;

                    }
                    else if (updatedEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_TAG_EDITOR)
                    {
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[5].Value = true;
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[6].ReadOnly = false;
                        updatedEntry.MultiValued = true;

                        if (updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX)
                        {
                            updatedEntry.FieldType = MetaDataFieldType.METADATA_FIELD_TYPE_TEXT_BOX;
                            if (CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1] is DataGridViewComboBoxCell)
                            {
                                CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1].Value = updatedEntry.FieldType;

                            }
                        }
                    }

                    if (updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX ||
                        updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE)
                    {
                        DataGridViewButtonCell bc = new DataGridViewButtonCell
                        {
                            Value = "...",
                            Tag = new EditorTypeConfig(EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR, EditorTypeConfig.RESULT_TYPE_STRING, ",", " ", false)
                        };
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[8] = bc;

                        if (updatedEntry.MultiValued)
                        {
                            if (updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX)
                            {
                                updatedEntry.MultiValued = false;
                                CustomFieldsDataGrid.Rows[e.RowIndex].Cells[5].Value = false;
                            }

                        }
                        else
                        {

                        }

                        //CustomFieldsDataGrid.Rows[e.RowIndex].Cells[5].Value = !(updatedEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX);
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[6].ReadOnly = !updatedEntry.MultiValued;
                    }
                    else
                    {
                        DataGridViewTextBoxCell tc = new DataGridViewTextBoxCell();

                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[8] = tc;
                        CustomFieldsDataGrid.Rows[e.RowIndex].Cells[6].ReadOnly = !updatedEntry.MultiValued;
                    }

                }

                if (updatedEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR)
                {


                }
                else if (updatedEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_TAG_EDITOR)
                {


                }
                else if (updatedEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR)
                {
                    string[] variables = Win_CBZSettings.Default.RenamerPlaceholders.OfType<String>().ToArray();

                    DataGridViewButtonCell bc = new DataGridViewButtonCell
                    {
                        Value = "...",
                        Tag = new EditorTypeConfig(EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR, EditorTypeConfig.RESULT_TYPE_STRING, "", "", false, variables)
                    };
                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[8] = bc;
                    CustomFieldsDataGrid.Rows[e.RowIndex].Cells[5].Value = false;

                }
                else if (updatedEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_LANGUAGE_EDITOR)
                {
                    //DataGridViewButtonCell bc = new DataGridViewButtonCell
                    //{
                    //    Value = "...",
                    //    Tag = new EditorConfig(EditorConfig.EDITOR_TYPE_LANGUAGE_EDITOR, "String", "", "", false)
                    //};
                    //CustomFieldsDataGrid.Rows[e.RowIndex].Cells[4] = bc;

                }
                else
                {
                    //DataGridViewTextBoxCell c = new DataGridViewTextBoxCell
                    //{
                    //    Value = updatedEntry.Value
                    //};

                    //CustomFieldsDataGrid.Rows[e.RowIndex].Cells[1] = c;

                }

            }
            catch (Exception ex)
            {
                MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_ERROR, ex.Message);
            }
        }

        private void AddFieldTypeButton_Click(object sender, EventArgs e)
        {
            int newIndex = CustomFieldsDataGrid.Rows.Add("", "Text", "", "", -1, false, "");
            MetaDataFieldType newEntry = new MetaDataFieldType("", "Text", "", "", false);
            CustomFieldTypesSettings.Add(newEntry);

            CustomFieldsDataGrid.Rows[newIndex].Cells[6].ReadOnly = true;

            DataGridViewComboBoxCell cc = new DataGridViewComboBoxCell();
            cc.Items.AddRange(MetaDataFieldType.FieldTypes);
            cc.Value = newEntry.FieldType; // selectedIndex > -1 ? selectedIndex : 0;
            cc.Tag = new MetaDataFieldType("", MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX); // EditorTypeConfig(, "String", "", " ", false);
            cc.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            cc.DisplayStyleForCurrentCellOnly = false;
            cc.Style = new DataGridViewCellStyle()
            {
                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                SelectionBackColor = Theme.GetInstance().AccentColor,
                //BackColor = Color.White,
            };

            CustomFieldsDataGrid.Rows[newIndex].Cells[1] = cc;

            cc = new DataGridViewComboBoxCell();
            cc.Items.AddRange(EditorTypeConfig.Editors);
            cc.Value = newEntry.EditorType; // selectedIndex > -1 ? selectedIndex : 0;
            cc.Tag = new EditorTypeConfig("ComboBox", "String", "", " ", false);
            cc.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
            cc.DisplayStyleForCurrentCellOnly = false;
            cc.Style = new DataGridViewCellStyle()
            {
                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                SelectionBackColor = Theme.GetInstance().AccentColor,
                //BackColor = Color.White,
            };

            CustomFieldsDataGrid.Rows[newIndex].Cells[2] = cc;

            if (newEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE)
            {
                DataGridViewComboBoxCell ci = new DataGridViewComboBoxCell();
                int maxIndex = AutocompleteIcons.Images.Keys.Count - 1;
                ci.Items.Add("");
                foreach (string key in AutocompleteIcons.Images.Keys)
                {
                    ci.Items.Add(key.ToString());
                }
                ci.Value = newEntry.AutoCompleteImageKey; // selectedIndex > -1 ? selectedIndex : 0;
                                                          //ci.Tag = MetaDataFieldType.MakeComboBoxField("", "");    //new EditorTypeConfig("ComboBox", "String", "", " ", false);
                ci.DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox;
                ci.DisplayStyleForCurrentCellOnly = false;
                ci.Style = new DataGridViewCellStyle()
                {
                    SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                    SelectionBackColor = Theme.GetInstance().AccentColor,
                    //BackColor = Color.White,
                };

                CustomFieldsDataGrid.Rows[newIndex].Cells[4].ReadOnly = false;
                CustomFieldsDataGrid.Rows[newIndex].Cells[4] = ci;
            }
            else
            {
                CustomFieldsDataGrid.Rows[newIndex].Cells[4].ReadOnly = true;
                CustomFieldsDataGrid.Rows[newIndex].Cells[4].Value = "";
            }

            DataGridViewCheckBoxCell cb = new DataGridViewCheckBoxCell();
            cb.Value = newEntry.MultiValued;
            cb.Style = new DataGridViewCellStyle()
            {
                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                SelectionBackColor = Theme.GetInstance().AccentColor,
                //BackColor = Color.White,
            };

            CustomFieldsDataGrid.Rows[newIndex].Cells[5] = cb;

            CustomFieldsDataGrid.Rows[newIndex].Cells[5].ReadOnly = newEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR ||
                newEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_TAG_EDITOR ||
                newEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR;

            DataGridViewTextBoxCell tb = new DataGridViewTextBoxCell();
            tb.Value = newEntry.MultiValueSeparator;
            tb.Style = new DataGridViewCellStyle()
            {
                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                SelectionBackColor = Theme.GetInstance().AccentColor,
                BackColor = Color.White,
            };

            CustomFieldsDataGrid.Rows[newIndex].Cells[6] = tb;


            cb = new DataGridViewCheckBoxCell();
            cb.Value = newEntry.AutoUpdate;
            cb.Style = new DataGridViewCellStyle()
            {
                SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                SelectionBackColor = Theme.GetInstance().AccentColor,
                //BackColor = Color.White,
            };

            CustomFieldsDataGrid.Rows[newIndex].Cells[7] = cb;

            if (newEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX ||
                newEntry.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_AUTO_COMPLETE)
            {
                DataGridViewButtonCell bc = new DataGridViewButtonCell
                {
                    Value = "...",
                    Tag = new EditorTypeConfig(EditorTypeConfig.EDITOR_TYPE_MULTI_LINE_TEXT_EDITOR, EditorTypeConfig.RESULT_TYPE_STRING, ",", " ", false),
                    Style = new DataGridViewCellStyle()
                    {
                        SelectionForeColor = Theme.GetInstance().SelectionTextColor,
                        SelectionBackColor = Theme.GetInstance().AccentColor,
                    }
                };

                CustomFieldsDataGrid.Rows[newIndex].Cells[8] = bc;
            }

            if (newEntry.EditorType == EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR)
            {
                string[] variables = Win_CBZSettings.Default.RenamerPlaceholders.OfType<String>().ToArray();

                DataGridViewButtonCell bc = new DataGridViewButtonCell
                {
                    Value = "...",
                    Tag = new EditorTypeConfig(EditorTypeConfig.EDITOR_TYPE_VARIABLE_EDITOR, EditorTypeConfig.RESULT_TYPE_STRING, "", "", false, variables)
                };
                CustomFieldsDataGrid.Rows[newIndex].Cells[6] = bc;

            }
        }

        private void CustomFieldsDataGrid_SelectionChanged(object sender, EventArgs e)
        {
            RemoveFieldTypeButton.Enabled = CustomFieldsDataGrid.SelectedRows.Count > 0;
        }

        private void RemoveFieldTypeButton_Click(object sender, EventArgs e)
        {
            List<DataGridViewRow> rowsToRemove = new List<DataGridViewRow>();
            if (CustomFieldsDataGrid.SelectedRows.Count > 0)
            {
                foreach (DataGridViewRow row in CustomFieldsDataGrid.SelectedRows)
                {
                    rowsToRemove.Add(row);
                    //int index = .Remove(row.Index);

                    /*
                    if (row.Cells[0].Value != null)
                    {
                        var key = row.Cells[0].Value.ToString();  

                        Program.ProjectModel.MetaData.Remove(key);
                    } */
                }

                foreach (DataGridViewRow row in rowsToRemove)
                {
                    CustomFieldTypesSettings.RemoveAt(row.Index);
                    CustomFieldsDataGrid.Rows.Remove(row);
                }
            }
        }

        private void RestoreFieldTypesButton_Click(object sender, EventArgs e)
        {
            DialogResult r = ApplicationMessage.ShowConfirmation(Properties.Lang.Strings.ConfirmResetMetadataFieldTypes, Properties.Lang.Strings.TitlePleaseConfirm, ApplicationMessage.DialogType.MT_CONFIRMATION, ApplicationMessage.DialogButtons.MB_YES | ApplicationMessage.DialogButtons.MB_NO);
            if (r == DialogResult.Yes)
            {
                CustomFieldTypesSettings.Clear();
                foreach (string row in FactoryDefaults.DefaultMetaDataFieldTypes)
                {

                    String[] typeParts = row.Split('|');

                    if (typeParts.Length >= 5)
                    {
                        try
                        {
                            CustomFieldTypesSettings.Add(new MetaDataFieldType(
                                typeParts[0],
                                typeParts[1],
                                typeParts[2],
                                typeParts[3],
                                bool.Parse(typeParts[4].ToLower()),
                                typeParts.Length > 5 ? typeParts[5] : ""
                            ));
                        }
                        catch (Exception ex)
                        {
                            ApplicationMessage.ShowError(string.Format(Properties.Lang.Strings.ErrorRestoringDefaultFieldTypes, ex.Message), Properties.Lang.Strings.TitleErrorRestoringDefaults, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);
                        }
                    }
                }


                PopulateFieldTypeEditor();
            }

        }

        private void SettingsDialog_Shown(object sender, EventArgs e)
        {
            RestoreFieldTypesButton.Size = new System.Drawing.Size(80, 30);
            SettingsSectionList.SelectedIndex = 0;

            ImageFileExtensions.ForEach((String ext) =>
            {
                // todo: create extension list
                if (ext.Trim(' ').Length > 0)
                {
                    AddExt(CreateExt(ext, "EXT", ExtensionList), ExtensionList);
                }

            });

            FilteredFileNames.ForEach((String name) =>
            {
                if (name.Trim(' ').Length > 0)
                {
                    AddExt(CreateExt(name, "FN", FilenameList), FilenameList);
                }
            });
        }

        private void ToolStripTextBoxSearchTag_KeyUp(object sender, KeyEventArgs e)
        {
            String itemsText = ValidTags.Text;

            if (e.KeyCode == Keys.F3)
            {
                lastSearchOccurence = occurence + ToolStripTextBoxSearchTag.Text.Length;

                ValidTags.SelectionStart = lastSearchOccurence + ToolStripTextBoxSearchTag.Text.Length;
                ValidTags.SelectionLength = 0;

                nextOccurence = itemsText.IndexOf(ToolStripTextBoxSearchTag.Text, lastSearchOccurence, StringComparison.CurrentCultureIgnoreCase);


                if (nextOccurence < 0)
                {
                    ApplicationMessage.Show(Properties.Lang.Strings.InfoSearchReachedEnd, Properties.Lang.Strings.TitleSearch, ApplicationMessage.DialogType.MT_INFORMATION, ApplicationMessage.DialogButtons.MB_OK);

                    lastSearchOccurence = 0;
                }
            }
            else
            {
                lastSearchOccurence = 0;
            }

            occurence = itemsText.IndexOf(ToolStripTextBoxSearchTag.Text, lastSearchOccurence, StringComparison.CurrentCultureIgnoreCase);

            ValidTags.SelectionStart = 0;
            ValidTags.SelectionLength = 0;
            if (occurence > -1)
            {
                ValidTags.SelectionStart = occurence;
                ValidTags.SelectionLength = ToolStripTextBoxSearchTag.Text.Length;
                ValidTags.ScrollToCaret();

                lastSearchOccurence = occurence;
            }
        }

        private void ButtonSelectFolder_Click(object sender, EventArgs e)
        {
            OpenTargetDirectory.InitialDirectory = PathHelper.ResolvePath(TextBoxTempPath.Text);
            if (OpenTargetDirectory.ShowDialog() == DialogResult.OK)
            {
                //LocalFile localFile = new LocalFile(OpenTargetDirectory.SelectedPath);

                TextBoxTempPath.Text = OpenTargetDirectory.SelectedPath;
            }
        }

        private void CustomFieldsDataGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            var senderGrid = sender as DataGridView;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
            {
                return;
            }

            if (e.ColumnIndex == 0 || e.ColumnIndex == 1 || e.ColumnIndex == 2 || e.ColumnIndex == 3 || e.ColumnIndex == 4 || e.ColumnIndex == 6)
            {
                if (senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewComboBoxCell)
                {
                    // && fieldType.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX) {
                    DataGridViewComboBoxCell comboCell = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewComboBoxCell;
                    senderGrid.BeginEdit(true);
                }

                if (senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] is DataGridViewTextBoxCell)
                {
                    // && fieldType.FieldType == MetaDataFieldType.METADATA_FIELD_TYPE_COMBO_BOX) {
                    //DataGridViewComboBoxCell comboCell = senderGrid.Rows[e.RowIndex].Cells[e.ColumnIndex] as DataGridViewComboBoxCell;
                    senderGrid.BeginEdit(false);
                }
            }
        }

        private void SettingsSectionList_DrawItem(object sender, DrawItemEventArgs e)
        {
            Color backgroundColor = Theme.GetInstance().ListBackgroundColor;
            Color textColor = Theme.GetInstance().TextColor;
            System.Drawing.Pen pen = new System.Drawing.Pen(textColor, 1);

            System.Drawing.SolidBrush tb = new SolidBrush(Theme.GetInstance().TextColor);

            Font f = SystemFonts.CaptionFont;

            if (e.State.HasFlag(DrawItemState.Selected))
            {
                backgroundColor = HTMLColor.ToColor(AccentColor);
                tb = new SolidBrush(Theme.GetInstance().SelectionTextColor);
            }
            else
            {
                backgroundColor = Theme.GetInstance().ListBackgroundColor;

            }

            string name = SettingsSectionList.Items[e.Index] as string;

            System.Drawing.SolidBrush bg = new SolidBrush(backgroundColor);

            e.Graphics.FillRectangle(bg, new Rectangle(e.Bounds.Left, e.Bounds.Top, e.Bounds.Width, e.Bounds.Height));
            e.Graphics.DrawString(name, f, tb, e.Bounds.X + 26, e.Bounds.Y + 6);
            if (CategoryImages.Images.ContainsKey(name.ToLower().Replace(' ', '_')))
            {
                e.Graphics.DrawImage(CategoryImages.Images[name.ToLower().Replace(' ', '_')], e.Bounds.X + 1, e.Bounds.Y + 3);
            }

            if (errorCategories.IndexOf(name.ToLower()) > -1)
            {
                e.Graphics.DrawImage(ErrorImages.Images["error"], e.Bounds.Right - 20, e.Bounds.Y + 8);
            }
        }

        private void ColotList_DrawItem(object sender, DrawItemEventArgs e)
        {
            Color backgroundColor = Theme.GetInstance().ListBackgroundColor;
            Color textColor = Theme.GetInstance().TextColor;
            System.Drawing.Pen pen = new System.Drawing.Pen(textColor, 1);

            ListBox lb = sender as ListBox;

            TextFormatFlags flags = TextFormatFlags.Left | TextFormatFlags.EndEllipsis;

            System.Drawing.SolidBrush tb = new SolidBrush(Theme.GetInstance().TextColor);

            Font f = SystemFonts.CaptionFont;

            if (e.State.HasFlag(DrawItemState.Selected))
            {
                backgroundColor = Theme.GetInstance().AccentColor;
                textColor = Theme.GetInstance().SelectionTextColor;
                tb = new SolidBrush(Theme.GetInstance().SelectionTextColor);
            }
            else
            {
                backgroundColor = Theme.GetInstance().ListBackgroundColor;
            }

            ThemeColorMapping colorConfig = ThemeColorsListbox.Items[e.Index] as ThemeColorMapping;

            System.Drawing.SolidBrush bg = new SolidBrush(backgroundColor);

            // draw item background
            e.Graphics.FillRectangle(bg, new Rectangle(e.Bounds.Left, e.Bounds.Top, e.Bounds.Width, e.Bounds.Height));
            // 
            //e.Graphics.DrawString(colorConfig.ColorName, f, tb, e.Bounds.X + 22, e.Bounds.Y + 2);

            TextRenderer.DrawText(e.Graphics, colorConfig.Label, lb.Font, new Rectangle(e.Bounds.X + 22, e.Bounds.Y + 3, e.Bounds.Width, e.Bounds.Height), textColor, flags);


            e.Graphics.DrawRectangle(pen, new Rectangle(e.Bounds.X + 2, e.Bounds.Y + 2, 17, 17));
            e.Graphics.FillRectangle(new SolidBrush(HTMLColor.ToColor(colorConfig.ColorValue)), new Rectangle(e.Bounds.X + 3, e.Bounds.Y + 3, 16, 16));

            if (colorNameErrorKey == colorConfig.ColorName)
            {
                e.Graphics.DrawImage(ErrorImages.Images["error"], e.Bounds.Right - 20, e.Bounds.Y + 4);
            }
        }

        private void Button2_Click(object sender, EventArgs e)
        {
            if (ExtensionTextBox.Text.Trim(' ').Length > 0)
            {
                ImageFileExtensions.Add(ExtensionTextBox.Text.ToLower());
                AddExt(CreateExt(ExtensionTextBox.Text.ToLower(), "EXT", ExtensionList), ExtensionList);
                //AddTag(ExtensionTextBox.Text);
                ExtensionTextBox.Text = string.Empty;
            }
            ExtensionTextBox.Focus();
        }

        private void ExtensionTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                if (ExtensionTextBox.Text.Trim(' ').Length > 0)
                {
                    ImageFileExtensions.Add(ExtensionTextBox.Text.ToLower());
                    AddExt(CreateExt(ExtensionTextBox.Text, "EXT", ExtensionList), ExtensionList);
                    ExtensionTextBox.Text = string.Empty;

                }
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        public FlowLayoutPanel CreateExt(string tagName, string prefix, FlowLayoutPanel parent)
        {
            if (string.IsNullOrEmpty(tagName))
            {
                return null;
            }

            FlowLayoutPanel tagItem = new FlowLayoutPanel();
            tagItem.Name = prefix + "_" + tagName;
            tagItem.Tag = new TagItem()
            {
                Tag = tagName
            };
            tagItem.AutoSize = true;
            //tagItem.Click += TagItemClick;
            tagItem.BackColor = System.Drawing.Color.White;

            tagItem.BorderStyle = BorderStyle.None;
            tagItem.GotFocus += TagFocused;
            tagItem.LostFocus += TagLostFocus;

            /*
            System.Windows.Forms.Button closeButton = new System.Windows.Forms.Button()
            {
                Text = "",
                Tag = tagItem,
                Image = global::Win_CBZ.Properties.Resources.delete,
                ImageAlign = ContentAlignment.MiddleCenter,
                FlatStyle = FlatStyle.Flat,
                Size = new Size()
                {
                    Width = 15,
                    Height = 15
                },
            };
            */

            PictureBox closeButton = new PictureBox()
            {
                Image = global::Win_CBZ.Properties.Resources.delete,
                SizeMode = PictureBoxSizeMode.StretchImage,
                Width = 15,
                Height = 15,
                Tag = tagItem,
                Cursor = System.Windows.Forms.Cursors.Hand,
                Margin = new Padding(0, 2, 2, 2),
                Padding = new Padding(0, 2, 1, 1)
            };

            System.Windows.Forms.Label tagLabel = new System.Windows.Forms.Label()
            {
                Name = prefix + "_LABEL",
                Text = tagName,
                AutoSize = true,
                Tag = tagItem,
                Padding = new Padding(1, 1, 1, 1),
                Margin = new Padding(0, 2, 0, 1),
                Font = new Font("Segoe UI", 8, FontStyle.Regular)
            };

            closeButton.Click += ExtCloseButtonClick;
            tagLabel.Click += TagItemClick;

            /*
            tagItem.Controls.Add(new PictureBox()
            {
                Image = global::Win_CBZ.Properties.Resources.tag,
                SizeMode = PictureBoxSizeMode.AutoSize,
                Width = 15,
                Height = 15,
                Margin = new Padding(3, 1, 1, 2)
            });

            */
            tagItem.Controls.Add(tagLabel);

            tagItem.Controls.Add(closeButton);

            tagItem.Parent = parent;

            return tagItem;
        }

        public void AddExt(System.Windows.Forms.Control control, FlowLayoutPanel container)
        {
            if (control != null)
            {
                Invoke(new Action(() =>
                {
                    container.Controls.Add(control);
                }));

            }
        }

        public void RemoveExt(string tagName, string prefix, FlowLayoutPanel container)
        {
            if (string.IsNullOrEmpty(tagName))
            {
                return;
            }

            System.Windows.Forms.Control[] tags = ExtensionList.Controls.Find(prefix + "_" + tagName, false);
            if (tags != null && tags.Length > 0)
            {
                FlowLayoutPanel tag = container.Controls.Find(prefix + "_" + tagName, false)[0] as FlowLayoutPanel;

                if (tag != null)
                {
                    container.Controls.Remove(tag);
                }
            }
        }

        public void ClearExtensions(FlowLayoutPanel container)
        {
            container.Controls.Clear();
        }

        private void TagItemClick(object sender, EventArgs e)
        {
            Label label = sender as Label;
            FlowLayoutPanel container = label.Parent as FlowLayoutPanel;

            if (container != null)
            {
                if (!((TagItem)container.Tag).Selected)
                {
                    //Label contentLabel = container.Controls.Find("TAG_LABEL", false)[0] as Label;
                    //if (contentLabel != null)
                    //{
                    //label.BackColor = Theme.GetInstance().AccentColor,;
                    //}
                    //((TagItem)container.Tag).Selected = true;
                    //SelectedTags.Add(container);
                }
                else
                {

                    //label.BackColor = Color.White;
                    //}
                    //((TagItem)container.Tag).Selected = false;
                    //SelectedTags.Remove(container);
                }

                //ToolStripButtonRemoveSelectedTags.Enabled = SelectedTags.Count > 0;
            }
        }

        private void TagFocused(object sender, EventArgs e)
        {

        }

        private void TagLostFocus(object sender, EventArgs e)
        {

        }

        private void ExtCloseButtonClick(object sender, System.EventArgs e)
        {
            if (((PictureBox)sender).Tag != null)
            {
                var tag = ((PictureBox)sender).Tag as FlowLayoutPanel;
                if (tag != null && tag.Parent.Name == "ExtensionList")
                {
                    ImageFileExtensions.Remove(((TagItem)(tag as FlowLayoutPanel).Tag).Tag);
                    ExtensionList.Controls.Remove(tag);
                }
                else if (tag != null && tag.Parent.Name == "FilenameList")
                {
                    FilteredFileNames.Remove(((TagItem)(tag as FlowLayoutPanel).Tag).Tag);
                    FilenameList.Controls.Remove(tag);
                }



            }
        }

        private void CustomFieldsDataGrid_CellMouseDown(object sender, DataGridViewCellMouseEventArgs e)
        {

        }

        private void CheckBoxWriteIndex_CheckedChanged(object sender, EventArgs e)
        {
            bool enabled = CheckBoxWriteIndex.Checked;

            CheckBoxCompatibilityMode.Enabled = enabled;
            CheckBoxCompatibilityMode.Checked = !enabled;
            if (enabled)
            {
                CheckBoxCompatibilityMode.Checked = CompatibilityMode;
            }

        }

        private void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0)
            {
                return;
            }

            if (sender as ComboBox == null)
            {
                return;
            }

            Pen pen = new Pen(Theme.GetInstance().TextColor, 1);
            Font font = ((ComboBox)sender).Font; //new Font("Verdana", 9f, FontStyle.Regular);
            SolidBrush tb = new SolidBrush(Theme.GetInstance().TextColor);

            if (e.State.HasFlag(DrawItemState.Selected))
            {
                e.Graphics.FillRectangle(new SolidBrush(Theme.GetInstance().AccentColor), e.Bounds);
                tb = new SolidBrush(Theme.GetInstance().SelectionTextColor);
            }
            else
            {
                e.Graphics.FillRectangle(new SolidBrush(Theme.GetInstance().InputFieldColor), e.Bounds);
            }

            String icon = ((ComboBox)sender).Tag as String;

            if (ComboIcons.Images.ContainsKey(icon))
            {
                Image img = ComboIcons.Images[icon];
                e.Graphics.DrawImage(img, new Point(e.Bounds.X, e.Bounds.Y + 1));
                e.Graphics.DrawString(((ComboBox)sender).Items[e.Index].ToString(), font, tb, new PointF(e.Bounds.X + 18, e.Bounds.Y));
            }
            else
            {
                e.Graphics.DrawString(((ComboBox)sender).Items[e.Index].ToString(), font, tb, new PointF(e.Bounds.X, e.Bounds.Y ));
            }
        }

        private void Button3_Click(object sender, EventArgs e)
        {
            if (FilenamesTextbox.Text.Trim(' ').Length > 0)
            {
                FilteredFileNames.Add(FilenamesTextbox.Text.ToLower());
                AddExt(CreateExt(FilenamesTextbox.Text.ToLower(), "FN", FilenameList), FilenameList);
                //AddTag(ExtensionTextBox.Text);
                FilenamesTextbox.Text = string.Empty;
            }
            FilenamesTextbox.Focus();
        }

        private void FilenamesTextbox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Return)
            {
                if (FilenamesTextbox.Text.Trim(' ').Length > 0)
                {
                    FilteredFileNames.Add(FilenamesTextbox.Text.ToLower());
                    AddExt(CreateExt(FilenamesTextbox.Text.ToLower(), "FN", FilenameList), FilenameList);
                    FilenamesTextbox.Text = string.Empty;

                }
                e.SuppressKeyPress = true;
                e.Handled = true;
            }
        }

        private void SettingsDialog_Load(object sender, EventArgs e)
        {

        }

        private void CheckboxAutoUpdate_CheckedChanged(object sender, EventArgs e)
        {
            ComboBoxAutoUpdateInterval.Enabled = CheckboxAutoUpdate.Checked;
        }

        private void ThemeColorsListbox_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                ThemeColorMapping colorConfig = null;
                if (ThemeColorsListbox.SelectedItem != null)
                {
                    colorConfig = ThemeColorsListbox.SelectedItem as ThemeColorMapping;
                    ThemeSelectColorDialog.Color = HTMLColor.ToColor(colorConfig.ColorValue);
                    TextboxSelectedThemeColorValue.Text = colorConfig.ColorValue;
                    PictureBoxColorSelect.BackColor = HTMLColor.ToColor(colorConfig.ColorValue);
                    LabelColorDescription.Text = colorConfig.Description;
                    LastSelectedThemeColorIndex = ThemeColorsListbox.SelectedIndex;
                }
                else
                {

                }

                UpdateExampleColors(colorConfig);
            }
            catch (Exception ex)
            {
                MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_ERROR, ex.Message);
            }
        }

        private void PictureBoxColorSelect_Click(object sender, EventArgs e)
        {
            ColorSelect colorSelect = new ColorSelect(PictureBoxColorSelect.BackColor);

            if (colorSelect.ShowDialog() == DialogResult.OK)
            {
                PictureBoxColorSelect.BackColor = colorSelect.SelectedColor;
                TextboxSelectedThemeColorValue.Text = HTMLColor.ToHexColor(colorSelect.SelectedColor);
                if (ThemeColorsListbox.SelectedItem != null)
                {
                    ThemeColorMapping colorConfig = ThemeColorsListbox.SelectedItem as ThemeColorMapping;
                    colorConfig.ColorValue = TextboxSelectedThemeColorValue.Text;
                    int selectedIndex = ThemeColorsListbox.SelectedIndex;

                    ThemeColorsListbox.Invalidate();
                }
            }
        }

        private void Button4_Click(object sender, EventArgs e)
        {
            if (ThemeColorsListbox.SelectedItem != null)
            {
                ThemeColorMapping colorConfig = ThemeColorsListbox.SelectedItem as ThemeColorMapping;
                colorConfig.ColorValue = colorConfig.DefaultValue;
                PictureBoxColorSelect.BackColor = HTMLColor.ToColor(colorConfig.ColorValue);
                TextboxSelectedThemeColorValue.Text = colorConfig.ColorValue;

                ThemeColorsListbox.Invalidate();
            }
        }

        private void TextboxSelectedThemeColorValue_TextChanged(object sender, EventArgs e)
        {

            if (ThemeColorsListbox.SelectedItem != null)
            {
                ThemeColorMapping colorConfig = ThemeColorsListbox.SelectedItem as ThemeColorMapping;

                try
                {
                    PictureBoxColorSelect.BackColor = HTMLColor.ToColor(TextboxSelectedThemeColorValue.Text);

                    colorConfig.ColorValue = TextboxSelectedThemeColorValue.Text;

                    LastSelectedThemeColorIndex = ThemeColorsListbox.SelectedIndex;
                    ThemeColorsListbox.Invalidate();

                }
                catch (Exception ex)
                {
                    PictureBoxColorSelect.BackColor = HTMLColor.ToColor("#000000");

                }
            }
        }

        private void ExampleColor_Click(object sender, EventArgs e)
        {
            Button colorSwatch = sender as Button;

            PictureBoxColorSelect.BackColor = colorSwatch.BackColor;
            TextboxSelectedThemeColorValue.Text = HTMLColor.ToHexColor(colorSwatch.BackColor);
            if (ThemeColorsListbox.SelectedItem != null)
            {
                ThemeColorMapping colorConfig = ThemeColorsListbox.SelectedItem as ThemeColorMapping;
                colorConfig.ColorValue = TextboxSelectedThemeColorValue.Text;
                int selectedIndex = ThemeColorsListbox.SelectedIndex;

                ThemeColorsListbox.Invalidate();
            }
        }

        private void UpdateExampleColors(ThemeColorMapping colorConfig)
        {
            if (colorConfig == null)
            {
                return;
            }

            ExampleColorsFlowLayout.Controls.Clear();

            foreach (string example in colorConfig.ExampleValues)
            {
                if (example != null)
                {
                    Button newExample = new Button();
                    newExample.FlatStyle = FlatStyle.Flat;
                    newExample.FlatAppearance.BorderColor = Color.Black;
                    newExample.FlatAppearance.BorderSize = 1;

                    newExample.BackColor = HTMLColor.ToColor(example);
                    newExample.Width = 20;
                    newExample.Height = 20;
                    newExample.Margin = new Padding(10, 8, 10, 8);
                    newExample.Cursor = Cursors.Hand;
                    //newExample.
                    newExample.Click += ExampleColor_Click;

                    SettingsTooltip.SetToolTip(newExample, Colors.GetColorName(example));

                    ExampleColorsFlowLayout.Controls.Add(newExample);

                }
            }
        }

        private void ComboBoxRomajiServices_SelectedValueChanged(object sender, EventArgs e)
        {

            //TextBoxRomajiServiceDescription.Text = config.Description;

        }

        private void ComboBoxRomajiServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            string key = (ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig)?.Label;

            RomajiEditorConfig config = RomajiServicesConfigs.FirstOrDefault(c => c.Label == key, new RomajiEditorConfig()
            {
                Label = "<Custom>",
                Method = RomajiEditorConfig.MethodPost,
                ContentType = "application/json"
            });

            if (config.Label != "<Custom>")
            {
                TextBoxRomajiServiceUrl.ReadOnly = true;
                RadioRomajiMethodGet.Enabled = false;
                RadioRomajiMethodPost.Enabled = false;
                ComboBoxRomajiServiceContentType.Enabled = false;
                TextBoxRomajiServiceParameter.ReadOnly = true;
                TextBoxRomajiServiceHtmlSelector.ReadOnly = true;
                CheckBoxHtmlContent.Enabled = false;
            }
            else
            {
                TextBoxRomajiServiceUrl.ReadOnly = false;
                RadioRomajiMethodGet.Enabled = true;
                RadioRomajiMethodPost.Enabled = true;
                ComboBoxRomajiServiceContentType.Enabled = true;
                TextBoxRomajiServiceParameter.ReadOnly = false;
                TextBoxRomajiServiceHtmlSelector.ReadOnly = false;
                CheckBoxHtmlContent.Enabled = true;
            }

            TextBoxRomajiServiceUrl.Text = config.Url;

            switch (config.Method)
            {
                case RomajiEditorConfig.MethodGet:
                    RadioRomajiMethodGet.Checked = true;
                    break;
                case RomajiEditorConfig.MethodPost:
                    RadioRomajiMethodPost.Checked = true;
                    break;
                default:
                    RadioRomajiMethodGet.Checked = true;
                    break;
            }

            int selectedIndex = ComboBoxRomajiServiceContentType.Items.IndexOf(config.ContentType);
            if (selectedIndex >= 0)
            {
                ComboBoxRomajiServiceContentType.SelectedIndex = selectedIndex;
            }

            TextBoxRomajiServiceParameter.Text = config.Parameter;
            TextBoxRomajiServiceHtmlSelector.Text = config.HtmlElementSelector;

            CheckBoxHtmlContent.Checked = config.AuthorizationRequired;

            int authTypeIndex = ComboBoxRomajiAuthType.Items.IndexOf(config.AuthorizationType);
            ComboBoxRomajiAuthType.SelectedIndex = authTypeIndex >= 0 ? authTypeIndex : 0;

            TextBoxRomajiAuthHeaderKey.Text = config.AuthorizationHeaderKey ?? "Authorization";
            TextBoxRomajiAccessToken.Text = config.AccessToken ?? string.Empty;
            TextBoxRomajiUsername.Text = config.Username ?? string.Empty;
            TextBoxRomajiPassword.Text = config.Password ?? string.Empty;

            UpdateRomajiAuthControlsState(config);
        }

        private void UpdateRomajiAuthControlsState(RomajiEditorConfig config)
        {
            bool isCustomAndAuthEnabled = config != null && config.Label == "<Custom>" && config.AuthorizationRequired;

            ComboBoxRomajiAuthType.Enabled = isCustomAndAuthEnabled;

            if (!isCustomAndAuthEnabled)
            {
                TextBoxRomajiAuthHeaderKey.Enabled = false;
                TextBoxRomajiAuthHeaderKey.ReadOnly = true;
                TextBoxRomajiAccessToken.Enabled = false;
                TextBoxRomajiAccessToken.ReadOnly = true;
                TextBoxRomajiUsername.Enabled = false;
                TextBoxRomajiUsername.ReadOnly = true;
                TextBoxRomajiPassword.Enabled = false;
                TextBoxRomajiPassword.ReadOnly = true;
                return;
            }

            string authType = ComboBoxRomajiAuthType.SelectedItem as string;
            bool isBasicAuth = authType == RomajiEditorConfig.AuthorizationHeaderBasic;
            bool isCustomHeaderAuth = authType == RomajiEditorConfig.AuthorizationHeaderCustom;

            TextBoxRomajiAuthHeaderKey.Enabled = isCustomHeaderAuth;
            TextBoxRomajiAuthHeaderKey.ReadOnly = !isCustomHeaderAuth;
            TextBoxRomajiAccessToken.Enabled = !isBasicAuth;
            TextBoxRomajiAccessToken.ReadOnly = isBasicAuth;
            TextBoxRomajiUsername.Enabled = isBasicAuth;
            TextBoxRomajiUsername.ReadOnly = !isBasicAuth;
            TextBoxRomajiPassword.Enabled = isBasicAuth;
            TextBoxRomajiPassword.ReadOnly = !isBasicAuth;
        }

        private void TextBoxRomajiServiceUrl_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.Url = TextBoxRomajiServiceUrl.Text;
            }
        }

        private void TextBoxRomajiServiceParameter_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.Parameter = TextBoxRomajiServiceParameter.Text;
            }
        }

        private void TextBoxRomajiServiceHtmlSelector_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.HtmlElementSelector = TextBoxRomajiServiceHtmlSelector.Text;
            }
        }

        private void CheckBoxHtmlContent_CheckStateChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.AuthorizationRequired = CheckBoxHtmlContent.Checked;
                if (config.AuthorizationRequired && ComboBoxRomajiAuthType.SelectedItem is string authType)
                {
                    config.AuthorizationType = authType;
                }
            }

            UpdateRomajiAuthControlsState(config);
        }

        private void ComboBoxRomajiAuthType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.AuthorizationType = ComboBoxRomajiAuthType.SelectedItem as string;
            }

            UpdateRomajiAuthControlsState(config);
        }

        private void TextBoxRomajiAuthHeaderKey_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.AuthorizationHeaderKey = TextBoxRomajiAuthHeaderKey.Text;
            }
        }

        private void TextBoxRomajiAccessToken_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.AccessToken = TextBoxRomajiAccessToken.Text;
            }
        }

        private void TextBoxRomajiUsername_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.Username = TextBoxRomajiUsername.Text;
            }
        }

        private void TextBoxRomajiPassword_TextChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.Password = TextBoxRomajiPassword.Text;
            }
        }

        private void ComboBoxRomajiServiceContentType_SelectedIndexChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.ContentType = ComboBoxRomajiServiceContentType.SelectedItem as string;
            }
        }

        private void RadioRomajiMethodGet_CheckedChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.Method = RomajiEditorConfig.MethodGet;
            }
        }

        private void RadioRomajiMethodPost_CheckedChanged(object sender, EventArgs e)
        {
            RomajiEditorConfig config = ComboBoxRomajiServices.SelectedItem as RomajiEditorConfig;

            if (config != null && config.Label == "<Custom>")
            {
                config.Method = RomajiEditorConfig.MethodPost;
            }
        }
    }
}
