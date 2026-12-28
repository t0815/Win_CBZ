using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Win_CBZ.Events;
using Win_CBZ.Forms;
using Win_CBZ.Handler;
using Win_CBZ.Result;
using Win_CBZ.Tasks;

namespace Win_CBZ.Helper
{

    [SupportedOSPlatform("windows")]
    internal class UpdateCheckHelper
    {
       
        public const long UPDATE_CHECK_INTERVAL_MONTHLY = 60 * 60 * 24 * 30; // 30 days

        public const long UPDATE_CHECK_INTERVAL_WEEKLY = 60 * 60 * 24 * 7; // 7 days

        public const long UPDATE_CHECK_INTERVAL_DAILY = 60 * 60 * 24; // 1 day


        public static void CheckForUpdates(Control sender, bool silent = false)
        {
            var urls = new List<string>() {
                "https://raw.githubusercontent.com/t0815/win_cbz/master/version.xml" ,
                "https://raw.githubusercontent.com/t0815/Win_CBZ/refs/heads/master/version.xml"
            };

            Task<UpdateCheckTaskResult> updateCheckTask = UpdateCheckTask.CheckForUpdates(urls, silent, AppEventHandler.OnGeneralTaskProgress, TokenStore.GetInstance().RequestCancellationToken(TokenStore.TOKEN_SOURCE_AWAIT_THREADS));

            updateCheckTask.ContinueWith(r =>
            {
                sender.Invoke(new Action(() =>
                {
                    if (r.Result.Status)
                    {

                        try
                        {
                            if ((r.Result.IsNewerVersion && r.Result.Silent) || !r.Result.Silent)
                            {
                                UpdateCheckForm updateCheckForm = new UpdateCheckForm(r.Result);

                                DialogResult res = updateCheckForm.ShowDialog();

                                
                            }
                        }
                        catch (Exception ex)
                        {
                            if (!r.Result.Silent)
                            {
                                ApplicationMessage.Show(string.Format(Properties.Lang.Strings.ErrorCheckingUpdatesDialog, ex.Message), Properties.Lang.Strings.TitleError, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);
                            }

                            MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_ERROR, string.Format(Properties.Lang.Strings.LogErrorCheckingUpdates, ex.Message));
                        }
                        finally
                        {

                        }
                    }
                    else
                    {
                        if (!r.Result.Silent)
                        {
                            ApplicationMessage.Show(string.Format(Properties.Lang.Strings.ErrorCheckingUpdatesDialog, r.Exception?.Message), Properties.Lang.Strings.TitleError, ApplicationMessage.DialogType.MT_ERROR, ApplicationMessage.DialogButtons.MB_OK);
                        }

                        MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_ERROR, string.Format(Properties.Lang.Strings.LogErrorCheckingUpdates, r.Exception?.Message));
                    }

                    AppEventHandler.OnApplicationStateChanged(sender, new ApplicationStatusEvent(Program.ProjectModel, ApplicationStatusEvent.STATE_READY));

                }));


            });

            updateCheckTask.Start();
        }
    }
}
