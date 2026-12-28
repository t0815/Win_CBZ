using SharpCompress.Common;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Versioning;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Win_CBZ.Data;
using Win_CBZ.Events;
using Win_CBZ.Handler;
using Win_CBZ.Helper;
using static Win_CBZ.MetaData;

namespace Win_CBZ.Tasks
{
    [SupportedOSPlatform("windows")]
    internal class UpdateMetadataTask
    {
        public static Task<TaskResult> UpdatePageMetadata(
            List<Page> pages, 
            MetaData metaData, 
            MetaData.PageIndexVersion pageIndexVersion, 
            EventHandler<GeneralTaskProgressEvent> handler, 
            EventHandler<PageChangedEvent> pageChangedHandler, 
            CancellationToken cancellationToken,
            bool runInBackground = false,
            bool popState = false,
            string id = null,
            List<StackItem> stack = null)
        {
            return new Task<TaskResult>(UpdateMetadataTask.TaskLambda(pages, 
                metaData,
                pageIndexVersion,
                pageChangedHandler,
                handler,
                runInBackground,
                popState,
                id,
                stack
                ), cancellationToken);
        }

        // <description>
        //      This was just a test, to see how to define lambda-functions as variables
        // </description>
        private static Func<object, TaskResult> TaskLambda(
            List<Page> pages, 
            MetaData metaData, 
            MetaData.PageIndexVersion pageIndexVersion,
            EventHandler<PageChangedEvent> pageChangedHandler,
            EventHandler<GeneralTaskProgressEvent> handler = null,
            bool inBackground = false,
            bool popState = false,
            string id = null,
            List<StackItem> stack = null
            )
        {
            Func<object, TaskResult> taskfn = (token) =>
            {
                int current = 1;
                int total = pages.Count;
                TaskResult result = new TaskResult()
                {
                    Stack = stack,
                    Total = total
                };

                List<MetaDataEntryPage> originalPageMetaData = metaData.PageIndex.ToList<MetaDataEntryPage>();

                result.Total = total;
                result.Completed = 0;

                if (pages == null)
                {
                    AppEventHandler.OnMessageLogged(null, new LogMessageEvent(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, Properties.Lang.Strings.LogUnableRebuildIndexNullPages));

                    return result;
                }

                metaData.PageIndex.Clear();

                foreach (Page page in pages)
                {
                    try
                    {
                        if (!page.Deleted)
                        {
                            MetaDataEntryPage newPageEntry = MetaDataVersionFlavorHandler.GetInstance().CreateIndexEntry(page);

                            newPageEntry
                                .SetAttribute(MetaDataEntryPage.COMIC_PAGE_ATTRIBUTE_TYPE, page.ImageType)
                                .SetAttribute(MetaDataEntryPage.COMIC_PAGE_ATTRIBUTE_IMAGE_SIZE, page.Size.ToString())
                                .SetAttribute(MetaDataEntryPage.COMIC_PAGE_ATTRIBUTE_DOUBLE_PAGE, page.DoublePage.ToString());

                            if (page.Format.W > 0 && page.Format.H > 0)
                            {
                                newPageEntry.SetAttribute(MetaDataEntryPage.COMIC_PAGE_ATTRIBUTE_IMAGE_WIDTH, page.Format.W.ToString())
                                    .SetAttribute(MetaDataEntryPage.COMIC_PAGE_ATTRIBUTE_IMAGE_HEIGHT, page.Format.H.ToString());
                            }

                            if (!String.IsNullOrEmpty(page.Bookmark))
                            {
                                newPageEntry.SetAttribute(MetaDataEntryPage.COMIC_PAGE_ATTRIBUTE_BOOKMARK, page.Bookmark);
                            }

                            metaData.PageIndex.Add(newPageEntry);

                            handler?.Invoke(null, new GeneralTaskProgressEvent(
                                    GeneralTaskProgressEvent.TASK_UPDATE_PAGE_INDEX,
                                    GeneralTaskProgressEvent.TASK_STATUS_RUNNING,
                                    Properties.Lang.Strings.UpdateIndexMetadataStatus,
                                    current,
                                    total,
                                    popState, 
                                    inBackground,
                                    id                                   
                                ));

                            result.Completed = current;

                            pageChangedHandler?.Invoke(null, new PageChangedEvent(page, null, PageChangedEvent.IMAGE_STATUS_CHANGED));
                            
                            if (((CancellationToken)token).IsCancellationRequested)
                            {
                                break;
                            }

                            current++;

                            System.Threading.Thread.Sleep(3);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageLogger.Instance.Log(LogMessageEvent.LOGMESSAGE_TYPE_WARNING, string.Format(Properties.Lang.Strings.LogErrorRebuildingPageMetadata, page.Name, ex.Message));
                        //throw new MetaDataPageEntryException(newPageEntry, "Error rebuilding <pages> metadata for page->" + page.Name + "! [" + ex.Message + "]");
                    }
                }

                metaData.IndexVersionSpecification = pageIndexVersion;

                handler?.Invoke(null, new GeneralTaskProgressEvent(
                        GeneralTaskProgressEvent.TASK_UPDATE_PAGE_INDEX,
                        GeneralTaskProgressEvent.TASK_STATUS_COMPLETED,
                        Properties.Lang.Strings.StatusReady,
                        current,
                        total,
                        popState, 
                        inBackground,
                        id
                    ));

                return result;
            };

            return taskfn;
        }
    }
}
