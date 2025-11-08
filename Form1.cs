
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace SocialOrganizer
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnBrowseFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog folderBrowser = new FolderBrowserDialog();
            folderBrowser.Description = "Select the root folder for your media assets to organize.";

            if (folderBrowser.ShowDialog() == DialogResult.OK)
            {
                string selectedPath = folderBrowser.SelectedPath;
                txtFolderPath.Text = selectedPath; // Display bath in our TextBox
                lblStatus.Text = $"Status: Folder selected: {selectedPath}"; // Update status label
            }
            else
            {
                lblStatus.Text = "Status: Folder selection cancelled.";
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnStartOrganize_Click(object sender, EventArgs e)
        {
            // 1. Initial UI setup before starting the background task
            lstFiles.Items.Clear();
            progressBarScan.Value = 0; // Reset progress bar
            lblProgressPercentage.Text = "0%"; // Reset percentage label
            lblStatus.Text = "Status: Preparing to scan...";

            string folderPath = txtFolderPath.Text;

            // 2. Basic validation (still on UI thread)
            if (string.IsNullOrWhiteSpace(folderPath))
            {
                MessageBox.Show("Please select a folder first!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStatus.Text = "Status: No folder selected to scan.";
                return;
            }

            if (!Directory.Exists(folderPath))
            {
                MessageBox.Show("The selected folder does not exist. Please select a valid folder.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Status: Selected folder not found.";
                return;
            }

            // 3. Disable UI elements to prevent user interaction during scan
            btnStartOrganize.Enabled = false;
            btnBrowseFolder.Enabled = false;

            // 4. Start the BackgroundWorker, passing the folderPath as an argument
            bgWorkerScanner.RunWorkerAsync(folderPath); // Pass the folderPath to the DoWork method
        }

        private void bgWorkerScanner_DoWork(object sender, DoWorkEventArgs e)
        {
            // Get the folder path passed from RunWorkerAsync
            string folderPath = e.Argument as string;

            // This is important: The result of the background work is stored in e.Result
            // We'll store a list of found media files here.
            List<string> foundMediaFiles = new List<string>();

            try
            {
                // Define accepted media file extensions (case-insensitive)
                List<string> mediaExtensions = new List<string> {
            ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".tiff",
            ".mp4", ".mov", ".avi", ".mkv", ".wmv", ".flv", ".webm"
        };

                // Get all files in the selected directory (and its subdirectories)
                string[] allFiles = Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories);

                // If there are no files, we're done.
                if (allFiles.Length == 0)
                {
                    bgWorkerScanner.ReportProgress(100, "No files found."); // Report 100%
                    e.Result = foundMediaFiles; // Return empty list
                    return;
                }

                // Loop through each found file and check its extension
                for (int i = 0; i < allFiles.Length; i++)
                {
                    string filePath = allFiles[i];
                    string extension = Path.GetExtension(filePath);

                    if (mediaExtensions.Contains(extension.ToLower()))
                    {
                        foundMediaFiles.Add(filePath);
                    }

                    // Calculate progress percentage
                    int progressPercentage = (int)(((double)(i + 1) / allFiles.Length) * 100);

                    // Report progress back to the UI thread
                    // The second argument (userState) can be any object, here we pass the current file path
                    bgWorkerScanner.ReportProgress(progressPercentage, $"Scanning: {Path.GetFileName(filePath)}");
                }

                e.Result = foundMediaFiles; // Store the list of found files as the result of the background work
            }
            catch (UnauthorizedAccessException ex)
            {
                // If an error occurs, store it in e.Result so RunWorkerCompleted can handle it.
                // We're wrapping it in an object[] to pass both the error and a custom message.
                e.Result = new object[] { "UnauthorizedAccessException", ex.Message };
                e.Cancel = true; // Indicate that the task was cancelled due to an error
            }
            catch (Exception ex)
            {
                e.Result = new object[] { "Exception", ex.Message };
                e.Cancel = true;
            }
        }

        private void bgWorkerScanner_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            // Update the progress bar value
            progressBarScan.Value = e.ProgressPercentage;

            // Update the percentage label
            lblProgressPercentage.Text = $"{e.ProgressPercentage}%";

            // Update the main status label with more details from userState
            if (e.UserState is string statusMessage)
            {
                lblStatus.Text = $"Status: {statusMessage}";
            }
        }

        private void bgWorkerScanner_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            // Re-enable UI elements
            btnStartOrganize.Enabled = true;
            btnBrowseFolder.Enabled = true;

            // Check if there was an error during the background operation
            if (e.Error != null)
            {
                MessageBox.Show($"An unexpected error occurred: {e.Error.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                lblStatus.Text = "Status: Scan failed due to an error.";
            }
            else if (e.Cancelled) // Check if the worker was cancelled (e.g., due to our custom error handling in DoWork)
            {
                if (e.Result is object[] errorDetails && errorDetails.Length == 2)
                {
                    string errorType = errorDetails[0] as string;
                    string errorMessage = errorDetails[1] as string;

                    if (errorType == "UnauthorizedAccessException")
                    {
                        MessageBox.Show($"Access Denied: You do not have permission to access some files or folders.\n\nDetails: {errorMessage}", "Permission Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Status: Permission denied during scan.";
                    }
                    else // General exception
                    {
                        MessageBox.Show($"An error occurred: {errorMessage}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        lblStatus.Text = "Status: Scan failed due to an error.";
                    }
                }
                else
                {
                    MessageBox.Show("Scan was cancelled or encountered an unknown error.", "Scan Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    lblStatus.Text = "Status: Scan cancelled.";
                }
            }
            else // The background task completed successfully
            {
                // Get the list of found media files from the e.Result
                if (e.Result is List<string> foundMediaFiles)
                {
                    foreach (string filePath in foundMediaFiles)
                    {
                        lstFiles.Items.Add(filePath); // Add to the ListBox
                    }

                    lblStatus.Text = $"Status: Scan complete! Found {foundMediaFiles.Count} media files.";
                    MessageBox.Show($"Scan finished! Found {foundMediaFiles.Count} media files.", "Scan Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    lblStatus.Text = "Status: Scan completed, but no files were returned.";
                }
            }

            // Ensure progress bar and percentage are at 100% on completion
            progressBarScan.Value = 100;
            lblProgressPercentage.Text = "100%";
        }
    }
}

