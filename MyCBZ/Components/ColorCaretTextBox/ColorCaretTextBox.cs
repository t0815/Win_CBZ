using System;
using System.ComponentModel;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Runtime.Versioning;
using System.Windows.Forms;

namespace Win_CBZ.Components.ColorCaretTextBox
{
    [SupportedOSPlatform("windows")]
    public class ColorCaretTextBox : TextBox
    {
        private const int WM_SETFOCUS = 0x0007;

        private Color _caretColor = Color.Empty;
        private int _caretWidth = 2;
        private bool _useXorColorCompensation = true;
        private IntPtr _caretBitmapHandle = IntPtr.Zero;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool CreateCaret(IntPtr hWnd, IntPtr hBitmap, int nWidth, int nHeight);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ShowCaret(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyCaret();

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern bool DeleteObject(IntPtr hObject);

        [Category("Appearance")]
        [Description("The color of the typing caret. Set to Empty to use the default system caret.")]
        [DefaultValue(typeof(Color), "")]
        public Color CaretColor
        {
            get => _caretColor;
            set
            {
                if (_caretColor != value)
                {
                    _caretColor = value;
                    if (Focused)
                    {
                        UpdateCustomCaret();
                    }
                }
            }
        }

        [Category("Appearance")]
        [Description("The width of the custom typing caret in pixels.")]
        [DefaultValue(2)]
        public int CaretWidth
        {
            get => _caretWidth;
            set
            {
                int clamped = Math.Max(1, value);
                if (_caretWidth != clamped)
                {
                    _caretWidth = clamped;
                    if (Focused)
                    {
                        UpdateCustomCaret();
                    }
                }
            }
        }

        [Category("Appearance")]
        [Description("XOR-compensates the caret bitmap color against BackColor so it renders accurately on Win32 EDIT controls.")]
        [DefaultValue(true)]
        public bool UseXorColorCompensation
        {
            get => _useXorColorCompensation;
            set
            {
                if (_useXorColorCompensation != value)
                {
                    _useXorColorCompensation = value;
                    if (Focused)
                    {
                        UpdateCustomCaret();
                    }
                }
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_SETFOCUS && !_caretColor.IsEmpty && IsHandleCreated)
            {
                UpdateCustomCaret();
            }
        }

        protected override void OnLostFocus(EventArgs e)
        {
            ReleaseCustomCaret();
            base.OnLostFocus(e);
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (Focused)
            {
                UpdateCustomCaret();
            }
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            if (Focused)
            {
                UpdateCustomCaret();
            }
        }

        protected override void Dispose(bool disposing)
        {
            ReleaseCustomCaret();
            base.Dispose(disposing);
        }

        private void UpdateCustomCaret()
        {
            if (!IsHandleCreated || !Focused)
            {
                return;
            }

            if (_caretColor.IsEmpty)
            {
                ReleaseCustomCaret();
                int defaultHeight = Math.Max(1, Font.Height);
                CreateCaret(Handle, IntPtr.Zero, 1, defaultHeight);
                ShowCaret(Handle);
                return;
            }

            int height = Math.Max(1, Font.Height);
            Color effectiveColor = _useXorColorCompensation
                ? Color.FromArgb(
                    _caretColor.R ^ BackColor.R,
                    _caretColor.G ^ BackColor.G,
                    _caretColor.B ^ BackColor.B)
                : _caretColor;

            IntPtr oldHandle = _caretBitmapHandle;
            using (Bitmap caretBitmap = new Bitmap(_caretWidth, height))
            using (Graphics g = Graphics.FromImage(caretBitmap))
            {
                g.Clear(effectiveColor);
                _caretBitmapHandle = caretBitmap.GetHbitmap();
            }

            DestroyCaret();
            CreateCaret(Handle, _caretBitmapHandle, _caretWidth, height);
            ShowCaret(Handle);

            if (oldHandle != IntPtr.Zero)
            {
                DeleteObject(oldHandle);
            }
        }

        private void ReleaseCustomCaret()
        {
            if (_caretBitmapHandle != IntPtr.Zero)
            {
                if (IsHandleCreated)
                {
                    DestroyCaret();
                }

                DeleteObject(_caretBitmapHandle);
                _caretBitmapHandle = IntPtr.Zero;
            }
        }
    }

    [SupportedOSPlatform("windows")]
    internal sealed class CustomCaretAdapter : NativeWindow, IDisposable
    {
        private const int WM_SETFOCUS = 0x0007;

