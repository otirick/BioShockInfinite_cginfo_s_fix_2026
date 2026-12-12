using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace bsi_installer
{
    public class ProgressForm : Form
    {
        private PictureBox pBox1;
        private BackgroundWorker backgroundWorker1;
        public string Folder;
        public int Gtype;

        public ProgressForm(string folder, int gtype)
        {
            this.Folder = folder;
            this.Gtype = gtype;
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(ProgressForm));
            this.pBox1 = new PictureBox();
            this.backgroundWorker1 = new BackgroundWorker();
            ((ISupportInitialize)this.pBox1).BeginInit();
            this.SuspendLayout();

            this.pBox1.Image = (Image)resources.GetObject("pBox1.Image");
            this.pBox1.Location = new Point(21, 23);
            this.pBox1.Name = "pBox1";
            this.pBox1.Size = new Size(0, 32);
            this.pBox1.TabIndex = 0;
            this.pBox1.TabStop = false;

            this.backgroundWorker1.WorkerReportsProgress = true;
            this.backgroundWorker1.DoWork += new DoWorkEventHandler(this.backgroundWorker1_DoWork);
            this.backgroundWorker1.ProgressChanged += new ProgressChangedEventHandler(this.backgroundWorker1_ProgressChanged);
            this.backgroundWorker1.RunWorkerCompleted += new RunWorkerCompletedEventHandler(this.backgroundWorker1_RunWorkerCompleted);

            this.BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            this.ClientSize = new Size(554, 79);
            this.ControlBox = false;
            this.Controls.Add(this.pBox1);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.Name = "ProgressForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Установка текстур";
            this.Shown += new EventHandler(this.ProgressForm_Shown);

            ((ISupportInitialize)this.pBox1).EndInit();
            this.ResumeLayout(false);
        }

        private void ProgressForm_Shown(object sender, EventArgs e)
        {
            this.backgroundWorker1.RunWorkerAsync();
        }

        private void CopyFiles(string srcDirName, string dstRelPath)
        {
            string dstDir = this.Folder + dstRelPath;
            if (!Directory.Exists(dstDir))
            {
                MessageBox.Show("Не найдена папка с игровыми данными", "Ошибка");
                return;
            }
            if (!Directory.Exists(srcDirName))
            {
                return;
            }
            FileInfo[] files = new DirectoryInfo(srcDirName).GetFiles();
            for (int i = 0; i < files.Length; i++)
            {
                File.Copy(files[i].FullName, dstDir + files[i].Name, true);
                if (srcDirName == "xxx" || srcDirName == "xxx_b")
                {
                    int pct = files.Length > 0 ? (i * 256) / files.Length : 256;
                    this.backgroundWorker1.ReportProgress(pct);
                }
            }
        }

        private void backgroundWorker1_DoWork(object sender, DoWorkEventArgs e)
        {
            try
            {
                if (this.Gtype == 0)
                {
                    CopyFiles("xxx", "\\xgame\\cookedpcconsole_fr\\");
                    CopyFiles("bik", "\\xgame\\movies\\");
                    CopyFiles("sub", "\\xgame\\localization\\rus\\");
                }
                else
                {
                    CopyFiles("xxx_b", "\\DLC\\DLCB\\cookedpcconsole_fr\\");
                    CopyFiles("bik_b", "\\DLC\\DLCB\\movies\\");
                    CopyFiles("bik_c", "\\DLC\\DLCC\\movies\\");
                }

                List<int> patchSrc = new List<int>();
                List<int> offsets = new List<int>();
                List<int> lengths = new List<int>();
                List<byte> tfcIndices = new List<byte>();
                FileStream[] patchStreams = new FileStream[4];

                int totalCount = 0;
                try
                {
                    if (this.Gtype == 0)
                    {
                        patchStreams[0] = new FileStream("patch.bin", FileMode.Open, FileAccess.Read);
                        BinaryReader br = new BinaryReader(patchStreams[0]);
                        totalCount = br.ReadInt32();
                        for (int i = 0; i < totalCount; i++)
                        {
                            patchSrc.Add(0);
                            tfcIndices.Add(br.ReadByte());
                            lengths.Add(br.ReadInt32());
                            offsets.Add(br.ReadInt32());
                        }
                    }
                    else
                    {
                        patchStreams[2] = new FileStream("patch_b.bin", FileMode.Open, FileAccess.Read);
                        BinaryReader brB = new BinaryReader(patchStreams[2]);
                        int cntB = brB.ReadInt32();
                        for (int i = 0; i < cntB; i++)
                        {
                            patchSrc.Add(2);
                            tfcIndices.Add(brB.ReadByte());
                            lengths.Add(brB.ReadInt32());
                            offsets.Add(brB.ReadInt32());
                        }

                        patchStreams[3] = new FileStream("patch_c.bin", FileMode.Open, FileAccess.Read);
                        BinaryReader brC = new BinaryReader(patchStreams[3]);
                        int cntC = brC.ReadInt32();
                        for (int i = 0; i < cntC; i++)
                        {
                            patchSrc.Add(3);
                            tfcIndices.Add(brC.ReadByte());
                            lengths.Add(brC.ReadInt32());
                            offsets.Add(brC.ReadInt32());
                        }
                        totalCount = cntB + cntC;
                    }

                    for (int i = 0; i < totalCount; i++)
                    {
                        int src = patchSrc[i];
                        string targetPath;
                        if (src == 0)
                        {
                            targetPath = this.Folder + "\\xgame\\cookedpcconsole_fr\\" + Form1.tfcs[tfcIndices[i]];
                        }
                        else if (src == 2)
                        {
                            targetPath = this.Folder + "\\dlc\\dlcb\\cookedpcconsole_fr\\" + Form1.tfcs_b[tfcIndices[i]];
                        }
                        else
                        {
                            targetPath = this.Folder + "\\dlc\\dlcc\\cookedpcconsole_fr\\" + Form1.tfcs_c[tfcIndices[i]];
                        }

                        byte[] buf = new byte[lengths[i]];
                        int readTotal = 0;
                        while (readTotal < buf.Length)
                        {
                            int n = patchStreams[src].Read(buf, readTotal, buf.Length - readTotal);
                            if (n <= 0) break;
                            readTotal += n;
                        }

                        using (FileStream dst = new FileStream(targetPath, FileMode.Open, FileAccess.Write))
                        {
                            dst.Seek((long)offsets[i], SeekOrigin.Begin);
                            dst.Write(buf, 0, buf.Length);
                        }

                        int pct = 256 + (totalCount > 0 ? (i * 256) / totalCount : 256);
                        this.backgroundWorker1.ReportProgress(pct);
                    }
                }
                finally
                {
                    for (int s = 0; s < patchStreams.Length; s++)
                    {
                        if (patchStreams[s] != null)
                        {
                            patchStreams[s].Dispose();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void backgroundWorker1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            int w = e.ProgressPercentage;
            if (w < 0) w = 0;
            if (w > 512) w = 512;
            this.pBox1.Width = w;
        }

        private void backgroundWorker1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            this.Close();
        }
    }
}
