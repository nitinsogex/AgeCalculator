using System;
using System.Windows.Forms;

namespace AgeCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // Initialize defaults
            dobpicker.MaxDate = DateTime.Today;
            aodpicker.MaxDate = DateTime.Today.AddYears(200); // allow future age calc if needed
            pickToday.Checked = true;
            aodpicker.Value = DateTime.Today;
            aodpicker.Enabled = false;
            AddLog("Application loaded, defaults set: AOD = Today, DOB max = Today.");
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            var birth = dobpicker.Value.Date;
            var asOf = pickToday.Checked ? DateTime.Today : aodpicker.Value.Date;

            AddLog(string.Format("Calculate btn clicked. Birthdate: {0:d}, As of: {1:d}.", birth, asOf));

            if (asOf < birth)
            {
                AddLog("Error: As of date is earlier than birthdate.");
                MessageBox.Show(this, "As of date must be on or after the birthdate.", "Invalid dates", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ClearResults("Enter valid dates and click Calculate");
                return;
            }

            int years, months, days;
            CalculateAge(birth, asOf, out years, out months, out days);

            Yearslabel.Text = years.ToString();
            monthlabel.Text = months.ToString();
            Dayslabel.Text = days.ToString();
            Summarylable.Text = string.Format("Age: {0} year{1}, {2} month{3}, {4} day{5}",
                years, years == 1 ? "" : "s",
                months, months == 1 ? "" : "s",
                days, days == 1 ? "" : "s");

            AddLog(string.Format("Result => Years: {0}, Months: {1}, Days: {2}.", years, months, days));
        }

        private void dtpBirthDate_ValueChanged(object sender, EventArgs e)
        {
            AddLog(string.Format("Birthdate changed to {0:D}.", dobpicker.Value.Date));
        }

        private void dtpAsOfDate_ValueChanged(object sender, EventArgs e)
        {
            AddLog(string.Format("As of date changed to {0:D}.", aodpicker.Value.Date));
        }

        private void chkUseToday_CheckedChanged(object sender, EventArgs e)
        {
            aodpicker.Enabled = !pickToday.Checked;
            if (pickToday.Checked)
            {
                aodpicker.Value = DateTime.Today;
                AddLog("Use today enabled. As of date set to Today.");
            }
            else
            {
                AddLog("Use today disabled. you can pick a custom date.");
            }
        }

        private void AddLog(string message)
        {
            var stamp = DateTime.Now.ToString("HH:mm:ss");
            activity_loglist.Items.Insert(0, string.Format("[{0}] {1}", stamp, message));
        }

        private void ClearResults(string summary)
        {
            Yearslabel.Text = "-";
            monthlabel.Text = "-";
            Dayslabel.Text = "-";
            Summarylable.Text = summary;
        }

        private void CalculateAge(DateTime birth, DateTime asOf, out int years, out int months, out int days)
        {
            years = asOf.Year - birth.Year;
            months = asOf.Month - birth.Month;
            days = asOf.Day - birth.Day;

            if (days < 0)
            {
                months--;
                var prevMonth = asOf.AddMonths(-1);
                var daysInPrevMonth = DateTime.DaysInMonth(prevMonth.Year, prevMonth.Month);
                days += daysInPrevMonth;
            }

            if (months < 0)
            {
                years--;
                months += 12;
            }
        }
    }
}