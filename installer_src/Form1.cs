using Microsoft.Win32;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace bsi_installer
{
    public class Form1 : Form
    {
        private TextBox tbFolder;
        private Button bFolder;
        private Label label1;
        private FolderBrowserDialog folderBrowserDialog1;
        private Button bSound_b;
        private CheckBox cbSound;
        private CheckBox cbTextures;
        private LinkLabel linkLabel1;
        private Button bSound;
        private LinkLabel linkLabel2;

        // Включены WorldTextures5.tfc и WorldTextures6.tfc для текстур главного меню Steam-версии 2026
        public static string[] tfcs = new string[]
        {
            "WorldTextures0.tfc",
            "WorldTextures1.tfc",
            "WorldTextures2.tfc",
            "WorldTextures3.tfc",
            "WorldTextures4.tfc",
            "CharTextures0.tfc",
            "CharTextures1.tfc",
            "Textures.tfc",
            "WorldTextures5.tfc",
            "WorldTextures6.tfc"
        };

        public static string[] tfcs_b = new string[]
        {
            "WorldTextures0_DLCB.tfc",
            "WorldTextures1_DLCB.tfc",
            "WorldTextures2_DLCB.tfc",
            "WorldTextures3_DLCB.tfc",
            "WorldTextures4_DLCB.tfc",
            "CharTextures0_DLCB.tfc",
            "CharTextures1_DLCB.tfc",
            "Textures_DLCB.tfc"
        };

        // Включены WorldTextures5_dlcc.tfc и WorldTextures6_dlcc.tfc для актуальной Steam-версии Burial at Sea Ep.2
        public static string[] tfcs_c = new string[]
        {
            "WorldTextures0_DLCC.tfc",
            "WorldTextures1_DLCC.tfc",
            "WorldTextures2_DLCC.tfc",
            "WorldTextures3_DLCC.tfc",
            "WorldTextures4_DLCC.tfc",
            "CharTextures0_DLCC.tfc",
            "CharTextures1_DLCC.tfc",
            "Textures_DLCC.tfc",
            "WorldTextures5_dlcc.tfc",
            "WorldTextures6_dlcc.tfc"
        };

        public Form1()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(Form1));
            Font uiFont = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Pixel, 204);

            this.tbFolder = new TextBox();
            this.bFolder = new Button();
            this.label1 = new Label();
            this.folderBrowserDialog1 = new FolderBrowserDialog();
            this.bSound_b = new Button();
            this.cbSound = new CheckBox();
            this.cbTextures = new CheckBox();
            this.linkLabel1 = new LinkLabel();
            this.bSound = new Button();
            this.linkLabel2 = new LinkLabel();
            this.SuspendLayout();

            this.linkLabel1.AutoSize = true;
            this.linkLabel1.BackColor = Color.Transparent;
            this.linkLabel1.Font = uiFont;
            this.linkLabel1.Location = new Point(12, 9);
            this.linkLabel1.Name = "linkLabel1";
            this.linkLabel1.Size = new Size(69, 21);
            this.linkLabel1.TabIndex = 0;
            this.linkLabel1.TabStop = true;
            this.linkLabel1.Text = "Об авторах";
            this.linkLabel1.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabel1_LinkClicked);

            this.linkLabel2.AutoSize = true;
            this.linkLabel2.BackColor = Color.Transparent;
            this.linkLabel2.Font = uiFont;
            this.linkLabel2.Location = new Point(12, 30);
            this.linkLabel2.Name = "linkLabel2";
            this.linkLabel2.Size = new Size(94, 21);
            this.linkLabel2.TabIndex = 1;
            this.linkLabel2.TabStop = true;
            this.linkLabel2.Text = "Об авторах DLC";
            this.linkLabel2.LinkClicked += new LinkLabelLinkClickedEventHandler(this.linkLabel2_LinkClicked);

            this.cbSound.AutoSize = true;
            this.cbSound.BackColor = Color.Transparent;
            this.cbSound.Checked = true;
            this.cbSound.CheckState = CheckState.Checked;
            this.cbSound.Font = uiFont;
            this.cbSound.Location = new Point(29, 243);
            this.cbSound.Name = "cbSound";
            this.cbSound.Size = new Size(116, 22);
            this.cbSound.TabIndex = 2;
            this.cbSound.Text = "Русская озвучка";
            this.cbSound.UseVisualStyleBackColor = false;

            this.cbTextures.AutoSize = true;
            this.cbTextures.BackColor = Color.Transparent;
            this.cbTextures.Checked = true;
            this.cbTextures.CheckState = CheckState.Checked;
            this.cbTextures.Font = uiFont;
            this.cbTextures.Location = new Point(29, 269);
            this.cbTextures.Name = "cbTextures";
            this.cbTextures.Size = new Size(122, 22);
            this.cbTextures.TabIndex = 3;
            this.cbTextures.Text = "Русские текстуры";
            this.cbTextures.UseVisualStyleBackColor = false;

            this.bSound.Font = uiFont;
            this.bSound.Location = new Point(455, 225);
            this.bSound.Name = "bSound";
            this.bSound.Size = new Size(140, 36);
            this.bSound.TabIndex = 4;
            this.bSound.Text = "Установить";
            this.bSound.UseVisualStyleBackColor = true;
            this.bSound.Click += new EventHandler(this.bSound_Click_Main);

            this.bSound_b.Font = uiFont;
            this.bSound_b.Location = new Point(455, 269);
            this.bSound_b.Name = "bSound_b";
            this.bSound_b.Size = new Size(140, 38);
            this.bSound_b.TabIndex = 5;
            this.bSound_b.Text = "Установить\nдля Burial at Sea";
            this.bSound_b.TextAlign = ContentAlignment.MiddleCenter;
            this.bSound_b.UseVisualStyleBackColor = true;
            this.bSound_b.Click += new EventHandler(this.bSound_b_Click_DLC);

            this.label1.AutoSize = true;
            this.label1.BackColor = Color.Transparent;
            this.label1.Font = uiFont;
            this.label1.Location = new Point(20, 307);
            this.label1.Name = "label1";
            this.label1.Size = new Size(217, 21);
            this.label1.TabIndex = 6;
            this.label1.Text = "Укажите папку, где установлена игра:";

            this.tbFolder.Font = uiFont;
            this.tbFolder.Location = new Point(29, 327);
            this.tbFolder.Name = "tbFolder";
            this.tbFolder.Size = new Size(528, 23);
            this.tbFolder.TabIndex = 7;

            this.bFolder.Font = uiFont;
            this.bFolder.Location = new Point(567, 325);
            this.bFolder.Name = "bFolder";
            this.bFolder.Size = new Size(28, 27);
            this.bFolder.TabIndex = 8;
            this.bFolder.Text = "...";
            this.bFolder.UseVisualStyleBackColor = true;
            this.bFolder.Click += new EventHandler(this.bFolder_Click);

            this.AutoScaleMode = AutoScaleMode.None;
            this.BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            this.BackgroundImageLayout = ImageLayout.None;
            this.ClientSize = new Size(630, 365);
            this.Font = uiFont;
            this.Controls.Add(this.linkLabel2);
            this.Controls.Add(this.bSound);
            this.Controls.Add(this.linkLabel1);
            this.Controls.Add(this.cbTextures);
            this.Controls.Add(this.cbSound);
            this.Controls.Add(this.bSound_b);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.tbFolder);
            this.Controls.Add(this.bFolder);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.Icon = (Icon)resources.GetObject("$this.Icon");
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.Text = "Русификатор Bioshock Infinite (версия 3.0 + Fix 2026)";
            this.Shown += new EventHandler(this.Form1_Shown);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private static string FindSteamInstallLocation()
        {
            string[] subKeys = new string[]
            {
                @"SOFTWARE\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 8870",
                @"SOFTWARE\Wow6432Node\Microsoft\Windows\CurrentVersion\Uninstall\Steam App 8870"
            };
            RegistryView[] views = new RegistryView[] { RegistryView.Registry64, RegistryView.Registry32 };

            foreach (RegistryView view in views)
            {
                try
                {
                    using (RegistryKey baseKey = RegistryKey.OpenBaseKey(RegistryHive.LocalMachine, view))
                    {
                        foreach (string subKey in subKeys)
                        {
                            using (RegistryKey key = baseKey.OpenSubKey(subKey))
                            {
                                if (key != null)
                                {
                                    object val = key.GetValue("InstallLocation");
                                    if (val != null)
                                    {
                                        string path = val.ToString();
                                        if (!string.IsNullOrEmpty(path))
                                        {
                                            return path;
                                        }
                                    }
                                }
                            }
                        }
                    }
                }
                catch
                {
                }
            }
            return "";
        }

        private void Form1_Shown(object sender, EventArgs e)
        {
            string path = FindSteamInstallLocation();
            if (!string.IsNullOrEmpty(path))
            {
                this.tbFolder.Text = path;
            }
        }

        private void bFolder_Click(object sender, EventArgs e)
        {
            if (this.folderBrowserDialog1.ShowDialog() == DialogResult.OK)
            {
                this.tbFolder.Text = this.folderBrowserDialog1.SelectedPath;
            }
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (File.Exists("credits\\credits.exe"))
            {
                Process.Start("credits\\credits.exe");
            }
        }

        private void linkLabel2_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (AboutForm af = new AboutForm())
            {
                af.ShowDialog(this);
            }
        }

        private void bSound_Click_Main(object sender, EventArgs e)
        {
            if (!this.cbSound.Checked && !this.cbTextures.Checked)
            {
                MessageBox.Show("Выберите, что вы хотите установить", "Ошибка");
                return;
            }
            if (MessageBox.Show(
                "Установка изменит игровые файлы, отмена этого действия будет невозможна.\n\nВы уверены, что хотите установить локализацию?",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation) != DialogResult.Yes)
            {
                return;
            }

            string folder = this.tbFolder.Text.TrimEnd('\\');
            try
            {
                if (this.cbSound.Checked)
                {
                    string packsDir = folder + "\\xgame\\content\\audio\\packed\\windows\\packs\\english(us)\\";
                    string banksDir = folder + "\\xgame\\content\\audio\\packed\\windows\\banks\\english(us)\\";
                    string dlcaPacksDir = folder + "\\dlc\\dlca\\audio\\packed\\windows\\packs\\english(us)\\";

                    if (!Directory.Exists(packsDir) || !Directory.Exists(banksDir))
                    {
                        MessageBox.Show("Не найдена папка с игровыми данными", "Ошибка");
                        return;
                    }
                    if (!File.Exists("audio_rus.pck"))
                    {
                        MessageBox.Show("Не найден файл с русской озвучкой.\nКуда вы его дели?", "Ошибка");
                        return;
                    }

                    if (File.Exists(packsDir + "CombinedStreaming_English(US).pck"))
                    {
                        File.Delete(packsDir + "CombinedStreaming_English(US).pck");
                    }
                    File.Copy("audio_rus.pck", packsDir + "audio_rus.pck", true);

                    string[] bnks = new string[]
                    {
                        "S_DCOM_INIT_NAR_L.bnk",
                        "S_TWN_FAIR_LUTECE_L.bnk",
                        "S_TWN_COMZEP_L.bnk",
                        "S_TWN_VO_OUTRO_L.bnk",
                        "S_BW_VO_BEACH_L.bnk"
                    };
                    foreach (string bnk in bnks)
                    {
                        if (File.Exists("bnk\\" + bnk))
                        {
                            File.Copy("bnk\\" + bnk, banksDir + bnk, true);
                        }
                    }

                    if (Directory.Exists(dlcaPacksDir))
                    {
                        if (!File.Exists("audio_rus_dlca.pck"))
                        {
                            MessageBox.Show("Не найден файл с русской озвучкой для DLC A.\nКуда вы его дели?", "Ошибка");
                            return;
                        }
                        if (File.Exists(dlcaPacksDir + "CombinedStreaming_DLCA_LOC.pck"))
                        {
                            File.Delete(dlcaPacksDir + "CombinedStreaming_DLCA_LOC.pck");
                        }
                        File.Copy("audio_rus_dlca.pck", dlcaPacksDir + "audio_rus_dlca.pck", true);
                    }
                }

                if (this.cbTextures.Checked)
                {
                    string cooked = folder + "\\xgame\\cookedpcconsole_fr\\";
                    for (int i = 0; i < tfcs.Length; i++)
                    {
                        if (!File.Exists(cooked + tfcs[i]))
                        {
                            MessageBox.Show("Оригинальный файл с текстурами не найден: " + tfcs[i], "Ошибка");
                            return;
                        }
                    }
                    if (!File.Exists("patch.bin"))
                    {
                        MessageBox.Show("Не найден файл с русскими текстурами.\nКуда вы его дели?", "Ошибка");
                        return;
                    }

                    using (ProgressForm pf = new ProgressForm(folder, 0))
                    {
                        pf.ShowDialog(this);
                    }
                }

                MessageBox.Show("Локализация успешно установлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }

        private void bSound_b_Click_DLC(object sender, EventArgs e)
        {
            if (!this.cbSound.Checked && !this.cbTextures.Checked)
            {
                MessageBox.Show("Выберите, что вы хотите установить", "Ошибка");
                return;
            }
            if (MessageBox.Show(
                "Установка изменит игровые файлы, отмена этого действия будет невозможна.\n\nВы уверены, что хотите установить локализацию?",
                "Предупреждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Exclamation) != DialogResult.Yes)
            {
                return;
            }

            string folder = this.tbFolder.Text.TrimEnd('\\');
            try
            {
                if (this.cbSound.Checked)
                {
                    string packsB = folder + "\\DLC\\DLCB\\audio\\packed\\windows\\packs\\english(us)\\";
                    string banksB = folder + "\\DLC\\DLCB\\audio\\packed\\windows\\banks\\english(us)\\";
                    string packsC = folder + "\\DLC\\DLCC\\audio\\packed\\windows\\packs\\english(us)\\";
                    string banksC = folder + "\\DLC\\DLCC\\audio\\packed\\windows\\banks\\english(us)\\";
                    string sfxC   = folder + "\\DLC\\DLCC\\audio\\packed\\windows\\packs\\";

                    if (!Directory.Exists(packsB) || !Directory.Exists(packsC))
                    {
                        MessageBox.Show("Не найдена папка с игровыми данными", "Ошибка");
                        return;
                    }
                    if (!File.Exists("audio_rus_dlcb.pck") || !File.Exists("audio_rus_dlcc.pck"))
                    {
                        MessageBox.Show("Не найден файл с русской озвучкой.\nКуда вы его дели?", "Ошибка");
                        return;
                    }

                    File.Copy("audio_rus_dlcb.pck", packsB + "CombinedStreaming_DLCB_LOC.pck", true);
                    File.Copy("audio_rus_dlcc.pck", packsC + "CombinedStreaming_DLCC_LOC.pck", true);
                    if (File.Exists("sfx_rus_dlcc.pck"))
                    {
                        File.Copy("sfx_rus_dlcc.pck", sfxC + "CombinedStreaming_DLCC_SFX.pck", true);
                    }

                    string[] bnksB = new string[]
                    {
                        "S_DEPT_CLEANROTUNDA_L.bnk",
                        "S_DEPT_EASTSTREET_GEO_L.bnk",
                        "S_DEPT_ROTUNDA_LOOT_L.bnk",
                        "S_DEPT_ROTUNDAB_LOOT_L.bnk",
                        "S_DEPT_STOREABOOKSIDE_L.bnk",
                        "S_RAP_COHENSCLUB_NAR_L.bnk"
                    };
                    foreach (string bnk in bnksB)
                    {
                        if (File.Exists("bnk_b\\" + bnk))
                        {
                            File.Copy("bnk_b\\" + bnk, banksB + bnk, true);
                        }
                    }

                    if (File.Exists("bnk_c\\DLCC_RAP_LAB_GAME_B_L.bnk"))
                    {
                        File.Copy("bnk_c\\DLCC_RAP_LAB_GAME_B_L.bnk", banksC + "DLCC_RAP_LAB_GAME_B_L.bnk", true);
                    }
                }

                if (this.cbTextures.Checked)
                {
                    string cookedB = folder + "\\DLC\\DLCB\\cookedpcconsole_fr\\";
                    string cookedC = folder + "\\DLC\\DLCC\\cookedpcconsole_fr\\";

                    for (int i = 0; i < tfcs_b.Length; i++)
                    {
                        if (!File.Exists(cookedB + tfcs_b[i]))
                        {
                            MessageBox.Show("Оригинальный файл с текстурами не найден: " + tfcs_b[i], "Ошибка");
                            return;
                        }
                    }
                    for (int i = 0; i < tfcs_c.Length; i++)
                    {
                        if (!File.Exists(cookedC + tfcs_c[i]))
                        {
                            MessageBox.Show("Оригинальный файл с текстурами не найден: " + tfcs_c[i], "Ошибка");
                            return;
                        }
                    }
                    if (!File.Exists("patch_b.bin") || !File.Exists("patch_c.bin"))
                    {
                        MessageBox.Show("Не найден файл с русскими текстурами.\nКуда вы его дели?", "Ошибка");
                        return;
                    }

                    using (ProgressForm pf = new ProgressForm(folder, 1))
                    {
                        pf.ShowDialog(this);
                    }
                }

                MessageBox.Show("Локализация успешно установлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Ошибка");
            }
        }
    }
}
