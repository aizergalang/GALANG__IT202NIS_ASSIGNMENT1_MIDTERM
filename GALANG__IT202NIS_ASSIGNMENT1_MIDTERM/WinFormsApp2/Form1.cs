using System;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private double ComputeAssessment(double score, double total)
        {
            if (total == 0)
                throw new DivideByZeroException("Total score cannot be zero.");
            if (score > total)
                throw new ArgumentException("Score cannot be greater than Total.");
            if (score < 0 || total < 0)
                throw new ArgumentException("Values must not be negative.");

            return (score / total) * 60 + 40;
        }

        private double Parse(TextBox tb, string fieldName)
        {
            if (!double.TryParse(tb.Text, out double val))
                throw new FormatException($"Please enter a valid number for: {fieldName}");
            return val;
        }

        private double GroupAverage(double[] scores, double[] totals)
        {
            double sum = 0;
            for (int i = 0; i < scores.Length; i++)
                sum += ComputeAssessment(scores[i], totals[i]);
            return sum / scores.Length;
        }

        private void btnCompute_Click(object sender, EventArgs e)
        {
            try
            {

                double pClassPerf = GroupAverage(
                    new[] { Parse(txtP_A1S, "P Assign1 Score"), Parse(txtP_A2S, "P Assign2 Score"), Parse(txtP_SW1S, "P Seatwork1 Score"), Parse(txtP_SW2S, "P Seatwork2 Score"), Parse(txtP_R1S, "P Recitation1 Score"), Parse(txtP_R2S, "P Recitation2 Score") },
                    new[] { Parse(txtP_A1T, "P Assign1 Total"), Parse(txtP_A2T, "P Assign2 Total"), Parse(txtP_SW1T, "P Seatwork1 Total"), Parse(txtP_SW2T, "P Seatwork2 Total"), Parse(txtP_R1T, "P Recitation1 Total"), Parse(txtP_R2T, "P Recitation2 Total") }
                );
                txtP_CPAvg.Text = pClassPerf.ToString("F2");

                double pLabEx = GroupAverage(
                    new[] { Parse(txtP_L1S, "P Lab1 Score"), Parse(txtP_L2S, "P Lab2 Score"), Parse(txtP_L3S, "P Lab3 Score"), Parse(txtP_L4S, "P Lab4 Score") },
                    new[] { Parse(txtP_L1T, "P Lab1 Total"), Parse(txtP_L2T, "P Lab2 Total"), Parse(txtP_L3T, "P Lab3 Total"), Parse(txtP_L4T, "P Lab4 Total") }
                );
                txtP_LEAvg.Text = pLabEx.ToString("F2");

                double pQuizzes = GroupAverage(
                    new[] { Parse(txtP_Q1S, "P Quiz1 Score"), Parse(txtP_Q2S, "P Quiz2 Score"), Parse(txtP_Q3S, "P Quiz3 Score") },
                    new[] { Parse(txtP_Q1T, "P Quiz1 Total"), Parse(txtP_Q2T, "P Quiz2 Total"), Parse(txtP_Q3T, "P Quiz3 Total") }
                );
                txtP_QAvg.Text = pQuizzes.ToString("F2");

                double pLabExam = GroupAverage(
                    new[] { Parse(txtP_LE1S, "P LabExam1 Score"), Parse(txtP_LE2S, "P LabExam2 Score") },
                    new[] { Parse(txtP_LE1T, "P LabExam1 Total"), Parse(txtP_LE2T, "P LabExam2 Total") }
                );
                txtP_LExAvg.Text = pLabExam.ToString("F2");

                double pWritten = ComputeAssessment(Parse(txtP_WS, "P Written Score"), Parse(txtP_WT, "P Written Total"));
                txtP_WAvg.Text = pWritten.ToString("F2");

                double prelim = (pClassPerf * 0.10) + (pLabEx * 0.10) + (pQuizzes * 0.20) + (pLabExam * 0.20) + (pWritten * 0.40);
                txtPrelimGrade.Text = prelim.ToString("F2");

                double mClassPerf = GroupAverage(
                    new[] { Parse(txtM_A1S, "M Assign1 Score"), Parse(txtM_A2S, "M Assign2 Score"), Parse(txtM_SW1S, "M Seatwork1 Score"), Parse(txtM_SW2S, "M Seatwork2 Score"), Parse(txtM_R1S, "M Recitation1 Score"), Parse(txtM_R2S, "M Recitation2 Score") },
                    new[] { Parse(txtM_A1T, "M Assign1 Total"), Parse(txtM_A2T, "M Assign2 Total"), Parse(txtM_SW1T, "M Seatwork1 Total"), Parse(txtM_SW2T, "M Seatwork2 Total"), Parse(txtM_R1T, "M Recitation1 Total"), Parse(txtM_R2T, "M Recitation2 Total") }
                );
                txtM_CPAvg.Text = mClassPerf.ToString("F2");

                double mLabEx = GroupAverage(
                    new[] { Parse(txtM_L1S, "M Lab1 Score"), Parse(txtM_L2S, "M Lab2 Score"), Parse(txtM_L3S, "M Lab3 Score"), Parse(txtM_L4S, "M Lab4 Score") },
                    new[] { Parse(txtM_L1T, "M Lab1 Total"), Parse(txtM_L2T, "M Lab2 Total"), Parse(txtM_L3T, "M Lab3 Total"), Parse(txtM_L4T, "M Lab4 Total") }
                );
                txtM_LEAvg.Text = mLabEx.ToString("F2");

                double mQuizzes = GroupAverage(
                    new[] { Parse(txtM_Q1S, "M Quiz1 Score"), Parse(txtM_Q2S, "M Quiz2 Score"), Parse(txtM_Q3S, "M Quiz3 Score") },
                    new[] { Parse(txtM_Q1T, "M Quiz1 Total"), Parse(txtM_Q2T, "M Quiz2 Total"), Parse(txtM_Q3T, "M Quiz3 Total") }
                );
                txtM_QAvg.Text = mQuizzes.ToString("F2");

                double mLabExam = GroupAverage(
                    new[] { Parse(txtM_LE1S, "M LabExam1 Score"), Parse(txtM_LE2S, "M LabExam2 Score") },
                    new[] { Parse(txtM_LE1T, "M LabExam1 Total"), Parse(txtM_LE2T, "M LabExam2 Total") }
                );
                txtM_LExAvg.Text = mLabExam.ToString("F2");

                double mWritten = ComputeAssessment(Parse(txtM_WS, "M Written Score"), Parse(txtM_WT, "M Written Total"));
                txtM_WAvg.Text = mWritten.ToString("F2");

                double midterm = (mClassPerf * 0.10) + (mLabEx * 0.10) + (mQuizzes * 0.20) + (mLabExam * 0.20) + (mWritten * 0.40);
                txtMidtermGrade.Text = midterm.ToString("F2");

                double fClassPerf = GroupAverage(
                    new[] { Parse(txtF_A1S, "F Assign1 Score"), Parse(txtF_A2S, "F Assign2 Score"), Parse(txtF_SW1S, "F Seatwork1 Score"), Parse(txtF_SW2S, "F Seatwork2 Score"), Parse(txtF_R1S, "F Recitation1 Score"), Parse(txtF_R2S, "F Recitation2 Score") },
                    new[] { Parse(txtF_A1T, "F Assign1 Total"), Parse(txtF_A2T, "F Assign2 Total"), Parse(txtF_SW1T, "F Seatwork1 Total"), Parse(txtF_SW2T, "F Seatwork2 Total"), Parse(txtF_R1T, "F Recitation1 Total"), Parse(txtF_R2T, "F Recitation2 Total") }
                );
                txtF_CPAvg.Text = fClassPerf.ToString("F2");

                double fLabEx = GroupAverage(
                    new[] { Parse(txtF_L1S, "F Lab1 Score"), Parse(txtF_L2S, "F Lab2 Score"), Parse(txtF_L3S, "F Lab3 Score"), Parse(txtF_L4S, "F Lab4 Score") },
                    new[] { Parse(txtF_L1T, "F Lab1 Total"), Parse(txtF_L2T, "F Lab2 Total"), Parse(txtF_L3T, "F Lab3 Total"), Parse(txtF_L4T, "F Lab4 Total") }
                );
                txtF_LEAvg.Text = fLabEx.ToString("F2");

                double fQuizzes = GroupAverage(
                    new[] { Parse(txtF_Q1S, "F Quiz1 Score"), Parse(txtF_Q2S, "F Quiz2 Score"), Parse(txtF_Q3S, "F Quiz3 Score") },
                    new[] { Parse(txtF_Q1T, "F Quiz1 Total"), Parse(txtF_Q2T, "F Quiz2 Total"), Parse(txtF_Q3T, "F Quiz3 Total") }
                );
                txtF_QAvg.Text = fQuizzes.ToString("F2");

                double fPresent = ComputeAssessment(Parse(txtF_PrS, "F Presentation Score"), Parse(txtF_PrT, "F Presentation Total"));
                double fManuscript = ComputeAssessment(Parse(txtF_MS, "F Manuscript Score"), Parse(txtF_MT, "F Manuscript Total"));
                double fProject = (fPresent + fManuscript) / 2;
                txtF_ProjAvg.Text = fProject.ToString("F2");

                double fWritten = ComputeAssessment(Parse(txtF_WS, "F Written Score"), Parse(txtF_WT, "F Written Total"));
                txtF_WAvg.Text = fWritten.ToString("F2");

                double finals = (fClassPerf * 0.05) + (fLabEx * 0.10) + (fQuizzes * 0.20) + (fProject * 0.25) + (fWritten * 0.40);
                txtFinalsGrade.Text = finals.ToString("F2");

                double finalGrade = (prelim * 0.33) + (midterm * 0.33) + (finals * 0.33);
                txtFinalGrade.Text = finalGrade.ToString("F2");
                txtRemarks.Text = finalGrade >= 75 ? "PASSED" : "FAILED";
            }
            catch (FormatException ex)
            {
                MessageBox.Show(ex.Message, "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DivideByZeroException ex)
            {
                MessageBox.Show(ex.Message, "Division Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearTextBoxes(this);
        }

        private void ClearTextBoxes(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is TextBox tb)
                    tb.Clear();
                else
                    ClearTextBoxes(ctrl);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to exit?", "Exit",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }
    }
}
