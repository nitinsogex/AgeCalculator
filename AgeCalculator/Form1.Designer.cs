namespace AgeCalculator
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // UI controls
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.TableLayoutPanel mainLayout;
        private System.Windows.Forms.Panel inputPanel;
        private System.Windows.Forms.Panel resultPanel;
        private System.Windows.Forms.GroupBox logGroupBox;
        private System.Windows.Forms.ListBox activity_loglist;
        private System.Windows.Forms.Label DOBlabel;
        private System.Windows.Forms.DateTimePicker dobpicker;
        private System.Windows.Forms.Label AODlabel;
        private System.Windows.Forms.DateTimePicker aodpicker;
        private System.Windows.Forms.CheckBox pickToday;
        private System.Windows.Forms.Button btnCalculate;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblYearsCaption;
        private System.Windows.Forms.Label lblMonthsCaption;
        private System.Windows.Forms.Label lblDaysCaption;
        private System.Windows.Forms.Label Yearslabel;
        private System.Windows.Forms.Label monthlabel;
        private System.Windows.Forms.Label Dayslabel;
        private System.Windows.Forms.Label Summarylable;
        private System.Windows.Forms.ToolTip toolTip1;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.mainLayout = new System.Windows.Forms.TableLayoutPanel();
            this.inputPanel = new System.Windows.Forms.Panel();
            this.btnCalculate = new System.Windows.Forms.Button();
            this.pickToday = new System.Windows.Forms.CheckBox();
            this.aodpicker = new System.Windows.Forms.DateTimePicker();
            this.AODlabel = new System.Windows.Forms.Label();
            this.dobpicker = new System.Windows.Forms.DateTimePicker();
            this.DOBlabel = new System.Windows.Forms.Label();
            this.resultPanel = new System.Windows.Forms.Panel();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.Summarylable = new System.Windows.Forms.Label();
            this.Dayslabel = new System.Windows.Forms.Label();
            this.monthlabel = new System.Windows.Forms.Label();
            this.Yearslabel = new System.Windows.Forms.Label();
            this.lblDaysCaption = new System.Windows.Forms.Label();
            this.lblMonthsCaption = new System.Windows.Forms.Label();
            this.lblYearsCaption = new System.Windows.Forms.Label();
            this.logGroupBox = new System.Windows.Forms.GroupBox();
            this.activity_loglist = new System.Windows.Forms.ListBox();
            this.toolTip1 = new System.Windows.Forms.ToolTip(this.components);
            this.headerPanel.SuspendLayout();
            this.mainLayout.SuspendLayout();
            this.inputPanel.SuspendLayout();
            this.resultPanel.SuspendLayout();
            this.grpResults.SuspendLayout();
            this.logGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // headerPanel
            // 
            this.headerPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(35)))), ((int)(((byte)(39)))), ((int)(((byte)(47)))));
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(900, 60);
            this.headerPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(20, 15);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(206, 37);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Age Calculator";
            // 
            // mainLayout
            // 
            this.mainLayout.ColumnCount = 2;
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 45F));
            this.mainLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.mainLayout.Controls.Add(this.inputPanel, 0, 0);
            this.mainLayout.Controls.Add(this.resultPanel, 1, 0);
            this.mainLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainLayout.Location = new System.Drawing.Point(0, 60);
            this.mainLayout.Name = "mainLayout";
            this.mainLayout.RowCount = 1;
            this.mainLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.mainLayout.Size = new System.Drawing.Size(900, 290);
            this.mainLayout.TabIndex = 1;
            // 
            // inputPanel
            // 
            this.inputPanel.BackColor = System.Drawing.Color.White;
            this.inputPanel.Controls.Add(this.btnCalculate);
            this.inputPanel.Controls.Add(this.pickToday);
            this.inputPanel.Controls.Add(this.aodpicker);
            this.inputPanel.Controls.Add(this.AODlabel);
            this.inputPanel.Controls.Add(this.dobpicker);
            this.inputPanel.Controls.Add(this.DOBlabel);
            this.inputPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.inputPanel.Location = new System.Drawing.Point(3, 3);
            this.inputPanel.Name = "inputPanel";
            this.inputPanel.Padding = new System.Windows.Forms.Padding(20);
            this.inputPanel.Size = new System.Drawing.Size(399, 284);
            this.inputPanel.TabIndex = 0;
            // 
            // btnCalculate
            // 
            this.btnCalculate.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCalculate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(86)))), ((int)(((byte)(214)))));
            this.btnCalculate.FlatAppearance.BorderSize = 0;
            this.btnCalculate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCalculate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnCalculate.ForeColor = System.Drawing.Color.White;
            this.btnCalculate.Location = new System.Drawing.Point(219, 200);
            this.btnCalculate.Name = "btnCalculate";
            this.btnCalculate.Size = new System.Drawing.Size(140, 40);
            this.btnCalculate.TabIndex = 5;
            this.btnCalculate.Text = "Calculate";
            this.toolTip1.SetToolTip(this.btnCalculate, "Calculate the age between the two dates");
            this.btnCalculate.UseVisualStyleBackColor = false;
            this.btnCalculate.Click += new System.EventHandler(this.btnCalculate_Click);
            // 
            // pickToday
            // 
            this.pickToday.AutoSize = true;
            this.pickToday.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.pickToday.Location = new System.Drawing.Point(24, 160);
            this.pickToday.Name = "pickToday";
            this.pickToday.Size = new System.Drawing.Size(182, 24);
            this.pickToday.TabIndex = 4;
            this.pickToday.Text = "Use today’s date (now)";
            this.toolTip1.SetToolTip(this.pickToday, "Toggle to use the current date as the end date");
            this.pickToday.UseVisualStyleBackColor = true;
            this.pickToday.CheckedChanged += new System.EventHandler(this.chkUseToday_CheckedChanged);
            // 
            // aodpicker
            // 
            this.aodpicker.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.aodpicker.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.aodpicker.Location = new System.Drawing.Point(24, 120);
            this.aodpicker.Name = "aodpicker";
            this.aodpicker.Size = new System.Drawing.Size(335, 30);
            this.aodpicker.TabIndex = 3;
            this.toolTip1.SetToolTip(this.aodpicker, "Select the date to calculate age as of");
            this.aodpicker.ValueChanged += new System.EventHandler(this.dtpAsOfDate_ValueChanged);
            // 
            // AODlabel
            // 
            this.AODlabel.AutoSize = true;
            this.AODlabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.AODlabel.Location = new System.Drawing.Point(20, 95);
            this.AODlabel.Name = "AODlabel";
            this.AODlabel.Size = new System.Drawing.Size(92, 23);
            this.AODlabel.TabIndex = 2;
            this.AODlabel.Text = "As of date";
            // 
            // dobpicker
            // 
            this.dobpicker.CalendarFont = new System.Drawing.Font("Segoe UI", 9F);
            this.dobpicker.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dobpicker.Location = new System.Drawing.Point(24, 58);
            this.dobpicker.Name = "dobpicker";
            this.dobpicker.Size = new System.Drawing.Size(335, 30);
            this.dobpicker.TabIndex = 1;
            this.toolTip1.SetToolTip(this.dobpicker, "Select your date of birth");
            this.dobpicker.ValueChanged += new System.EventHandler(this.dtpBirthDate_ValueChanged);
            // 
            // DOBlabel
            // 
            this.DOBlabel.AutoSize = true;
            this.DOBlabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.DOBlabel.Location = new System.Drawing.Point(20, 33);
            this.DOBlabel.Name = "DOBlabel";
            this.DOBlabel.Size = new System.Drawing.Size(86, 23);
            this.DOBlabel.TabIndex = 0;
            this.DOBlabel.Text = "Birthdate";
            // 
            // resultPanel
            // 
            this.resultPanel.BackColor = System.Drawing.Color.White;
            this.resultPanel.Controls.Add(this.grpResults);
            this.resultPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.resultPanel.Location = new System.Drawing.Point(408, 3);
            this.resultPanel.Name = "resultPanel";
            this.resultPanel.Padding = new System.Windows.Forms.Padding(20);
            this.resultPanel.Size = new System.Drawing.Size(489, 284);
            this.resultPanel.TabIndex = 1;
            // 
            // grpResults
            // 
            this.grpResults.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpResults.Controls.Add(this.Summarylable);
            this.grpResults.Controls.Add(this.Dayslabel);
            this.grpResults.Controls.Add(this.monthlabel);
            this.grpResults.Controls.Add(this.Yearslabel);
            this.grpResults.Controls.Add(this.lblDaysCaption);
            this.grpResults.Controls.Add(this.lblMonthsCaption);
            this.grpResults.Controls.Add(this.lblYearsCaption);
            this.grpResults.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpResults.Location = new System.Drawing.Point(24, 24);
            this.grpResults.Name = "grpResults";
            this.grpResults.Padding = new System.Windows.Forms.Padding(15);
            this.grpResults.Size = new System.Drawing.Size(441, 230);
            this.grpResults.TabIndex = 0;
            this.grpResults.TabStop = false;
            this.grpResults.Text = "Result";
            // 
            // Summarylable
            // 
            this.Summarylable.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.Summarylable.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.Summarylable.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(66)))), ((int)(((byte)(66)))), ((int)(((byte)(66)))));
            this.Summarylable.Location = new System.Drawing.Point(18, 170);
            this.Summarylable.Name = "Summarylable";
            this.Summarylable.Size = new System.Drawing.Size(405, 40);
            this.Summarylable.TabIndex = 6;
            this.Summarylable.Text = "Enter dates and click Calculate";
            // 
            // Dayslabel
            // 
            this.Dayslabel.AutoSize = true;
            this.Dayslabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Dayslabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(111)))), ((int)(((byte)(97)))));
            this.Dayslabel.Location = new System.Drawing.Point(320, 90);
            this.Dayslabel.Name = "Dayslabel";
            this.Dayslabel.Size = new System.Drawing.Size(30, 41);
            this.Dayslabel.TabIndex = 5;
            this.Dayslabel.Text = "-";
            // 
            // monthlabel
            // 
            this.monthlabel.AutoSize = true;
            this.monthlabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.monthlabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(200)))), ((int)(((byte)(120)))));
            this.monthlabel.Location = new System.Drawing.Point(182, 90);
            this.monthlabel.Name = "monthlabel";
            this.monthlabel.Size = new System.Drawing.Size(30, 41);
            this.monthlabel.TabIndex = 4;
            this.monthlabel.Text = "-";
            // 
            // Yearslabel
            // 
            this.Yearslabel.AutoSize = true;
            this.Yearslabel.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.Yearslabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(88)))), ((int)(((byte)(86)))), ((int)(((byte)(214)))));
            this.Yearslabel.Location = new System.Drawing.Point(52, 90);
            this.Yearslabel.Name = "Yearslabel";
            this.Yearslabel.Size = new System.Drawing.Size(30, 41);
            this.Yearslabel.TabIndex = 3;
            this.Yearslabel.Text = "-";
            // 
            // lblDaysCaption
            // 
            this.lblDaysCaption.AutoSize = true;
            this.lblDaysCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblDaysCaption.Location = new System.Drawing.Point(322, 60);
            this.lblDaysCaption.Name = "lblDaysCaption";
            this.lblDaysCaption.Size = new System.Drawing.Size(46, 23);
            this.lblDaysCaption.TabIndex = 2;
            this.lblDaysCaption.Text = "Days";
            // 
            // lblMonthsCaption
            // 
            this.lblMonthsCaption.AutoSize = true;
            this.lblMonthsCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblMonthsCaption.Location = new System.Drawing.Point(184, 60);
            this.lblMonthsCaption.Name = "lblMonthsCaption";
            this.lblMonthsCaption.Size = new System.Drawing.Size(68, 23);
            this.lblMonthsCaption.TabIndex = 1;
            this.lblMonthsCaption.Text = "Months";
            // 
            // lblYearsCaption
            // 
            this.lblYearsCaption.AutoSize = true;
            this.lblYearsCaption.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblYearsCaption.Location = new System.Drawing.Point(54, 60);
            this.lblYearsCaption.Name = "lblYearsCaption";
            this.lblYearsCaption.Size = new System.Drawing.Size(49, 23);
            this.lblYearsCaption.TabIndex = 0;
            this.lblYearsCaption.Text = "Years";
            // 
            // logGroupBox
            // 
            this.logGroupBox.Controls.Add(this.activity_loglist);
            this.logGroupBox.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.logGroupBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.logGroupBox.Location = new System.Drawing.Point(0, 350);
            this.logGroupBox.Name = "logGroupBox";
            this.logGroupBox.Padding = new System.Windows.Forms.Padding(10);
            this.logGroupBox.Size = new System.Drawing.Size(900, 250);
            this.logGroupBox.TabIndex = 2;
            this.logGroupBox.TabStop = false;
            this.logGroupBox.Text = "Activity Log";
            // 
            // activity_loglist
            // 
            this.activity_loglist.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.activity_loglist.Dock = System.Windows.Forms.DockStyle.Fill;
            this.activity_loglist.Font = new System.Drawing.Font("Consolas", 9F);
            this.activity_loglist.FormattingEnabled = true;
            this.activity_loglist.IntegralHeight = false;
            this.activity_loglist.ItemHeight = 18;
            this.activity_loglist.Location = new System.Drawing.Point(10, 30);
            this.activity_loglist.Name = "activity_loglist";
            this.activity_loglist.Size = new System.Drawing.Size(880, 210);
            this.activity_loglist.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(246)))), ((int)(((byte)(250)))));
            this.ClientSize = new System.Drawing.Size(900, 600);
            this.Controls.Add(this.mainLayout);
            this.Controls.Add(this.logGroupBox);
            this.Controls.Add(this.headerPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(750, 520);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Age Calculator";
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.mainLayout.ResumeLayout(false);
            this.inputPanel.ResumeLayout(false);
            this.inputPanel.PerformLayout();
            this.resultPanel.ResumeLayout(false);
            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.logGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
    }
}