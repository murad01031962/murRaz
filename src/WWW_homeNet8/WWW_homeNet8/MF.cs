using LogSeriallog;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using WWW_homeNet8.Properties;

namespace WWW_homeNet8
{
    public partial class MF : Form
    {
        static public string Ver = "[2026.12.05]"; //Номер версии
        ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////
        private readonly Dictionary<TabPage, Color> TabColors = new Dictionary<TabPage, Color>();

        public ILogger _logger = new LoggerSlog().Create();


        ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////

        readonly ToolTip toolTip1 = null;
        public MF()
        {
            InitializeComponent();

            ////
            //var _logger = new LoggerSlog().Create();
            _logger.LogWarning("Start Application...");
            //_logger.LogInformation("Stop Application...");
            ////

            ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////
            TabColors.Add(tabControl1.TabPages[0], Color.Aqua);
            TabColors.Add(tabControl1.TabPages[1], Color.Aqua);
            TabColors.Add(tabControl1.TabPages[2], Color.Aqua);
            TabColors.Add(tabControl1.TabPages[3], Color.Aqua);
            TabColors.Add(tabControl1.TabPages[4], Color.Aqua);
            this.tabControl1.DrawMode = TabDrawMode.OwnerDrawFixed;
            this.tabControl1.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.TabControl1_DrawItem);
            this.tabControl4.DrawMode = TabDrawMode.OwnerDrawFixed;

            ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////

            toolStripStatusLabelAdressURL.Visible = false;
            toolStripStatusLabelURL.Visible = false;
            toolStripSplitButtonCopyURL.Visible = false;

            linkLabelMisisLCabinet.Links[0].LinkData = "https://login.misis.ru/user/users/sign_in";
            linkLabelMisisLCabinet.Links[0].Description = "Интернет";
            toolTip1 = new System.Windows.Forms.ToolTip();
            toolStripStatusLabelURL.Text = string.Empty;
            this.toolTip1.SetToolTip(this.linkLabelMisisLCabinet, linkLabelMisisLCabinet.Links[0].LinkData.ToString());
            linkLabelMisisVedomosti.Links[0].LinkData = "https://login.misis.ru/ru/e32206/proto_records";
            linkLabelMisisVedomosti.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelMisisVedomosti, linkLabelMisisVedomosti.Links[0].LinkData.ToString());

