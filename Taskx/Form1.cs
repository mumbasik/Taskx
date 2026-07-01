using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Taskx
{
    public partial class Form1 : Form
    {
        private HashSet<string> bannedWords = new HashSet<string>();
        private bool isPaused = false;
        private string pathDirectory = string.Empty;
        private static int currentProgress = 0;
        private static readonly object lockObject = new object();

        public Form1()
        {
            InitializeComponent();
            buttonContinue.Enabled = false;
            buttonPause.Enabled = false;
            buttonStop.Enabled = false;
        }

        private void buttonLoadFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string text = File.ReadAllText(openFileDialog.FileName);
                    string[] wordsFromFile = text.Split(new[] { ' ', '\n', '\r', ',', '.', ';', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

                    foreach (string word in wordsFromFile)
                    {
                        bannedWords.Add(word);
                    }
                    labelBannedWords.Text = "File has been uploaded";
                }
            }
        }

        private void buttonDirectory_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog())
            {
                if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
                {
                    pathDirectory = folderBrowserDialog.SelectedPath;
                    labelDirectory.Text = "Directory has been uploaded";
                }
            }
        }

        private void backgroundWorker_DoWork(object sender, DoWorkEventArgs e)
        {
            var files = GetAllFiles(pathDirectory, "*.txt");
            var totalFiles = files.Count;

            foreach (var file in files)
            {
                Thread.Sleep(2000);
                while (isPaused)
                {
                    if (backgroundWorker.CancellationPending)
                    {
                        e.Cancel = true;
                        return;
                    }
                }

                lock (lockObject)
                {
                    currentProgress++;
                }

                var percentComplete = (int)((double)currentProgress / totalFiles * 100);
                backgroundWorker.ReportProgress(percentComplete);

                if (backgroundWorker.CancellationPending)
                {
                    e.Cancel = true;
                    break;
                }
                try
                {
                    string reportPath = Path.Combine(pathDirectory, "Report.txt");
                    bool wordFound = false;
                    string text = File.ReadAllText(file);
                    using (StreamWriter reportFile = new StreamWriter(reportPath, true))
                    {
                        foreach (var word in bannedWords)
                        {
                            if (text.IndexOf(word, StringComparison.OrdinalIgnoreCase) >= 0)
                            {
                                text = ReplaceIgnoreCase(text, word, "*******");
                                reportFile.WriteLine($"Word {word} has been found in file {file}");
                                wordFound = true;
                            }
                            else
                            {
                                reportFile.WriteLine($"Word {word} has not been found in file {file}");
                            }
                        }
                    }
                    if (wordFound)
                    {
                        Result.Invoke(new Action(() =>
                        {
                            string newPath = file.Replace(".txt", "_new.txt");
                            File.WriteAllText(newPath, text);
                        }));
                    }
                }
                catch (Exception ex)
                {
                    Result.Invoke(new Action(() => Result.Items.Add($"Error reading file {file}: {ex.Message}")));
                }

            }
        }

        private void backgroundWorker_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressProcess.Value = e.ProgressPercentage;
        }

        private void backgroundWorker_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Cancelled)
            {
                Result.Invoke(new Action(() => Result.Items.Add("Task Canceled")));
            }
            else if (e.Error != null)
            {
                Result.Invoke(new Action(() => Result.Items.Add(e.Error.Message)));
            }
            else if (!isPaused)
            {
                Result.Invoke(new Action(() =>
                {
                    Result.Items.Add("Task Completed");
                    buttonStartFind.Enabled = true;
                    buttonPause.Enabled = false;
                    buttonContinue.Enabled = false;
                    buttonStop.Enabled = false;
                    currentProgress = 0;
                    progressProcess.Value = 0;
                    labelDirectory.Text = " ";
                    textBoxBannedWords.Text = " ";
                    labelBannedWords.Text = " ";
                    labelInfo.Text = " ";
                }));
            }

        }

        private void buttonStartFind_Click(object sender, EventArgs e)
        {
            if (!backgroundWorker.IsBusy)
            {
                LoadWordsFromTextBox();

                if (bannedWords.Count == 0)
                {
                    MessageBox.Show("Please, enter the word or load which you want to find");
                }
                else if (string.IsNullOrEmpty(pathDirectory))
                {
                    MessageBox.Show("Please, select the directory");
                }
                else
                {
                    isPaused = false;

                    progressProcess.Value = 0;
                    backgroundWorker.RunWorkerAsync();
                    Result.Items.Clear();

                    buttonStop.Enabled = true;
                    buttonPause.Enabled = true;
                    buttonStartFind.Enabled = false;
                    buttonContinue.Enabled = false;
                    labelInfo.Text = "Searching is started";
                }
            }
        }
        private void buttonStop_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy)
            {
                lock (lockObject)
                {
                    backgroundWorker.CancelAsync();
                    bannedWords.Clear();
                    textBoxBannedWords.Text = " ";
                    labelInfo.Text = " ";
                    labelBannedWords.Text = " ";
                    labelDirectory.Text = " ";
                    currentProgress = 0;
                    progressProcess.Value = 0;
                    isPaused = true;
                    buttonContinue.Enabled = false;
                    buttonPause.Enabled = false;
                    buttonStartFind.Enabled = true;
                    buttonStop.Enabled = false;
                }
            }
        }

        private void buttonPause_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy)
            {
                lock (lockObject)
                {
                    isPaused = true;
                    labelInfo.Text = "Searching Paused";
                    buttonStartFind.Enabled = false;
                    buttonPause.Enabled = false;
                    buttonContinue.Enabled = true;
                    buttonStop.Enabled = true;
                }
            }
            Thread.Sleep(100);

        }

        private void buttonContinue_Click(object sender, EventArgs e)
        {
            if (backgroundWorker.IsBusy)
            {
                lock (lockObject)
                {
                    isPaused = false;
                    labelInfo.Invoke(new Action(() => labelInfo.Text = "Return to searching"));
                    buttonContinue.Enabled = false;
                    buttonStartFind.Enabled = false;
                    buttonPause.Enabled = true;
                    buttonStop.Enabled = true;
                }
            }

        }

        private List<string> GetAllFiles(string directory, string searchPattern)
        {
            List<string> files = new List<string>();

            try
            {
                files.AddRange(Directory.GetFiles(directory, searchPattern));

                Parallel.ForEach(Directory.GetDirectories(directory), (subDirectory) =>
                {
                    lock (lockObject)
                    {
                        files.AddRange(GetAllFiles(subDirectory, searchPattern));
                    }
                });
            }
            catch (Exception ex)
            {
                Result.Invoke(new Action(() => Result.Items.Add($"Error accessing directory {directory}: {ex.Message}")));
            }

            return files;
        }

        private void LoadWordsFromTextBox()
        {
            string[] wordsFromTextBox = textBoxBannedWords.Text.Split(new[] { ' ', '\n', '\r', ',', '.', ';', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            foreach (string word in wordsFromTextBox)
            {
                bannedWords.Add(word);
            }
        }

        private static string ReplaceIgnoreCase(string input, string search, string replacement)
        {
            if (string.IsNullOrEmpty(search))
                return input;

            var sb = new StringBuilder();
            int previousIndex = 0, index;

            while ((index = input.IndexOf(search, previousIndex, StringComparison.OrdinalIgnoreCase)) != -1)
            {
                sb.Append(input, previousIndex, index - previousIndex);
                sb.Append(replacement);
                previousIndex = index + search.Length;
            }
            sb.Append(input, previousIndex, input.Length - previousIndex);
            return sb.ToString();
        }
    }
}
