using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Win_CBZ.Extensions;

namespace Win_CBZ.Components.CustomDataGridView
{
    [SupportedOSPlatform("windows")]
    public partial class CustomDataGridView : System.Windows.Forms.DataGridView
    {

        public bool DisableArrowNavigationMode { get; set; }
   
        public CustomDataGridView()
        {
            DisableArrowNavigationMode = false;
        }
   
        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (DisableArrowNavigationMode)
            {
                Keys keyCode = keyData & Keys.KeyCode;
                if (keyCode == Keys.Down || keyCode == Keys.Up || keyCode == Keys.Left || keyCode == Keys.Right || keyCode == Keys.Enter)
                {
                    if (EditingControl != null)
                    {
                        return false;
                    }

                    if (keyCode != Keys.Enter)
                    {
                        return true;
                    }
                }
            }

            return base.ProcessDialogKey(keyData);
        }

        protected override bool ProcessDataGridViewKey(KeyEventArgs e)
        {
            if (DisableArrowNavigationMode)
            {
                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up || e.KeyCode == Keys.Left || e.KeyCode == Keys.Right)
                {
                    if (EditingControl != null)
                    {
                        return false;
                    }

                    e.Handled = true;
                    return true;
                }

                if (e.KeyCode == Keys.Enter && EditingControl != null)
                {
                    return false;
                }
            }

            return base.ProcessDataGridViewKey(e);
        }
    }
}
