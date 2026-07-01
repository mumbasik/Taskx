using System.Drawing;
using System.Windows.Forms;

namespace Taskx
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            labelTextBoxBannedWords = new Label();
            textBoxBannedWords = new TextBox();
            buttonLoadFile = new Button();
            buttonStartFind = new Button();
            buttonPause = new Button();
            buttonContinue = new Button();
            buttonStop = new Button();
            progressProcess = new ProgressBar();
            Result = new ListBox();
            backgroundWorker = new System.ComponentModel.BackgroundWorker();
            labelBannedWords = new Label();
            labelResult = new Label();
            labelSearching = new Label();
            labelInfo = new Label();
            buttonDirectory = new Button();
            labelDirectory = new Label();
            SuspendLayout();
            // 
            // labelTextBoxBannedWords
            // 
            labelTextBoxBannedWords.AutoSize = true;
            labelTextBoxBannedWords.Location = new Point(364, 9);
            labelTextBoxBannedWords.Name = "labelTextBoxBannedWords";
            labelTextBoxBannedWords.Size = new Size(115, 15);
            labelTextBoxBannedWords.TabIndex = 0;
            labelTextBoxBannedWords.Text = "Enter banned words:";
            // 
            // textBoxBannedWords
            // 
            textBoxBannedWords.Location = new Point(364, 24);
            textBoxBannedWords.Multiline = true;
            textBoxBannedWords.Name = "textBoxBannedWords";
            textBoxBannedWords.Size = new Size(402, 89);
            textBoxBannedWords.TabIndex = 1;
            // 
            // buttonLoadFile
            // 
            buttonLoadFile.Location = new Point(12, 27);
            buttonLoadFile.Name = "buttonLoadFile";
            buttonLoadFile.Size = new Size(170, 23);
            buttonLoadFile.TabIndex = 2;
            buttonLoadFile.Text = "Load File with banned words";
            buttonLoadFile.UseVisualStyleBackColor = true;
            buttonLoadFile.Click += buttonLoadFile_Click;
            // 
            // buttonStartFind
            // 
            buttonStartFind.Location = new Point(364, 119);
            buttonStartFind.Name = "buttonStartFind";
            buttonStartFind.Size = new Size(96, 23);
            buttonStartFind.TabIndex = 3;
            buttonStartFind.Text = "Start Find";
            buttonStartFind.UseVisualStyleBackColor = true;
            buttonStartFind.Click += buttonStartFind_Click;
            // 
            // buttonPause
            // 
            buttonPause.Location = new Point(466, 119);
            buttonPause.Name = "buttonPause";
            buttonPause.Size = new Size(96, 23);
            buttonPause.TabIndex = 4;
            buttonPause.Text = "Pause";
            buttonPause.UseVisualStyleBackColor = true;
            buttonPause.Click += buttonPause_Click;
            // 
            // buttonContinue
            // 
            buttonContinue.Location = new Point(568, 119);
            buttonContinue.Name = "buttonContinue";
            buttonContinue.Size = new Size(96, 23);
            buttonContinue.TabIndex = 5;
            buttonContinue.Text = "Continue";
            buttonContinue.UseVisualStyleBackColor = true;
            buttonContinue.Click += buttonContinue_Click;
            // 
            // buttonStop
            // 
            buttonStop.Location = new Point(670, 119);
            buttonStop.Name = "buttonStop";
            buttonStop.Size = new Size(96, 23);
            buttonStop.TabIndex = 7;
            buttonStop.Text = "Stop";
            buttonStop.UseVisualStyleBackColor = true;
            buttonStop.Click += buttonStop_Click;
            // 
            // progressProcess
            // 
            progressProcess.Location = new Point(78, 382);
            progressProcess.Name = "progressProcess";
            progressProcess.Size = new Size(688, 23);
            progressProcess.TabIndex = 8;
            // 
            // Result
            // 
            Result.FormattingEnabled = true;
            Result.ItemHeight = 15;
            Result.Location = new Point(364, 173);
            Result.Name = "Result";
            Result.Size = new Size(402, 169);
            Result.TabIndex = 9;
            // 
            // backgroundWorker
            // 
            backgroundWorker.WorkerReportsProgress = true;
            backgroundWorker.WorkerSupportsCancellation = true;
            backgroundWorker.DoWork += backgroundWorker_DoWork;
            backgroundWorker.ProgressChanged += backgroundWorker_ProgressChanged;
            backgroundWorker.RunWorkerCompleted += backgroundWorker_RunWorkerCompleted;
            // 
            // labelBannedWords
            // 
            labelBannedWords.AutoSize = true;
            labelBannedWords.Location = new Point(12, 52);
            labelBannedWords.Name = "labelBannedWords";
            labelBannedWords.Size = new Size(0, 15);
            labelBannedWords.TabIndex = 10;
            // 
            // labelResult
            // 
            labelResult.AutoSize = true;
            labelResult.Location = new Point(364, 155);
            labelResult.Name = "labelResult";
            labelResult.Size = new Size(108, 15);
            labelResult.TabIndex = 11;
            labelResult.Text = "Result of Searching";
            // 
            // labelSearching
            // 
            labelSearching.AutoSize = true;
            labelSearching.Location = new Point(5, 386);
            labelSearching.Name = "labelSearching";
            labelSearching.Size = new Size(67, 15);
            labelSearching.TabIndex = 12;
            labelSearching.Text = "Searching -";
            // 
            // labelInfo
            // 
            labelInfo.AutoSize = true;
            labelInfo.Location = new Point(12, 127);
            labelInfo.Name = "labelInfo";
            labelInfo.Size = new Size(0, 15);
            labelInfo.TabIndex = 13;
            // 
            // buttonDirectory
            // 
            buttonDirectory.Location = new Point(12, 70);
            buttonDirectory.Name = "buttonDirectory";
            buttonDirectory.Size = new Size(170, 21);
            buttonDirectory.TabIndex = 14;
            buttonDirectory.Text = "Select directory";
            buttonDirectory.UseVisualStyleBackColor = true;
            buttonDirectory.Click += buttonDirectory_Click;
            // 
            // labelDirectory
            // 
            labelDirectory.AutoSize = true;
            labelDirectory.Location = new Point(12, 94);
            labelDirectory.Name = "labelDirectory";
            labelDirectory.Size = new Size(0, 15);
            labelDirectory.TabIndex = 15;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(labelDirectory);
            Controls.Add(buttonDirectory);
            Controls.Add(labelInfo);
            Controls.Add(labelSearching);
            Controls.Add(labelResult);
            Controls.Add(labelBannedWords);
            Controls.Add(Result);
            Controls.Add(progressProcess);
            Controls.Add(buttonStop);
            Controls.Add(buttonContinue);
            Controls.Add(buttonPause);
            Controls.Add(buttonStartFind);
            Controls.Add(buttonLoadFile);
            Controls.Add(textBoxBannedWords);
            Controls.Add(labelTextBoxBannedWords);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelTextBoxBannedWords;
        private TextBox textBoxBannedWords;
        private Button buttonLoadFile;
        private Button buttonStartFind;
        private Button buttonPause;
        private Button buttonContinue;
        private Button buttonStop;
        private ProgressBar progressProcess;
        private ListBox Result;
        private System.ComponentModel.BackgroundWorker backgroundWorker;
        private Label labelBannedWords;
        private Label labelResult;
        private Label labelSearching;
        private Label labelInfo;
        private Button buttonDirectory;
        private Label labelDirectory;
    }
}

