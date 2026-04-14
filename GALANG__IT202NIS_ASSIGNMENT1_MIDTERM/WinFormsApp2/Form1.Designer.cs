namespace WinFormsApp2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.tabControl1 = new System.Windows.Forms.TabControl();
            this.tabPrelim = new System.Windows.Forms.TabPage();
            this.tabMidterm = new System.Windows.Forms.TabPage();
            this.tabFinals = new System.Windows.Forms.TabPage();
            this.tabResults = new System.Windows.Forms.TabPage();

            // ── PRELIM CONTROLS ──
            this.grpP_CP    = new System.Windows.Forms.GroupBox();
            this.grpP_LE    = new System.Windows.Forms.GroupBox();
            this.grpP_Q     = new System.Windows.Forms.GroupBox();
            this.grpP_LEx   = new System.Windows.Forms.GroupBox();
            this.grpP_W     = new System.Windows.Forms.GroupBox();

            // Class Performance
            this.txtP_A1S   = new System.Windows.Forms.TextBox(); this.txtP_A1T = new System.Windows.Forms.TextBox();
            this.txtP_A2S   = new System.Windows.Forms.TextBox(); this.txtP_A2T = new System.Windows.Forms.TextBox();
            this.txtP_SW1S  = new System.Windows.Forms.TextBox(); this.txtP_SW1T = new System.Windows.Forms.TextBox();
            this.txtP_SW2S  = new System.Windows.Forms.TextBox(); this.txtP_SW2T = new System.Windows.Forms.TextBox();
            this.txtP_R1S   = new System.Windows.Forms.TextBox(); this.txtP_R1T = new System.Windows.Forms.TextBox();
            this.txtP_R2S   = new System.Windows.Forms.TextBox(); this.txtP_R2T = new System.Windows.Forms.TextBox();
            this.txtP_CPAvg = new System.Windows.Forms.TextBox();
            // Lab Exercise
            this.txtP_L1S   = new System.Windows.Forms.TextBox(); this.txtP_L1T = new System.Windows.Forms.TextBox();
            this.txtP_L2S   = new System.Windows.Forms.TextBox(); this.txtP_L2T = new System.Windows.Forms.TextBox();
            this.txtP_L3S   = new System.Windows.Forms.TextBox(); this.txtP_L3T = new System.Windows.Forms.TextBox();
            this.txtP_L4S   = new System.Windows.Forms.TextBox(); this.txtP_L4T = new System.Windows.Forms.TextBox();
            this.txtP_LEAvg = new System.Windows.Forms.TextBox();
            // Quizzes
            this.txtP_Q1S   = new System.Windows.Forms.TextBox(); this.txtP_Q1T = new System.Windows.Forms.TextBox();
            this.txtP_Q2S   = new System.Windows.Forms.TextBox(); this.txtP_Q2T = new System.Windows.Forms.TextBox();
            this.txtP_Q3S   = new System.Windows.Forms.TextBox(); this.txtP_Q3T = new System.Windows.Forms.TextBox();
            this.txtP_QAvg  = new System.Windows.Forms.TextBox();
            // Lab Exam
            this.txtP_LE1S  = new System.Windows.Forms.TextBox(); this.txtP_LE1T = new System.Windows.Forms.TextBox();
            this.txtP_LE2S  = new System.Windows.Forms.TextBox(); this.txtP_LE2T = new System.Windows.Forms.TextBox();
            this.txtP_LExAvg= new System.Windows.Forms.TextBox();
            // Written
            this.txtP_WS    = new System.Windows.Forms.TextBox(); this.txtP_WT = new System.Windows.Forms.TextBox();
            this.txtP_WAvg  = new System.Windows.Forms.TextBox();
            this.txtPrelimGrade = new System.Windows.Forms.TextBox();
            this.lblPrelimGrade = new System.Windows.Forms.Label();

            // ── MIDTERM CONTROLS ──
            this.grpM_CP    = new System.Windows.Forms.GroupBox();
            this.grpM_LE    = new System.Windows.Forms.GroupBox();
            this.grpM_Q     = new System.Windows.Forms.GroupBox();
            this.grpM_LEx   = new System.Windows.Forms.GroupBox();
            this.grpM_W     = new System.Windows.Forms.GroupBox();

            this.txtM_A1S   = new System.Windows.Forms.TextBox(); this.txtM_A1T = new System.Windows.Forms.TextBox();
            this.txtM_A2S   = new System.Windows.Forms.TextBox(); this.txtM_A2T = new System.Windows.Forms.TextBox();
            this.txtM_SW1S  = new System.Windows.Forms.TextBox(); this.txtM_SW1T = new System.Windows.Forms.TextBox();
            this.txtM_SW2S  = new System.Windows.Forms.TextBox(); this.txtM_SW2T = new System.Windows.Forms.TextBox();
            this.txtM_R1S   = new System.Windows.Forms.TextBox(); this.txtM_R1T = new System.Windows.Forms.TextBox();
            this.txtM_R2S   = new System.Windows.Forms.TextBox(); this.txtM_R2T = new System.Windows.Forms.TextBox();
            this.txtM_CPAvg = new System.Windows.Forms.TextBox();

            this.txtM_L1S   = new System.Windows.Forms.TextBox(); this.txtM_L1T = new System.Windows.Forms.TextBox();
            this.txtM_L2S   = new System.Windows.Forms.TextBox(); this.txtM_L2T = new System.Windows.Forms.TextBox();
            this.txtM_L3S   = new System.Windows.Forms.TextBox(); this.txtM_L3T = new System.Windows.Forms.TextBox();
            this.txtM_L4S   = new System.Windows.Forms.TextBox(); this.txtM_L4T = new System.Windows.Forms.TextBox();
            this.txtM_LEAvg = new System.Windows.Forms.TextBox();

            this.txtM_Q1S   = new System.Windows.Forms.TextBox(); this.txtM_Q1T = new System.Windows.Forms.TextBox();
            this.txtM_Q2S   = new System.Windows.Forms.TextBox(); this.txtM_Q2T = new System.Windows.Forms.TextBox();
            this.txtM_Q3S   = new System.Windows.Forms.TextBox(); this.txtM_Q3T = new System.Windows.Forms.TextBox();
            this.txtM_QAvg  = new System.Windows.Forms.TextBox();

            this.txtM_LE1S  = new System.Windows.Forms.TextBox(); this.txtM_LE1T = new System.Windows.Forms.TextBox();
            this.txtM_LE2S  = new System.Windows.Forms.TextBox(); this.txtM_LE2T = new System.Windows.Forms.TextBox();
            this.txtM_LExAvg= new System.Windows.Forms.TextBox();

            this.txtM_WS    = new System.Windows.Forms.TextBox(); this.txtM_WT = new System.Windows.Forms.TextBox();
            this.txtM_WAvg  = new System.Windows.Forms.TextBox();
            this.txtMidtermGrade = new System.Windows.Forms.TextBox();
            this.lblMidtermGrade = new System.Windows.Forms.Label();

            // ── FINALS CONTROLS ──
            this.grpF_CP    = new System.Windows.Forms.GroupBox();
            this.grpF_LE    = new System.Windows.Forms.GroupBox();
            this.grpF_Q     = new System.Windows.Forms.GroupBox();
            this.grpF_Proj  = new System.Windows.Forms.GroupBox();
            this.grpF_W     = new System.Windows.Forms.GroupBox();

            this.txtF_A1S   = new System.Windows.Forms.TextBox(); this.txtF_A1T = new System.Windows.Forms.TextBox();
            this.txtF_A2S   = new System.Windows.Forms.TextBox(); this.txtF_A2T = new System.Windows.Forms.TextBox();
            this.txtF_SW1S  = new System.Windows.Forms.TextBox(); this.txtF_SW1T = new System.Windows.Forms.TextBox();
            this.txtF_SW2S  = new System.Windows.Forms.TextBox(); this.txtF_SW2T = new System.Windows.Forms.TextBox();
            this.txtF_R1S   = new System.Windows.Forms.TextBox(); this.txtF_R1T = new System.Windows.Forms.TextBox();
            this.txtF_R2S   = new System.Windows.Forms.TextBox(); this.txtF_R2T = new System.Windows.Forms.TextBox();
            this.txtF_CPAvg = new System.Windows.Forms.TextBox();

            this.txtF_L1S   = new System.Windows.Forms.TextBox(); this.txtF_L1T = new System.Windows.Forms.TextBox();
            this.txtF_L2S   = new System.Windows.Forms.TextBox(); this.txtF_L2T = new System.Windows.Forms.TextBox();
            this.txtF_L3S   = new System.Windows.Forms.TextBox(); this.txtF_L3T = new System.Windows.Forms.TextBox();
            this.txtF_L4S   = new System.Windows.Forms.TextBox(); this.txtF_L4T = new System.Windows.Forms.TextBox();
            this.txtF_LEAvg = new System.Windows.Forms.TextBox();

            this.txtF_Q1S   = new System.Windows.Forms.TextBox(); this.txtF_Q1T = new System.Windows.Forms.TextBox();
            this.txtF_Q2S   = new System.Windows.Forms.TextBox(); this.txtF_Q2T = new System.Windows.Forms.TextBox();
            this.txtF_Q3S   = new System.Windows.Forms.TextBox(); this.txtF_Q3T = new System.Windows.Forms.TextBox();
            this.txtF_QAvg  = new System.Windows.Forms.TextBox();

            this.txtF_PrS   = new System.Windows.Forms.TextBox(); this.txtF_PrT = new System.Windows.Forms.TextBox();
            this.txtF_MS    = new System.Windows.Forms.TextBox(); this.txtF_MT  = new System.Windows.Forms.TextBox();
            this.txtF_ProjAvg = new System.Windows.Forms.TextBox();

            this.txtF_WS    = new System.Windows.Forms.TextBox(); this.txtF_WT = new System.Windows.Forms.TextBox();
            this.txtF_WAvg  = new System.Windows.Forms.TextBox();
            this.txtFinalsGrade = new System.Windows.Forms.TextBox();
            this.lblFinalsGrade = new System.Windows.Forms.Label();

            // ── RESULTS & BUTTONS ──
            this.txtFinalGrade = new System.Windows.Forms.TextBox();
            this.txtRemarks    = new System.Windows.Forms.TextBox();
            this.btnCompute    = new System.Windows.Forms.Button();
            this.btnClear      = new System.Windows.Forms.Button();
            this.btnExit       = new System.Windows.Forms.Button();

            this.tabControl1.SuspendLayout();
            this.SuspendLayout();

            // ════════════════════════════════════════
            //  TAB CONTROL
            // ════════════════════════════════════════
            this.tabControl1.Controls.Add(this.tabPrelim);
            this.tabControl1.Controls.Add(this.tabMidterm);
            this.tabControl1.Controls.Add(this.tabFinals);
            this.tabControl1.Controls.Add(this.tabResults);
            this.tabControl1.Location  = new System.Drawing.Point(10, 10);
            this.tabControl1.Size      = new System.Drawing.Size(980, 560);
            this.tabControl1.Name      = "tabControl1";
            this.tabControl1.SelectedIndex = 0;

            // ─── Tab pages ───
            this.tabPrelim.Text  = "PRELIM";   this.tabPrelim.Name  = "tabPrelim";  this.tabPrelim.UseVisualStyleBackColor  = true;
            this.tabMidterm.Text = "MIDTERM";  this.tabMidterm.Name = "tabMidterm"; this.tabMidterm.UseVisualStyleBackColor = true;
            this.tabFinals.Text  = "FINALS";   this.tabFinals.Name  = "tabFinals";  this.tabFinals.UseVisualStyleBackColor  = true;
            this.tabResults.Text = "RESULTS";  this.tabResults.Name = "tabResults"; this.tabResults.UseVisualStyleBackColor = true;

            // ════════════════════════════════════════
            //  LOCAL HELPERS
            // ════════════════════════════════════════
            System.Windows.Forms.Label MakeLabel(string text, int x, int y, int w = 130)
            {
                return new System.Windows.Forms.Label { Text = text, Location = new System.Drawing.Point(x, y), Size = new System.Drawing.Size(w, 20), Font = new System.Drawing.Font("Segoe UI", 8f) };
            }
            void StyleTxt(System.Windows.Forms.TextBox tb, int x, int y, bool readOnly = false)
            {
                tb.Location  = new System.Drawing.Point(x, y);
                tb.Size      = new System.Drawing.Size(60, 22);
                tb.Font      = new System.Drawing.Font("Segoe UI", 8.5f);
                tb.ReadOnly  = readOnly;
                tb.BackColor = readOnly ? System.Drawing.Color.LightYellow : System.Drawing.Color.White;
                tb.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            }
            void AddRowToGroup(System.Windows.Forms.GroupBox grp, string label, System.Windows.Forms.TextBox scoreBox, System.Windows.Forms.TextBox totalBox, int row)
            {
                int y = 22 + row * 28;
                grp.Controls.Add(MakeLabel(label, 8, y + 2));
                StyleTxt(scoreBox, 145, y); grp.Controls.Add(scoreBox);
                StyleTxt(totalBox, 215, y); grp.Controls.Add(totalBox);
                grp.Controls.Add(MakeLabel("Score", 145, 4, 60));
                grp.Controls.Add(MakeLabel("Total", 215, 4, 60));
            }
            void AddAvgRow(System.Windows.Forms.GroupBox grp, System.Windows.Forms.TextBox avgBox, int row)
            {
                int y = 22 + row * 28;
                grp.Controls.Add(MakeLabel("Average:", 145, y + 2, 60));
                StyleTxt(avgBox, 215, y, true); grp.Controls.Add(avgBox);
            }
            void StyleGroup(System.Windows.Forms.GroupBox grp, string text, int x, int y, int w, int h)
            {
                grp.Text     = text;
                grp.Location = new System.Drawing.Point(x, y);
                grp.Size     = new System.Drawing.Size(w, h);
                grp.Font     = new System.Drawing.Font("Segoe UI", 8.5f, System.Drawing.FontStyle.Bold);
            }

            // ════════════════════════════════════════
            //  PRELIM TAB
            // ════════════════════════════════════════
            StyleGroup(grpP_CP, "Class Performance (10%)", 10, 10, 300, 220);
            AddRowToGroup(grpP_CP, "Assignment 1:", txtP_A1S,  txtP_A1T,  0);
            AddRowToGroup(grpP_CP, "Assignment 2:", txtP_A2S,  txtP_A2T,  1);
            AddRowToGroup(grpP_CP, "Seatwork 1:",   txtP_SW1S, txtP_SW1T, 2);
            AddRowToGroup(grpP_CP, "Seatwork 2:",   txtP_SW2S, txtP_SW2T, 3);
            AddRowToGroup(grpP_CP, "Recitation 1:", txtP_R1S,  txtP_R1T,  4);
            AddRowToGroup(grpP_CP, "Recitation 2:", txtP_R2S,  txtP_R2T,  5);
            AddAvgRow(grpP_CP, txtP_CPAvg, 6);
            tabPrelim.Controls.Add(grpP_CP);

            StyleGroup(grpP_LE, "Laboratory Exercise (10%)", 320, 10, 300, 140);
            AddRowToGroup(grpP_LE, "Lab 1:", txtP_L1S, txtP_L1T, 0);
            AddRowToGroup(grpP_LE, "Lab 2:", txtP_L2S, txtP_L2T, 1);
            AddRowToGroup(grpP_LE, "Lab 3:", txtP_L3S, txtP_L3T, 2);
            AddRowToGroup(grpP_LE, "Lab 4:", txtP_L4S, txtP_L4T, 3);
            AddAvgRow(grpP_LE, txtP_LEAvg, 4);
            tabPrelim.Controls.Add(grpP_LE);

            StyleGroup(grpP_Q, "Quizzes (20%)", 630, 10, 300, 120);
            AddRowToGroup(grpP_Q, "Quiz 1:", txtP_Q1S, txtP_Q1T, 0);
            AddRowToGroup(grpP_Q, "Quiz 2:", txtP_Q2S, txtP_Q2T, 1);
            AddRowToGroup(grpP_Q, "Quiz 3:", txtP_Q3S, txtP_Q3T, 2);
            AddAvgRow(grpP_Q, txtP_QAvg, 3);
            tabPrelim.Controls.Add(grpP_Q);

            StyleGroup(grpP_LEx, "Lab Exam (20%)", 320, 160, 300, 95);
            AddRowToGroup(grpP_LEx, "Lab Exam 1:", txtP_LE1S, txtP_LE1T, 0);
            AddRowToGroup(grpP_LEx, "Lab Exam 2:", txtP_LE2S, txtP_LE2T, 1);
            AddAvgRow(grpP_LEx, txtP_LExAvg, 2);
            tabPrelim.Controls.Add(grpP_LEx);

            StyleGroup(grpP_W, "Written Exam (40%)", 630, 140, 300, 70);
            AddRowToGroup(grpP_W, "Midterm Exam:", txtP_WS, txtP_WT, 0);
            AddAvgRow(grpP_W, txtP_WAvg, 1);
            tabPrelim.Controls.Add(grpP_W);

            tabPrelim.Controls.Add(MakeLabel("PRELIM GRADE:", 10, 270, 120));
            StyleTxt(txtPrelimGrade, 140, 267, true);
            txtPrelimGrade.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            txtPrelimGrade.Size = new System.Drawing.Size(80, 24);
            tabPrelim.Controls.Add(txtPrelimGrade);

            // ════════════════════════════════════════
            //  MIDTERM TAB
            // ════════════════════════════════════════
            StyleGroup(grpM_CP, "Class Performance (10%)", 10, 10, 300, 220);
            AddRowToGroup(grpM_CP, "Assignment 1:", txtM_A1S,  txtM_A1T,  0);
            AddRowToGroup(grpM_CP, "Assignment 2:", txtM_A2S,  txtM_A2T,  1);
            AddRowToGroup(grpM_CP, "Seatwork 1:",   txtM_SW1S, txtM_SW1T, 2);
            AddRowToGroup(grpM_CP, "Seatwork 2:",   txtM_SW2S, txtM_SW2T, 3);
            AddRowToGroup(grpM_CP, "Recitation 1:", txtM_R1S,  txtM_R1T,  4);
            AddRowToGroup(grpM_CP, "Recitation 2:", txtM_R2S,  txtM_R2T,  5);
            AddAvgRow(grpM_CP, txtM_CPAvg, 6);
            tabMidterm.Controls.Add(grpM_CP);

            StyleGroup(grpM_LE, "Laboratory Exercise (10%)", 320, 10, 300, 140);
            AddRowToGroup(grpM_LE, "Lab 1:", txtM_L1S, txtM_L1T, 0);
            AddRowToGroup(grpM_LE, "Lab 2:", txtM_L2S, txtM_L2T, 1);
            AddRowToGroup(grpM_LE, "Lab 3:", txtM_L3S, txtM_L3T, 2);
            AddRowToGroup(grpM_LE, "Lab 4:", txtM_L4S, txtM_L4T, 3);
            AddAvgRow(grpM_LE, txtM_LEAvg, 4);
            tabMidterm.Controls.Add(grpM_LE);

            StyleGroup(grpM_Q, "Quizzes (20%)", 630, 10, 300, 120);
            AddRowToGroup(grpM_Q, "Quiz 1:", txtM_Q1S, txtM_Q1T, 0);
            AddRowToGroup(grpM_Q, "Quiz 2:", txtM_Q2S, txtM_Q2T, 1);
            AddRowToGroup(grpM_Q, "Quiz 3:", txtM_Q3S, txtM_Q3T, 2);
            AddAvgRow(grpM_Q, txtM_QAvg, 3);
            tabMidterm.Controls.Add(grpM_Q);

            StyleGroup(grpM_LEx, "Lab Exam (20%)", 320, 160, 300, 95);
            AddRowToGroup(grpM_LEx, "Lab Exam 1:", txtM_LE1S, txtM_LE1T, 0);
            AddRowToGroup(grpM_LEx, "Lab Exam 2:", txtM_LE2S, txtM_LE2T, 1);
            AddAvgRow(grpM_LEx, txtM_LExAvg, 2);
            tabMidterm.Controls.Add(grpM_LEx);

            StyleGroup(grpM_W, "Written Exam (40%)", 630, 140, 300, 70);
            AddRowToGroup(grpM_W, "Midterm Exam:", txtM_WS, txtM_WT, 0);
            AddAvgRow(grpM_W, txtM_WAvg, 1);
            tabMidterm.Controls.Add(grpM_W);

            tabMidterm.Controls.Add(MakeLabel("MIDTERM GRADE:", 10, 270, 120));
            StyleTxt(txtMidtermGrade, 140, 267, true);
            txtMidtermGrade.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            txtMidtermGrade.Size = new System.Drawing.Size(80, 24);
            tabMidterm.Controls.Add(txtMidtermGrade);

            // ════════════════════════════════════════
            //  FINALS TAB
            // ════════════════════════════════════════
            StyleGroup(grpF_CP, "Class Performance (5%)", 10, 10, 300, 220);
            AddRowToGroup(grpF_CP, "Assignment 1:", txtF_A1S,  txtF_A1T,  0);
            AddRowToGroup(grpF_CP, "Assignment 2:", txtF_A2S,  txtF_A2T,  1);
            AddRowToGroup(grpF_CP, "Seatwork 1:",   txtF_SW1S, txtF_SW1T, 2);
            AddRowToGroup(grpF_CP, "Seatwork 2:",   txtF_SW2S, txtF_SW2T, 3);
            AddRowToGroup(grpF_CP, "Recitation 1:", txtF_R1S,  txtF_R1T,  4);
            AddRowToGroup(grpF_CP, "Recitation 2:", txtF_R2S,  txtF_R2T,  5);
            AddAvgRow(grpF_CP, txtF_CPAvg, 6);
            tabFinals.Controls.Add(grpF_CP);

            StyleGroup(grpF_LE, "Laboratory Exercise (10%)", 320, 10, 300, 140);
            AddRowToGroup(grpF_LE, "Lab 1:", txtF_L1S, txtF_L1T, 0);
            AddRowToGroup(grpF_LE, "Lab 2:", txtF_L2S, txtF_L2T, 1);
            AddRowToGroup(grpF_LE, "Lab 3:", txtF_L3S, txtF_L3T, 2);
            AddRowToGroup(grpF_LE, "Lab 4:", txtF_L4S, txtF_L4T, 3);
            AddAvgRow(grpF_LE, txtF_LEAvg, 4);
            tabFinals.Controls.Add(grpF_LE);

            StyleGroup(grpF_Q, "Quizzes (20%)", 630, 10, 300, 120);
            AddRowToGroup(grpF_Q, "Quiz 1:", txtF_Q1S, txtF_Q1T, 0);
            AddRowToGroup(grpF_Q, "Quiz 2:", txtF_Q2S, txtF_Q2T, 1);
            AddRowToGroup(grpF_Q, "Quiz 3:", txtF_Q3S, txtF_Q3T, 2);
            AddAvgRow(grpF_Q, txtF_QAvg, 3);
            tabFinals.Controls.Add(grpF_Q);

            StyleGroup(grpF_Proj, "Final Project (25%)", 320, 160, 300, 95);
            AddRowToGroup(grpF_Proj, "Presentation:", txtF_PrS, txtF_PrT, 0);
            AddRowToGroup(grpF_Proj, "Manuscript:",   txtF_MS,  txtF_MT,  1);
            AddAvgRow(grpF_Proj, txtF_ProjAvg, 2);
            tabFinals.Controls.Add(grpF_Proj);

            StyleGroup(grpF_W, "Written Exam (40%)", 630, 140, 300, 70);
            AddRowToGroup(grpF_W, "Final Exam:", txtF_WS, txtF_WT, 0);
            AddAvgRow(grpF_W, txtF_WAvg, 1);
            tabFinals.Controls.Add(grpF_W);

            tabFinals.Controls.Add(MakeLabel("FINALS GRADE:", 10, 270, 120));
            StyleTxt(txtFinalsGrade, 140, 267, true);
            txtFinalsGrade.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            txtFinalsGrade.Size = new System.Drawing.Size(80, 24);
            tabFinals.Controls.Add(txtFinalsGrade);

            // ════════════════════════════════════════
            //  RESULTS TAB
            // ════════════════════════════════════════
            var lblFG = MakeLabel("FINAL GRADE:", 30, 40, 140);
            lblFG.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            tabResults.Controls.Add(lblFG);

            StyleTxt(txtFinalGrade, 180, 37, true);
            txtFinalGrade.Size      = new System.Drawing.Size(100, 30);
            txtFinalGrade.Font      = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            txtFinalGrade.BackColor = System.Drawing.Color.LightYellow;
            tabResults.Controls.Add(txtFinalGrade);

            var lblRem = MakeLabel("REMARKS:", 30, 90, 140);
            lblRem.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            tabResults.Controls.Add(lblRem);

            StyleTxt(txtRemarks, 180, 87, true);
            txtRemarks.Size      = new System.Drawing.Size(100, 30);
            txtRemarks.Font      = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            txtRemarks.BackColor = System.Drawing.Color.LightYellow;
            tabResults.Controls.Add(txtRemarks);

            // Grade breakdown labels
            int ry = 140;
            foreach (var pair in new[] {
                ("Prelim Grade:",   txtPrelimGrade),
                ("Midterm Grade:",  txtMidtermGrade),
                ("Finals Grade:",   txtFinalsGrade)
            })
            {
                var lbl = MakeLabel(pair.Item1, 30, ry + 3, 140);
                lbl.Font = new System.Drawing.Font("Segoe UI", 10f);
                tabResults.Controls.Add(lbl);

                var readBox = new System.Windows.Forms.TextBox();
                StyleTxt(readBox, 180, ry, true);
                readBox.Size = new System.Drawing.Size(80, 24);
                readBox.Font = new System.Drawing.Font("Segoe UI", 10f);
                // Sync value from main result box via Tag reference
                readBox.Tag  = pair.Item2;
                tabResults.Controls.Add(readBox);
                ry += 35;
            }

            // ════════════════════════════════════════
            //  BUTTONS  (bottom of form, outside tabs)
            // ════════════════════════════════════════
            void StyleBtn(System.Windows.Forms.Button btn, string text, int x, System.Drawing.Color color)
            {
                btn.Text      = text;
                btn.Location  = new System.Drawing.Point(x, 580);
                btn.Size      = new System.Drawing.Size(120, 36);
                btn.Font      = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
                btn.BackColor = color;
                btn.ForeColor = System.Drawing.Color.White;
                btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
            }
            StyleBtn(btnCompute, "Compute",  10,  System.Drawing.Color.SteelBlue);
            StyleBtn(btnClear,   "Clear",   140,  System.Drawing.Color.DarkOrange);
            StyleBtn(btnExit,    "Exit",    270,  System.Drawing.Color.Crimson);

            btnCompute.Click += new System.EventHandler(this.btnCompute_Click);
            btnClear.Click   += new System.EventHandler(this.btnClear_Click);
            btnExit.Click    += new System.EventHandler(this.btnExit_Click);

            // Sync Results tab grade displays when Compute fires
            btnCompute.Click += (s, ev) =>
            {
                foreach (System.Windows.Forms.Control ctrl in tabResults.Controls)
                {
                    if (ctrl is System.Windows.Forms.TextBox tb && tb.Tag is System.Windows.Forms.TextBox src)
                        tb.Text = src.Text;
                }
            };

            // ════════════════════════════════════════
            //  FORM
            // ════════════════════════════════════════
            this.tabControl1.ResumeLayout(false);
            this.ClientSize = new System.Drawing.Size(1000, 630);
            this.Controls.Add(this.tabControl1);
            this.Controls.Add(this.btnCompute);
            this.Controls.Add(this.btnClear);
            this.Controls.Add(this.btnExit);
            this.Name  = "Form1";
            this.Text  = "Grade Computation System — WinFormsApp2";
            this.Font  = new System.Drawing.Font("Segoe UI", 9f);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.ResumeLayout(false);
        }

        #endregion

        // ── Tab control ──
        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPrelim, tabMidterm, tabFinals, tabResults;

        // ── GroupBoxes ──
        private System.Windows.Forms.GroupBox grpP_CP, grpP_LE, grpP_Q, grpP_LEx, grpP_W;
        private System.Windows.Forms.GroupBox grpM_CP, grpM_LE, grpM_Q, grpM_LEx, grpM_W;
        private System.Windows.Forms.GroupBox grpF_CP, grpF_LE, grpF_Q, grpF_Proj, grpF_W;

        // ── Prelim TextBoxes ──
        private System.Windows.Forms.TextBox
            txtP_A1S, txtP_A1T, txtP_A2S, txtP_A2T,
            txtP_SW1S, txtP_SW1T, txtP_SW2S, txtP_SW2T,
            txtP_R1S, txtP_R1T, txtP_R2S, txtP_R2T, txtP_CPAvg,
            txtP_L1S, txtP_L1T, txtP_L2S, txtP_L2T,
            txtP_L3S, txtP_L3T, txtP_L4S, txtP_L4T, txtP_LEAvg,
            txtP_Q1S, txtP_Q1T, txtP_Q2S, txtP_Q2T, txtP_Q3S, txtP_Q3T, txtP_QAvg,
            txtP_LE1S, txtP_LE1T, txtP_LE2S, txtP_LE2T, txtP_LExAvg,
            txtP_WS, txtP_WT, txtP_WAvg, txtPrelimGrade;
        private System.Windows.Forms.Label lblPrelimGrade;

        // ── Midterm TextBoxes ──
        private System.Windows.Forms.TextBox
            txtM_A1S, txtM_A1T, txtM_A2S, txtM_A2T,
            txtM_SW1S, txtM_SW1T, txtM_SW2S, txtM_SW2T,
            txtM_R1S, txtM_R1T, txtM_R2S, txtM_R2T, txtM_CPAvg,
            txtM_L1S, txtM_L1T, txtM_L2S, txtM_L2T,
            txtM_L3S, txtM_L3T, txtM_L4S, txtM_L4T, txtM_LEAvg,
            txtM_Q1S, txtM_Q1T, txtM_Q2S, txtM_Q2T, txtM_Q3S, txtM_Q3T, txtM_QAvg,
            txtM_LE1S, txtM_LE1T, txtM_LE2S, txtM_LE2T, txtM_LExAvg,
            txtM_WS, txtM_WT, txtM_WAvg, txtMidtermGrade;
        private System.Windows.Forms.Label lblMidtermGrade;

        // ── Finals TextBoxes ──
        private System.Windows.Forms.TextBox
            txtF_A1S, txtF_A1T, txtF_A2S, txtF_A2T,
            txtF_SW1S, txtF_SW1T, txtF_SW2S, txtF_SW2T,
            txtF_R1S, txtF_R1T, txtF_R2S, txtF_R2T, txtF_CPAvg,
            txtF_L1S, txtF_L1T, txtF_L2S, txtF_L2T,
            txtF_L3S, txtF_L3T, txtF_L4S, txtF_L4T, txtF_LEAvg,
            txtF_Q1S, txtF_Q1T, txtF_Q2S, txtF_Q2T, txtF_Q3S, txtF_Q3T, txtF_QAvg,
            txtF_PrS, txtF_PrT, txtF_MS, txtF_MT, txtF_ProjAvg,
            txtF_WS, txtF_WT, txtF_WAvg, txtFinalsGrade;
        private System.Windows.Forms.Label lblFinalsGrade;

        // ── Final Grade & Buttons ──
        private System.Windows.Forms.TextBox txtFinalGrade, txtRemarks;
        private System.Windows.Forms.Button  btnCompute, btnClear, btnExit;
    }
}
