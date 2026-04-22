#region Using directives

using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Win32;

#endregion

namespace Common.Doc
{
    /// <summary>
    ///     Class allows to keep last window state in Registry
    ///     and restore it when form is loaded.
    ///     Source: Saving and Restoring the Location, Size and
    ///     Windows State of a .NET Form
    ///     By Joel Matthias
    ///     Downloaded from http://www.codeproject.com
    ///     Using:
    ///     1. Add class member to the owner form:
    ///     private PersistWindowState persistState;
    ///     2. Create it in the form constructor:
    ///     persistState = new PersistWindowState("Software\\MyCompany\\MyProgram", this);
    /// </summary>
    public class PersistWindowState
    {
        #region Constructor

        /// <summary>
        ///     Initialization
        /// </summary>
        /// <param name="sRegPath"></param>
        /// <param name="owner"></param>
        public PersistWindowState(string path, Form owner)
        {
            if (path == null || path.Length == 0)
                registryPath = "Software\\Unknown";
            else
                registryPath = path;

            if (!registryPath.EndsWith("\\"))
                registryPath += "\\";

            registryPath += "MainForm";

            ownerForm = owner;

            // subscribe to parent form's events

            ownerForm.Closing += OnClosing;
            ownerForm.Resize += OnResize;
            ownerForm.Move += OnMove;
            ownerForm.Load += OnLoad;

            // get initial width and height in case form is never resized
            normalWidth = ownerForm.Width;
            normalHeight = ownerForm.Height;
        }

        #endregion

        #region Properties

        /// <summary>
        ///     AllowSaveMinimized property (default value false)
        /// </summary>
        public bool AllowSaveMinimized { get; set; } = false;

        #endregion

        #region Members

        private readonly Form ownerForm; // reference to owner form
        private readonly string registryPath; // path in Registry where state information is kept

        // Form state parameters:
        private int normalLeft;

        private int normalTop;
        private int normalWidth;
        private int normalHeight;

        // FormWindowState is enumeration from System.Windows.Forms Namespace
        // Contains 3 members: Maximized, Minimized and Normal.
        private FormWindowState windowState = FormWindowState.Normal;

        // if allowSaveMinimized is true, form closed in minimal state
        // is loaded next time in minimal state.

        #endregion

        #region Event Handlers

        /// <summary>
        ///     Parent form is resized.
        ///     Keep current size.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnResize(object sender, EventArgs e)
        {
            // save width and height
            if (ownerForm.WindowState == FormWindowState.Normal)
            {
                normalWidth = ownerForm.Width;
                normalHeight = ownerForm.Height;
            }
        }

        /// <summary>
        ///     Parent form is moved.
        ///     Keep current window position.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnMove(object sender, EventArgs e)
        {
            // save position
            if (ownerForm.WindowState == FormWindowState.Normal)
            {
                normalLeft = ownerForm.Left;
                normalTop = ownerForm.Top;
            }

            // save state
            windowState = ownerForm.WindowState;
        }

        /// <summary>
        ///     Parent form is closing.
        ///     Keep last state in Registry.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnClosing(object sender, CancelEventArgs e)
        {
            // save position, size and state
            var key = Registry.CurrentUser.CreateSubKey(registryPath);
            key.SetValue("Left", normalLeft);
            key.SetValue("Top", normalTop);
            key.SetValue("Width", normalWidth);
            key.SetValue("Height", normalHeight);

            // check if we are allowed to save the state as minimized (not normally)
            if (!AllowSaveMinimized)
                if (windowState == FormWindowState.Minimized)
                    windowState = FormWindowState.Normal;

            key.SetValue("WindowState", (int)windowState);
        }

        /// <summary>
        ///     Parent form is loaded.
        ///     Read last state from Registry and set it to form.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnLoad(object sender, EventArgs e)
        {
            // attempt to read state from registry
            var key = Registry.CurrentUser.OpenSubKey(registryPath);
            if (key != null)
            {
                var left = (int)key.GetValue("Left", ownerForm.Left);
                var top = (int)key.GetValue("Top", ownerForm.Top);
                var width = (int)key.GetValue("Width", ownerForm.Width);
                var height = (int)key.GetValue("Height", ownerForm.Height);
                var windowState = (FormWindowState)
                    key.GetValue("WindowState", (int)ownerForm.WindowState);

                ownerForm.Location = new Point(left, top);
                ownerForm.Size = new Size(width, height);
                ownerForm.WindowState = windowState;
            }
        }

        #endregion
    }
}