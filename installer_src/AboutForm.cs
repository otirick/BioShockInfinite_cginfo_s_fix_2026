using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace bsi_installer
{
    public class AboutForm : Form
    {
        private Button button1;

        public AboutForm()
        {
            InitializeComponent();
        }

        private void InitializeComponent()
        {
            ComponentResourceManager resources = new ComponentResourceManager(typeof(AboutForm));
            this.button1 = new Button();
            this.SuspendLayout();

            this.button1.Font = new Font("Calibri", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            this.button1.Location = new Point(485, 313);
            this.button1.Name = "button1";
            this.button1.Size = new Size(84, 27);
            this.button1.TabIndex = 0;
            this.button1.Text = "закрыть";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new EventHandler(this.button1_Click);

            this.BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            this.ClientSize = new Size(582, 346);
            this.Controls.Add(this.button1);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutForm";
            this.StartPosition = FormStartPosition.CenterParent;
            this.Text = "Об авторах озвучки DLC \"Burial at Sea\"";
            this.ResumeLayout(false);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