            linkLabelMisisRPD.Links[0].LinkData = "https://p1.misis.ru:5019/";
            linkLabelMisisRPD.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelMisisRPD, linkLabelMisisRPD.Links[0].LinkData.ToString());

            linkLabelMisisCanvasCourse.Links[0].LinkData = "https://lms.misis.ru/login/ldap";
            linkLabelMisisCanvasCourse.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelMisisCanvasCourse, linkLabelMisisCanvasCourse.Links[0].LinkData.ToString());

            linkLabelMisisMail.Links[0].LinkData = "https://mail.misis.ru/";
            linkLabelMisisMail.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelMisisMail, linkLabelMisisMail.Links[0].LinkData.ToString());

            linkLabel_Shedule_MISIS.Links[0].LinkData = "https://misis.ru/students/schedule/";
            linkLabel_Shedule_MISIS.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabel_Shedule_MISIS, linkLabel_Shedule_MISIS.Links[0].LinkData.ToString());

            linkLabel_Exam_MISIS.Links[0].LinkData = "https://misis.ru/students/session/";
            linkLabel_Exam_MISIS.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabel_Exam_MISIS, linkLabel_Exam_MISIS.Links[0].LinkData.ToString());

            linkLabelYandexMail.Links[0].LinkData = "https://mail.yandex.ru";
            linkLabelYandexMail.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelYandexMail, linkLabelYandexMail.Links[0].LinkData.ToString());

            linkLabelNastr.Links[0].LinkData = "https://accounts.google.com/ServiceLogin/webreauth?service=accountsettings&passive=1209600&osid=1&continue=https%3A%2F%2Fmyaccount.google.com%2F%3Futm_source%3DOGB%26tab%3Dmk%26utm_medium%3Dact%26gar%3D1%26pli%3D1&followup=https%3A%2F%2Fmyaccount.google.com%2F%3Futm_source%3DOGB%26tab%3Dmk%26utm_medium%3Dact%26gar%3D1%26pli%3D1&authuser=0&flowName=GlifWebSignIn&flowEntry=ServiceLogin";
            linkLabelNastr.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelNastr, linkLabelNastr.Links[0].LinkData.ToString());

            linkLabelGmailTelefon.Links[0].LinkData = "https://mail.google.com/mail/u/0/#inbox";
            linkLabelGmailTelefon.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelGmailTelefon, linkLabelGmailTelefon.Links[0].LinkData.ToString());

            linkLabelGGmailSoftWell.Links[0].LinkData = "https://mail.google.com/mail/u/1/#inbox";
            linkLabelGGmailSoftWell.Links[0].Description = "Интернет";
            this.toolTip1.SetToolTip(this.linkLabelGGmailSoftWell, linkLabelGGmailSoftWell.Links[0].LinkData.ToString());

            linkLabelMisis.Links[0].LinkData = "http://misis.ru";
            this.toolTip1.SetToolTip(this.linkLabelMisis, linkLabelMisis.Links[0].LinkData.ToString());
            linkLabelRGD.Links[0].LinkData = "https://www.rzd.ru/";
            this.toolTip1.SetToolTip(this.linkLabelRGD, linkLabelRGD.Links[0].LinkData.ToString());

            comboBoxTownRGD.SelectedIndex = 0;

            linkLabelMerMoscow.Links[0].LinkData = "https://www.mos.ru/";
            this.toolTip1.SetToolTip(this.linkLabelMerMoscow, linkLabelMerMoscow.Links[0].LinkData.ToString());
            linkLabelInformResoursecLC.Links[0].LinkData = "https://login.mos.ru/sps/login/methods/password";
            this.toolTip1.SetToolTip(this.linkLabelInformResoursecLC, linkLabelInformResoursecLC.Links[0].LinkData.ToString());
            linkLabelValueVoda.Links[0].LinkData = "https://www.mos.ru/pgu/ru/application/guis/1111/?onsite_from=popular#step_1";
            this.toolTip1.SetToolTip(this.linkLabelValueVoda, linkLabelValueVoda.Links[0].LinkData.ToString());
            linkLabelValueEnergy.Links[0].LinkData = "https://www.mos.ru/pgu/ru/app/mosenergo/counters/?onsite_from=popular#step_1";
            this.toolTip1.SetToolTip(this.linkLabelValueEnergy, linkLabelValueEnergy.Links[0].LinkData.ToString());
            linkLabelMosEnergo.Links[0].LinkData = "https://www.mosenergosbyt.ru/website/faces/individuals-home?_adf.ctrl-state=bas9bfsdn_21&_afrLoop=25477286090878112&_afrWindowMode=0&_afrWindowId=bas9bfsdn_35";
            this.toolTip1.SetToolTip(this.linkLabelMosEnergo, linkLabelMosEnergo.Links[0].LinkData.ToString());
            linkLabelMosEnergoLC.Links[0].LinkData = "https://my.mosenergosbyt.ru/auth";
            this.toolTip1.SetToolTip(this.linkLabelMosEnergoLC, linkLabelMosEnergoLC.Links[0].LinkData.ToString());
            linkLabelValueEnergyMosEnergo.Links[0].LinkData = "https://my.mosenergosbyt.ru/accounts/2746968/transfer-indications";
            this.toolTip1.SetToolTip(this.linkLabelValueEnergyMosEnergo, linkLabelValueEnergyMosEnergo.Links[0].LinkData.ToString());

            linkLabelGosUslugi.Links[0].LinkData = "https://www.gosuslugi.ru/";
            this.toolTip1.SetToolTip(this.linkLabelGosUslugi, linkLabelGosUslugi.Links[0].LinkData.ToString());
            linkLabelGosUslugiLC.Links[0].LinkData = "https://esia.gosuslugi.ru/login/"; 
            // "https://esia.gosuslugi.ru/idp/rlogin?cc=bp";
                //"https://esia.gosuslugi.ru/idp/rlogin?cc=bp";
            this.toolTip1.SetToolTip(this.linkLabelGosUslugiLC, linkLabelGosUslugiLC.Links[0].LinkData.ToString());

            linkLabelMosUslugi.Links[0].LinkData = "https://www.mos.ru/";
            this.toolTip1.SetToolTip(this.linkLabelMosUslugi, linkLabelMosUslugi.Links[0].LinkData.ToString());
            linkLabelMosUslugiLC.Links[0].LinkData = "https://login.mos.ru/sps/login/mus/";
            // "https://esia.gosuslugi.ru/idp/rlogin?cc=bp";
            //"https://esia.gosuslugi.ru/idp/rlogin?cc=bp";
            this.toolTip1.SetToolTip(this.linkLabelMosUslugiLC, linkLabelMosUslugiLC.Links[0].LinkData.ToString());



            linkLabelFNS.Links[0].LinkData = "https://www.nalog.ru/rn77/";
            this.toolTip1.SetToolTip(this.linkLabelFNS, linkLabelFNS.Links[0].LinkData.ToString());
            linkLabelFNSLC.Links[0].LinkData = "https://lkfl2.nalog.ru/lkfl/login";
            this.toolTip1.SetToolTip(this.linkLabelFNSLC, linkLabelFNSLC.Links[0].LinkData.ToString());
            

            linkLabelSB.Links[0].LinkData = "https://www.sberbank.ru/ru/person/dist_services";
            this.toolTip1.SetToolTip(this.linkLabelSB, linkLabelSB.Links[0].LinkData.ToString());
            linkLabelSBLC.Links[0].LinkData = "https://online.sberbank.ru/CSAFront/index.do?_ga=2.163918655.1896031677.1579553886-750465280.1579553886#/";
            this.toolTip1.SetToolTip(this.linkLabelSBLC, linkLabelSBLC.Links[0].LinkData.ToString());


            linkLabelTBank.Links[0].LinkData = "https://www.tbank.ru";
            this.toolTip1.SetToolTip(this.linkLabelTBank, linkLabelTBank.Links[0].LinkData.ToString());
            linkLabelTBankLC.Links[0].LinkData = "https://www.tbank.ru/mobile-operator/profile/new-subscriber/";
            this.toolTip1.SetToolTip(this.linkLabelTBankLC, linkLabelTBankLC.Links[0].LinkData.ToString());


            linkLabelMTS.Links[0].LinkData = "https://moskva.mts.ru/personal";
            this.toolTip1.SetToolTip(this.linkLabelMTS, linkLabelMTS.Links[0].LinkData.ToString());
            linkLabelMTSLC.Links[0].LinkData = "https://login.mts.ru/amserver/UI/Login?service=newlk&goto=https://lk.mts.ru/";
            this.toolTip1.SetToolTip(this.linkLabelMTSLC, linkLabelMTSLC.Links[0].LinkData.ToString());

            linkLabelRAZR.Links[0].LinkData = "https://github.com";
            this.toolTip1.SetToolTip(this.linkLabelRAZR, linkLabelRAZR.Links[0].LinkData.ToString());
            //SOFTWELLRepositoryOld.Links[0].LinkData = "https://stash.softwell.ru/projects/";
            //this.toolTip1.SetToolTip(this.SOFTWELLRepositoryOld, SOFTWELLRepositoryOld.Links[0].LinkData.ToString());


            SoftWellZADAHI.Links[0].LinkData = "https://jira.softwell.ru/secure/Dashboard.jspa";
            this.toolTip1.SetToolTip(this.SoftWellZADAHI, SoftWellZADAHI.Links[0].LinkData.ToString());
            SOFTWELLRepositoryOld.Links[0].LinkData = "https://stash.softwell.ru/projects/";
            this.toolTip1.SetToolTip(this.SOFTWELLRepositoryOld, SOFTWELLRepositoryOld.Links[0].LinkData.ToString());
            
            
            SoftWellZADAHIDoronin.Links[0].LinkData = "https://stash.softwell.ru/projects";
                //"https://confluence.softwell.ru/pages/viewpage.action?pageId=98959381";
            this.toolTip1.SetToolTip(this.SoftWellZADAHIDoronin, SoftWellZADAHIDoronin.Links[0].LinkData.ToString());
            SoftWellZADAHIBlomberg.Links[0].LinkData = "https://confluence.softwell.ru/pages/viewpage.action?pageId=66224924";
            this.toolTip1.SetToolTip(this.SoftWellZADAHIBlomberg, SoftWellZADAHIBlomberg.Links[0].LinkData.ToString());
            SoftWellZADAHIAdapter.Links[0].LinkData = "https://jira.softwell.ru/browse/INTEGR-462";
            this.toolTip1.SetToolTip(this.SoftWellZADAHIAdapter, SoftWellZADAHIAdapter.Links[0].LinkData.ToString());
            GitHUB.Links[0].LinkData = "https://github.com/login?return_to=%2Fsoftwell-ru";
            this.toolTip1.SetToolTip(this.GitHUB, GitHUB.Links[0].LinkData.ToString());

            linkLabelMGTS.Links[0].LinkData = "https://mgts.ru/";
            this.toolTip1.SetToolTip(this.linkLabelMGTS, linkLabelMGTS.Links[0].LinkData.ToString());

            linkLabelMGTSLC.Links[0].LinkData = "https://auth.mgts.ru/login/b2c?feature=lk";
            this.toolTip1.SetToolTip(this.linkLabelMGTSLC, linkLabelMGTSLC.Links[0].LinkData.ToString());

            Text = Ver + @" Ссылки Internet [Home]"
                 + " [" + Application.StartupPath
                 + @"\WWW_homeNet8.exe]";
            Text = Text.Replace(@"\\", @"\");

            tabControl2.TabPages.Remove(tabControl2.TabPages[1]);
            tabControl2.TabPages.Remove(tabControl2.TabPages[1]);
        }

        private void ExitToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            Close();
        }

        private void ButtonCopyEMail_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxLogin.Text);
        }

        private void ButtonCopyPassword_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPassword.Text);
        }

        private void CheckBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
                textBoxPassword.PasswordChar = new char();
            else
                textBoxPassword.PasswordChar = '*';
        }

        private void LinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (sender is LinkLabel)
            {
                var L = sender as LinkLabel;
                if (L.Links.Count > 0)
                {
                    //string s = (string)e.Link.LinkData;    // Получаение URL-адреса
                    string s = (string)L.Links[0].LinkData;    // Получаение URL-адреса
                    if (s != "")  // Адрес задан
                    {
                        this.Cursor = Cursors.AppStarting; // Изменение формы курсора
                        Process Pr = new Process();//Создание нового экземпляра класса Process
                        Pr.StartInfo.FileName = s;
                        Pr.Start(); // Запуск браузера с адресом URL
                        toolStripStatusLabelURL.Text = toolTip1.GetToolTip(sender as Control);
                    }
                }
            }
        }

        private void LinkLabel_MouseHover(object sender, EventArgs e)
        {
            toolStripStatusLabelURL.Text = toolTip1.GetToolTip(sender as Control);
            if (string.IsNullOrEmpty(toolStripStatusLabelURL.Text))
            {
                toolStripSplitButtonCopyURL.Visible = false;
                toolStripStatusLabelAdressURL.Visible = false;
                toolStripStatusLabelURL.Visible = false;
            }
            else
            {
                toolStripSplitButtonCopyURL.Visible = true;
                toolStripStatusLabelAdressURL.Visible = true;
                toolStripStatusLabelURL.Visible = true;
            }
        }

        private void ButtonCopyRGD_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(comboBoxTownRGD.Text);
        }

        private void ToolStripSplitButtonCopyURL_ButtonClick(object sender, EventArgs e)
        {
            Clipboard.SetText(toolStripStatusLabelURL.Text);
        }

        ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////
        //private Dictionary<TabPage, Color> TabColors = new Dictionary<TabPage, Color>();
        /*
        private void SetTabHeader(TabPage page, Color color)
        {
            TabColors[page] = color;
            tabControl1.Invalidate();
        }
        private void tabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.DrawBackground();
            using (Brush br = new SolidBrush(TabColors[tabControl1.TabPages[e.Index]]))
            {
                e.Graphics.FillRectangle(br, e.Bounds);
                SizeF sz = e.Graphics.MeasureString(tabControl1.TabPages[e.Index].Text, e.Font);
                e.Graphics.DrawString(tabControl1.TabPages[e.Index].Text, e.Font, Brushes.Black, e.Bounds.Left + (e.Bounds.Width - sz.Width) / 2, e.Bounds.Top + (e.Bounds.Height - sz.Height) / 2 + 1);

                Rectangle rect = e.Bounds;
                rect.Offset(0, 1);
                rect.Inflate(0, -1);
                e.Graphics.DrawRectangle(Pens.DarkGray, rect);
                e.DrawFocusRectangle();
            }
        }
        //*/
        private void TabControl1_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.Graphics.SetClip(e.Bounds);
            string text = tabControl1.TabPages[e.Index].Text;
            SizeF sz = e.Graphics.MeasureString(text, e.Font);

            bool bSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;
            /*
            using (SolidBrush b = new SolidBrush(bSelected ? 
                (e.Index == 0 ? SystemColors.Highlight : Color.Black) : 
                SystemColors.Control))
                e.Graphics.FillRectangle(b, e.Bounds);

            using (SolidBrush b = new SolidBrush(bSelected ? SystemColors.HighlightText : SystemColors.ControlText))
                e.Graphics.DrawString(text, e.Font, b, e.Bounds.X + 2, e.Bounds.Y + (e.Bounds.Height - sz.Height) / 2);
            */

            Color colorSolidBrush = Color.Black;
            switch(e.Index)
            {
                case 0:
                    colorSolidBrush = Color.Black;
                    break;
                case 1:
                    colorSolidBrush = SystemColors.Highlight;
                    break;
                case 2:
                    colorSolidBrush = Color.Red;
                    break;
                case 3:
                    colorSolidBrush = Color.Green;
                    break;
                case 4:
                    colorSolidBrush = Color.BlueViolet;
                    break;
                case 5:
                    colorSolidBrush = Color.YellowGreen;
                    break;
            }
            using (SolidBrush b = new SolidBrush(bSelected ? colorSolidBrush : SystemColors.Control))
                e.Graphics.FillRectangle(b, e.Bounds);

            using (SolidBrush b = new SolidBrush(bSelected ? SystemColors.HighlightText : SystemColors.ControlText))
                e.Graphics.DrawString(text, e.Font, b, e.Bounds.X + 2, e.Bounds.Y + (e.Bounds.Height - sz.Height) / 2);


            if (tabControl1.SelectedIndex == e.Index)
                e.DrawFocusRectangle();
            e.Graphics.ResetClip();
        }

        private void CheckBoxInformResoursecLC_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxInformResoursecLC.Checked)
                textBoxPasswordInformResoursecLC.PasswordChar = new char();
            else
                textBoxPasswordInformResoursecLC.PasswordChar = '*';
        }

        private void ButtonInformResoursecLC_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxInformResoursecLC.Text);
        }

        private void ButtonPasswordInformResoursecLC_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordInformResoursecLC.Text);
        }

        private void CheckBoxMosEnergoLC_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMosEnergoLC.Checked)
                textBoxPasswordMosEnergoLC.PasswordChar = new char();
            else
                textBoxPasswordMosEnergoLC.PasswordChar = '*';
        }

        private void ButtonMosEnergoLC_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxMosEnergoLC.Text);
        }

        private void ButtonPasswordMosEnergoLC_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordMosEnergoLC.Text);
        }

        private void CheckBoxGosUslugi_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxGosUslugi.Checked)
                textBoxPasswordGosUslugi.PasswordChar = new char();
            else
                textBoxPasswordGosUslugi.PasswordChar = '*';
        }

        private void ButtonGosUslugi_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGosUslugi.Text);
        }

        private void ButtonPasswordGosUslugi_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordGosUslugi.Text);
        }

        private void CheckBoxSB_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxSB.Checked)
                textBoxPasswordSB.PasswordChar = new char();
            else
                textBoxPasswordSB.PasswordChar = '*';
        }

        private void ButtonSB_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxSB.Text);
        }

        private void ButtonPasswordSB_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordSB.Text);
        }

        private void ButtonTBank_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxTbank.Text);
        }

        private void ButtonPasswordTBank_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordTBank.Text);
        }

        private void CheckBoxFNS_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxFNS.Checked)
                textBoxPasswordFNS.PasswordChar = new char();
            else
                textBoxPasswordFNS.PasswordChar = '*';
        }

        private void ButtonFNS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxSB.Text);
        }

        private void ButtonPasswordFNS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordFNS.Text);
        }

        private void CheckBoxMTS_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMTS.Checked)
                textBoxPasswordMTS.PasswordChar = new char();
            else
                textBoxPasswordMTS.PasswordChar = '*';
        }

        private void ButtonMTS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxMTS.Text);
        }

        private void ButtonPasswordMTS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordMTS.Text);
        }

        private void MF_FormClosing(object sender, FormClosingEventArgs e)
        {
            var Exit = MessageBox.Show("Завершить работу?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (Exit != DialogResult.Yes)
                e.Cancel = true;
            else
                _logger.LogInformation("Stop Application...");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxYandex.Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxYandexPassword.Text);
        }

        private void checkBoxYandex_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxYandex.Checked)
                textBoxYandexPassword.PasswordChar = new char();
            else
                textBoxYandexPassword.PasswordChar = '*';
        }

        private void tabControl4_DrawItem(object sender, DrawItemEventArgs e)
        {
            e.Graphics.SetClip(e.Bounds);
            string text = tabControl4.TabPages[e.Index].Text;
            SizeF sz = e.Graphics.MeasureString(text, e.Font);

            bool bSelected = (e.State & DrawItemState.Selected) == DrawItemState.Selected;

            Color colorSolidBrush = Color.Black;
            switch (e.Index)
            {
                case 0:
                    colorSolidBrush = Color.Black;
                    break;
                case 1:
                    colorSolidBrush = SystemColors.Highlight;
                    break;
                case 2:
                    colorSolidBrush = Color.Red;
                    break;
                case 3:
                    colorSolidBrush = Color.Green;
                    break;
            }
            using (SolidBrush b = new SolidBrush(bSelected ? colorSolidBrush : SystemColors.Control))
                e.Graphics.FillRectangle(b, e.Bounds);

            using (SolidBrush b = new SolidBrush(bSelected ? SystemColors.HighlightText : SystemColors.ControlText))
                e.Graphics.DrawString(text, e.Font, b, e.Bounds.X + 2, e.Bounds.Y + (e.Bounds.Height - sz.Height) / 2);


            if (tabControl1.SelectedIndex == e.Index)
                e.DrawFocusRectangle();
            e.Graphics.ResetClip();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGmailSoftwell.Text);
        }

        private void checkBoxGmailSoftwellPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxGmailSoftwellPassword.Checked)
                textBoxGmailSofrWellPasspord.PasswordChar = new char();
            else
                textBoxGmailSofrWellPasspord.PasswordChar = '*';
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGmailSofrWellPasspord.Text);
        }

        private void checkBoxTelefonPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxTelefonPassword.Checked)
                textBoxGmailTelefonPassword.PasswordChar = new char();
            else
                textBoxGmailTelefonPassword.PasswordChar = '*';
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGmailTelefon.Text);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGmailTelefonPassword.Text);
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
                textBox_MGTS_WF.PasswordChar = new char();
            else
                textBox_MGTS_WF.PasswordChar = '*';
        }

        private void button8_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBox_MGTS_WF_Name.Text);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBox_MGTS_WF.Text);
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxSoftWellZADAHI.Text);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxSoftWellZADAHIPassword.Text);
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
                textBoxSoftWellZADAHIPassword.PasswordChar = new char();
            else
                textBoxSoftWellZADAHIPassword.PasswordChar = '*';
        }


        private void button11_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGitHUBLogin.Text);
        }

        private void button12_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxGitHUBPassword.Text);
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
                textBoxGitHUBPassword.PasswordChar = new char();
            else
                textBoxGitHUBPassword.PasswordChar = '*';
        }

        private void checkBoxMGTS_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxMGTS.Checked)
                textBoxPasswordMGTS.PasswordChar = new char();
            else
                textBoxPasswordMGTS.PasswordChar = '*';
        }

        private void ButtonMGTS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxMGTS_TEL .Text);
        }

        private void ButtonPasswordMGTS_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordMGTS.Text);
        }

        private void CheckBoxMosUslugi_CheckedChanged(object sender, EventArgs e)
        {
            if (CheckBoxMosUslugi.Checked)
                textBoxPasswordMosUslugi.PasswordChar = new char();
            else
                textBoxPasswordMosUslugi.PasswordChar = '*';
        }

        private void ButtonMosUslugi_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxMosUslugi.Text);
        }

        private void buttonPasswordMosUslugi_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxPasswordMosUslugi.Text);
        }

        private void checkBoxTBank_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxTBank.Checked)
                textBoxPasswordTBank.PasswordChar = new char();
            else
                textBoxPasswordTBank.PasswordChar = '*';

        }

        private void checkBoxRAZR_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBoxRAZR.Checked)
                textBoxRAZRPassword.PasswordChar = new char();
            else
                textBoxRAZRPassword.PasswordChar = '*';
        }

        private void buttonRAZR_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxRAZR.Text);
        }

        private void buttonRAZRRassword_Click(object sender, EventArgs e)
        {
            Clipboard.SetText(textBoxRAZRPassword.Text);
        }

        ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////
        ////////////////////////////////Покрасить вкладки TabControl////////////////////////////////

    }
}