        private readonly TextBox _target;
        private readonly Color _caretColor;
        private readonly int _caretWidth;
        private readonly bool _useXorColorCompensation;
        private IntPtr _caretBitmapHandle = IntPtr.Zero;
        private bool _disposed;

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool CreateCaret(IntPtr hWnd, IntPtr hBitmap, int nWidth, int nHeight);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool ShowCaret(IntPtr hWnd);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyCaret();

        [DllImport("gdi32.dll", SetLastError = true)]
        private static extern bool DeleteObject(IntPtr hObject);

        public CustomCaretAdapter(TextBox target, Color caretColor, int caretWidth = 2, bool useXorColorCompensation = true)
        {
            _target = target ?? throw new ArgumentNullException(nameof(target));
            _caretColor = caretColor;
            _caretWidth = Math.Max(1, caretWidth);
            _useXorColorCompensation = useXorColorCompensation;

            _target.HandleCreated += OnTargetHandleCreated;
            _target.HandleDestroyed += OnTargetHandleDestroyed;
            _target.LostFocus += OnTargetLostFocus;
            _target.FontChanged += OnTargetAppearanceChanged;
            _target.BackColorChanged += OnTargetAppearanceChanged;
            _target.Disposed += OnTargetDisposed;

            if (_target.IsHandleCreated)
            {
                AssignHandle(_target.Handle);
                if (_target.Focused)
                {
                    UpdateCustomCaret();
                }
            }
        }

        public void ApplyNow()
        {
            if (!_disposed && _target.IsHandleCreated && _target.Focused)
            {
                UpdateCustomCaret();
            }
        }

        protected override void WndProc(ref Message m)
        {
            base.WndProc(ref m);

            if (m.Msg == WM_SETFOCUS && !_caretColor.IsEmpty && _target.IsHandleCreated)
            {
                UpdateCustomCaret();
            }
        }

        private void OnTargetHandleCreated(object sender, EventArgs e)
        {
            if (!_disposed && Handle == IntPtr.Zero)
            {
                AssignHandle(_target.Handle);
            }
        }

        private void OnTargetHandleDestroyed(object sender, EventArgs e)
        {
            ReleaseCustomCaret();
            ReleaseHandle();
        }

        private void OnTargetLostFocus(object sender, EventArgs e)
        {
            ReleaseCustomCaret();
        }

        private void OnTargetAppearanceChanged(object sender, EventArgs e)
        {
            if (!_disposed && _target.Focused)
            {
                UpdateCustomCaret();
            }
        }

        private void OnTargetDisposed(object sender, EventArgs e)
        {
            Dispose();
        }

        private void UpdateCustomCaret()
        {
            if (!_target.IsHandleCreated || !_target.Focused || _caretColor.IsEmpty)
            {
                return;
            }

            int height = Math.Max(1, _target.Font.Height);
            Color effectiveColor = _useXorColorCompensation
                ? Color.FromArgb(
                    _caretColor.R ^ _target.BackColor.R,
                    _caretColor.G ^ _target.BackColor.G,
                    _caretColor.B ^ _target.BackColor.B)
                : _caretColor;

            IntPtr oldHandle = _caretBitmapHandle;
            using (Bitmap caretBitmap = new Bitmap(_caretWidth, height))
            using (Graphics g = Graphics.FromImage(caretBitmap))
            {
                g.Clear(effectiveColor);
                _caretBitmapHandle = caretBitmap.GetHbitmap();
            }

            DestroyCaret();
            CreateCaret(_target.Handle, _caretBitmapHandle, _caretWidth, height);
            ShowCaret(_target.Handle);

            if (oldHandle != IntPtr.Zero)
            {
                DeleteObject(oldHandle);
            }
        }

        private void ReleaseCustomCaret()
        {
            if (_caretBitmapHandle != IntPtr.Zero)
            {
                if (_target.IsHandleCreated)
                {
                    DestroyCaret();
                }

                DeleteObject(_caretBitmapHandle);
                _caretBitmapHandle = IntPtr.Zero;
            }
        }

        public void Dispose()
        {
            if (_disposed)
            {
                return;
            }

            _disposed = true;
            _target.HandleCreated -= OnTargetHandleCreated;
            _target.HandleDestroyed -= OnTargetHandleDestroyed;
            _target.LostFocus -= OnTargetLostFocus;
            _target.FontChanged -= OnTargetAppearanceChanged;
            _target.BackColorChanged -= OnTargetAppearanceChanged;
            _target.Disposed -= OnTargetDisposed;

            ReleaseCustomCaret();
            ReleaseHandle();
        }
    }
}

