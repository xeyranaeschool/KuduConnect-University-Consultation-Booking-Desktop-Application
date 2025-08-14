using System;
using System.Drawing;
using System.Collections;
using System.ComponentModel;
using System.Windows.Forms;
using System.Data.OleDb;
using KuduConnect;

namespace System
{
    /// <summary>
    /// Summary description for InputBox.
    ///
    public class ConsualtationView : System.Windows.Forms.Form
    {
        private OleDbConnection connection;
        private string connectionString = ConnectionHelper.GetConnectionString();
        public student_Consultation studentConsultation = new student_Consultation();
        public lecturer_Consultation lecturerConsultation = new lecturer_Consultation();

        #region Windows Contols and Constructor
        /// <summary>
        /// Required designer variable.
        ///
        private System.ComponentModel.Container components = null;

        public ConsualtationView()
        {
            //
            // Required for Windows Form Designer support
            //
            InitializeComponent();
            connection = new OleDbConnection(connectionString);
        }

        #endregion

        #region Dispose

        /// <summary>
        /// Clean up any resources being used.
        ///
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #endregion

        #region Windows Form Designer generated code
        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        ///
        private void InitializeComponent()
        {
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.tableLayoutPanel2 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel9 = new System.Windows.Forms.TableLayoutPanel();
            this.label13 = new System.Windows.Forms.Label();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tableLayoutPanel8 = new System.Windows.Forms.TableLayoutPanel();
            this.label12 = new System.Windows.Forms.Label();
            this.lblVenue = new System.Windows.Forms.Label();
            this.tableLayoutPanel7 = new System.Windows.Forms.TableLayoutPanel();
            this.label9 = new System.Windows.Forms.Label();
            this.lblcourseCode = new System.Windows.Forms.Label();
            this.tableLayoutPanel6 = new System.Windows.Forms.TableLayoutPanel();
            this.label8 = new System.Windows.Forms.Label();
            this.lblDateAndTime = new System.Windows.Forms.Label();
            this.tableLayoutPanel4 = new System.Windows.Forms.TableLayoutPanel();
            this.label2 = new System.Windows.Forms.Label();
            this.lblModule = new System.Windows.Forms.Label();
            this.tableLayoutPanel3 = new System.Windows.Forms.TableLayoutPanel();
            this.lblLectOrStud = new System.Windows.Forms.Label();
            this.lblLectureOrStudent = new System.Windows.Forms.Label();
            this.tableLayoutPanel5 = new System.Windows.Forms.TableLayoutPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.lblType = new System.Windows.Forms.Label();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.groupBox1.SuspendLayout();
            this.tableLayoutPanel2.SuspendLayout();
            this.tableLayoutPanel9.SuspendLayout();
            this.tableLayoutPanel8.SuspendLayout();
            this.tableLayoutPanel7.SuspendLayout();
            this.tableLayoutPanel6.SuspendLayout();
            this.tableLayoutPanel4.SuspendLayout();
            this.tableLayoutPanel3.SuspendLayout();
            this.tableLayoutPanel5.SuspendLayout();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.tableLayoutPanel2);
            this.groupBox1.Controls.Add(this.tableLayoutPanel1);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.groupBox1.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(800, 400);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Consultation #1";
            // 
            // tableLayoutPanel2
            // 
            this.tableLayoutPanel2.ColumnCount = 2;
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel9, 0, 3);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel8, 1, 2);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel7, 1, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel6, 1, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel4, 0, 1);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel3, 0, 0);
            this.tableLayoutPanel2.Controls.Add(this.tableLayoutPanel5, 0, 2);
            this.tableLayoutPanel2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel2.Location = new System.Drawing.Point(3, 26);
            this.tableLayoutPanel2.Name = "tableLayoutPanel2";
            this.tableLayoutPanel2.RowCount = 4;
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel2.Size = new System.Drawing.Size(794, 332);
            this.tableLayoutPanel2.TabIndex = 15;
            // 
            // tableLayoutPanel9
            // 
            this.tableLayoutPanel9.ColumnCount = 1;
            this.tableLayoutPanel9.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.Controls.Add(this.label13, 0, 0);
            this.tableLayoutPanel9.Controls.Add(this.lblStatus, 0, 1);
            this.tableLayoutPanel9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel9.Location = new System.Drawing.Point(3, 252);
            this.tableLayoutPanel9.Name = "tableLayoutPanel9";
            this.tableLayoutPanel9.RowCount = 2;
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel9.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel9.TabIndex = 18;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label13.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F);
            this.label13.Location = new System.Drawing.Point(3, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(385, 38);
            this.label13.TabIndex = 3;
            this.label13.Text = "STATUS";
            // 
            // lblStatus
            // 
            this.lblStatus.AutoSize = true;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(3, 38);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(385, 39);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "Pending";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel8
            // 
            this.tableLayoutPanel8.ColumnCount = 1;
            this.tableLayoutPanel8.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.Controls.Add(this.label12, 0, 0);
            this.tableLayoutPanel8.Controls.Add(this.lblVenue, 0, 1);
            this.tableLayoutPanel8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel8.Location = new System.Drawing.Point(400, 169);
            this.tableLayoutPanel8.Name = "tableLayoutPanel8";
            this.tableLayoutPanel8.RowCount = 2;
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel8.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel8.TabIndex = 17;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label12.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F);
            this.label12.Location = new System.Drawing.Point(3, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(385, 38);
            this.label12.TabIndex = 11;
            this.label12.Text = "VENUE";
            // 
            // lblVenue
            // 
            this.lblVenue.AutoSize = true;
            this.lblVenue.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblVenue.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblVenue.Location = new System.Drawing.Point(3, 38);
            this.lblVenue.Name = "lblVenue";
            this.lblVenue.Size = new System.Drawing.Size(385, 39);
            this.lblVenue.TabIndex = 12;
            this.lblVenue.Text = "FNB 47";
            this.lblVenue.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel7
            // 
            this.tableLayoutPanel7.ColumnCount = 1;
            this.tableLayoutPanel7.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Controls.Add(this.label9, 0, 0);
            this.tableLayoutPanel7.Controls.Add(this.lblcourseCode, 0, 1);
            this.tableLayoutPanel7.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel7.Location = new System.Drawing.Point(400, 86);
            this.tableLayoutPanel7.Name = "tableLayoutPanel7";
            this.tableLayoutPanel7.RowCount = 2;
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel7.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel7.TabIndex = 17;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label9.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F);
            this.label9.Location = new System.Drawing.Point(3, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(385, 38);
            this.label9.TabIndex = 9;
            this.label9.Text = "COURSE CODE";
            // 
            // lblcourseCode
            // 
            this.lblcourseCode.AutoSize = true;
            this.lblcourseCode.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblcourseCode.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblcourseCode.Location = new System.Drawing.Point(3, 38);
            this.lblcourseCode.Name = "lblcourseCode";
            this.lblcourseCode.Size = new System.Drawing.Size(385, 39);
            this.lblcourseCode.TabIndex = 10;
            this.lblcourseCode.Text = "INFO2001";
            this.lblcourseCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel6
            // 
            this.tableLayoutPanel6.ColumnCount = 1;
            this.tableLayoutPanel6.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Controls.Add(this.label8, 0, 0);
            this.tableLayoutPanel6.Controls.Add(this.lblDateAndTime, 0, 1);
            this.tableLayoutPanel6.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel6.Location = new System.Drawing.Point(400, 3);
            this.tableLayoutPanel6.Name = "tableLayoutPanel6";
            this.tableLayoutPanel6.RowCount = 2;
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel6.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel6.TabIndex = 17;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label8.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F);
            this.label8.Location = new System.Drawing.Point(3, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(385, 38);
            this.label8.TabIndex = 8;
            this.label8.Text = "DATE AND TIMESLOT";
            // 
            // lblDateAndTime
            // 
            this.lblDateAndTime.AutoSize = true;
            this.lblDateAndTime.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblDateAndTime.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblDateAndTime.Location = new System.Drawing.Point(3, 38);
            this.lblDateAndTime.Name = "lblDateAndTime";
            this.lblDateAndTime.Size = new System.Drawing.Size(385, 39);
            this.lblDateAndTime.TabIndex = 7;
            this.lblDateAndTime.Text = "01 November 2023; 08h00 - 09h00";
            this.lblDateAndTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel4
            // 
            this.tableLayoutPanel4.ColumnCount = 1;
            this.tableLayoutPanel4.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Controls.Add(this.label2, 0, 0);
            this.tableLayoutPanel4.Controls.Add(this.lblModule, 0, 1);
            this.tableLayoutPanel4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel4.Location = new System.Drawing.Point(3, 86);
            this.tableLayoutPanel4.Name = "tableLayoutPanel4";
            this.tableLayoutPanel4.RowCount = 2;
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel4.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel4.TabIndex = 17;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label2.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F);
            this.label2.Location = new System.Drawing.Point(3, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(385, 38);
            this.label2.TabIndex = 2;
            this.label2.Text = "MODULE";
            // 
            // lblModule
            // 
            this.lblModule.AutoSize = true;
            this.lblModule.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblModule.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblModule.Location = new System.Drawing.Point(3, 38);
            this.lblModule.Name = "lblModule";
            this.lblModule.Size = new System.Drawing.Size(385, 39);
            this.lblModule.TabIndex = 5;
            this.lblModule.Text = "Information Systems";
            this.lblModule.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel3
            // 
            this.tableLayoutPanel3.ColumnCount = 1;
            this.tableLayoutPanel3.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Controls.Add(this.lblLectOrStud, 0, 0);
            this.tableLayoutPanel3.Controls.Add(this.lblLectureOrStudent, 0, 1);
            this.tableLayoutPanel3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel3.Location = new System.Drawing.Point(3, 3);
            this.tableLayoutPanel3.Name = "tableLayoutPanel3";
            this.tableLayoutPanel3.RowCount = 2;
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel3.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel3.TabIndex = 16;
            // 
            // lblLectOrStud
            // 
            this.lblLectOrStud.AutoSize = true;
            this.lblLectOrStud.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLectOrStud.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLectOrStud.Location = new System.Drawing.Point(3, 0);
            this.lblLectOrStud.Name = "lblLectOrStud";
            this.lblLectOrStud.Size = new System.Drawing.Size(385, 38);
            this.lblLectOrStud.TabIndex = 0;
            this.lblLectOrStud.Text = "LECTURER";
            // 
            // lblLectureOrStudent
            // 
            this.lblLectureOrStudent.AutoSize = true;
            this.lblLectureOrStudent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblLectureOrStudent.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblLectureOrStudent.Location = new System.Drawing.Point(3, 38);
            this.lblLectureOrStudent.Name = "lblLectureOrStudent";
            this.lblLectureOrStudent.Size = new System.Drawing.Size(385, 39);
            this.lblLectureOrStudent.TabIndex = 4;
            this.lblLectureOrStudent.Text = "Katleho Matela";
            this.lblLectureOrStudent.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel5
            // 
            this.tableLayoutPanel5.ColumnCount = 1;
            this.tableLayoutPanel5.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Controls.Add(this.label3, 0, 0);
            this.tableLayoutPanel5.Controls.Add(this.lblType, 0, 1);
            this.tableLayoutPanel5.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayoutPanel5.Location = new System.Drawing.Point(3, 169);
            this.tableLayoutPanel5.Name = "tableLayoutPanel5";
            this.tableLayoutPanel5.RowCount = 2;
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.tableLayoutPanel5.Size = new System.Drawing.Size(391, 77);
            this.tableLayoutPanel5.TabIndex = 17;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label3.Font = new System.Drawing.Font("Tw Cen MT Condensed", 15F);
            this.label3.Location = new System.Drawing.Point(3, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(385, 38);
            this.label3.TabIndex = 3;
            this.label3.Text = "TYPE";
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblType.Font = new System.Drawing.Font("Tw Cen MT", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblType.Location = new System.Drawing.Point(3, 38);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(385, 39);
            this.lblType.TabIndex = 6;
            this.lblType.Text = "INDIVIDUAL";
            this.lblType.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 3;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tableLayoutPanel1.Controls.Add(this.button2, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.button1, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.button3, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.tableLayoutPanel1.Font = new System.Drawing.Font("Tw Cen MT Condensed", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tableLayoutPanel1.Location = new System.Drawing.Point(3, 358);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(794, 39);
            this.tableLayoutPanel1.TabIndex = 14;
            // 
            // button2
            // 
            this.button2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button2.Location = new System.Drawing.Point(3, 3);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(258, 33);
            this.button2.TabIndex = 13;
            this.button2.Text = "OKAY";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // button1
            // 
            this.button1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button1.Location = new System.Drawing.Point(531, 3);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(260, 33);
            this.button1.TabIndex = 1;
            this.button1.Text = "CANCEL CONSULTATION";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // button3
            // 
            this.button3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.button3.Location = new System.Drawing.Point(267, 3);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(258, 33);
            this.button3.TabIndex = 14;
            this.button3.Text = "MARK AS COMPLETED";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // ConsualtationView
            // 
            this.AutoScaleBaseSize = new System.Drawing.Size(5, 13);
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(800, 400);
            this.Controls.Add(this.groupBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ConsualtationView";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Consultation View";
            this.Load += new System.EventHandler(this.InputBox_Load);
            this.groupBox1.ResumeLayout(false);
            this.tableLayoutPanel2.ResumeLayout(false);
            this.tableLayoutPanel9.ResumeLayout(false);
            this.tableLayoutPanel9.PerformLayout();
            this.tableLayoutPanel8.ResumeLayout(false);
            this.tableLayoutPanel8.PerformLayout();
            this.tableLayoutPanel7.ResumeLayout(false);
            this.tableLayoutPanel7.PerformLayout();
            this.tableLayoutPanel6.ResumeLayout(false);
            this.tableLayoutPanel6.PerformLayout();
            this.tableLayoutPanel4.ResumeLayout(false);
            this.tableLayoutPanel4.PerformLayout();
            this.tableLayoutPanel3.ResumeLayout(false);
            this.tableLayoutPanel3.PerformLayout();
            this.tableLayoutPanel5.ResumeLayout(false);
            this.tableLayoutPanel5.PerformLayout();
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }
        #endregion

        #region Private Variables
        string formCaption = string.Empty;
        string formPrompt = string.Empty;
        string inputResponse = string.Empty;
        private GroupBox groupBox1;
        private Button button2;
        private Label lblVenue;
        private Label label12;
        private Label lblcourseCode;
        private Label label9;
        private Label label8;
        private Label lblDateAndTime;
        private Label lblType;
        private Label lblModule;
        private Label lblLectureOrStudent;
        private Label label3;
        private Label label2;
        private Button button1;
        private Label lblLectOrStud;
        private TableLayoutPanel tableLayoutPanel1;
        private TableLayoutPanel tableLayoutPanel2;
        private TableLayoutPanel tableLayoutPanel8;
        private TableLayoutPanel tableLayoutPanel7;
        private TableLayoutPanel tableLayoutPanel6;
        private TableLayoutPanel tableLayoutPanel5;
        private TableLayoutPanel tableLayoutPanel4;
        private TableLayoutPanel tableLayoutPanel3;
        private TableLayoutPanel tableLayoutPanel9;
        private Label label13;
        private Label lblStatus;
        private Button button3;
        string defaultValue = string.Empty;
        #endregion

        #region Public Properties
        public string FormCaption
        {
            get { return formCaption; }
            set { formCaption = value; }
        } // property FormCaption
        public string FormPrompt
        {
            get { return formPrompt; }
            set { formPrompt = value; }
        } // property FormPrompt
        public string InputResponse
        {
            get { return inputResponse; }
            set { inputResponse = value; }
        } // property InputResponse
        public string DefaultValue
        {
            get { return defaultValue; }
            set { defaultValue = value; }
        } // property DefaultValue

        #endregion

        #region Form and Control Events
        private void InputBox_Load(object sender, System.EventArgs e)
        {
            /*
            this.txtInput.Text = defaultValue;
            this.lblPrompt.Text = formPrompt;
            this.Text = formCaption;
            this.txtInput.SelectionStart = 0;
            this.txtInput.SelectionLength = this.txtInput.Text.Length;
            this.txtInput.Focus();
            */
        }
        #endregion

        public string GroupBoxHeaderText
        {
            get { return groupBox1.Text; }
            set { groupBox1.Text = value; }
        }
        public class student_Consultation
        {
            public int ConsultationId { get; set; }
            public string lecturer { get; set; }
            public DateTime Date { get; set; }
            public string TimeSlot { get; set; }
            public string CourseCode { get; set; }
            public string Type { get; set; }
            public string Venue { get; set; }
            public string Status { get; set; }
        }
        public class lecturer_Consultation
        {
            public int ConsultationId { get; set; }
            public string Student { get; set; }
            public DateTime Date { get; set; }
            public string TimeSlot { get; set; }
            public string CourseCode { get; set; }
            public string Type { get; set; }
            public string Venue { get; set; }
            public string Status { get; set; }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }
        private string GetLecturerFullName(string lecturerNumber)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch lecturer information from LECTURER table
                    string lecturerQuery = "SELECT Lect_Fname, Lect_Lname FROM LECTURER WHERE Lect_No = @lecturerNumber";
                    OleDbCommand lecturerCommand = new OleDbCommand(lecturerQuery, connection);
                    lecturerCommand.Parameters.AddWithValue("@lecturerNumber", lecturerNumber);
                    OleDbDataReader lecturerReader = lecturerCommand.ExecuteReader();

                    if (lecturerReader.Read())
                    {
                        string lecturerFname = lecturerReader["Lect_Fname"].ToString();
                        string lecturerLname = lecturerReader["Lect_Lname"].ToString();

                        // Concatenate full name with lecturer number in brackets
                        string fullName = $"{lecturerFname} {lecturerLname} ({lecturerNumber})";

                        return fullName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving lecturer information: " + ex.Message);
            }

            return null; // Return null if an error occurs or if lecturer is not found
        }
        private string GetStudentFullName(string studentNumber)
        {
            try
            {
                using (OleDbConnection connection = new OleDbConnection(connectionString))
                {
                    connection.Open();

                    // Query to fetch lecturer information from LECTURER table
                    string studentQuery = "SELECT Student_Fname, Student_Lname FROM STUDENT WHERE Student_No = @studentNumber";
                    OleDbCommand studentCommand = new OleDbCommand(studentQuery, connection);
                    studentCommand.Parameters.AddWithValue("@studentNumber", studentNumber);
                    OleDbDataReader lecturerReader = studentCommand.ExecuteReader();
                    if (lecturerReader.Read())
                    {
                        string studentFname = lecturerReader["Student_Fname"].ToString();
                        string studentLname = lecturerReader["Student_Lname"].ToString();

                        // Concatenate full name with lecturer number in brackets
                        string fullName = $"{studentFname} {studentLname} ({studentNumber})";

                        return fullName;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error retrieving lecturer information: " + ex.Message);
            }

            return null; // Return null if an error occurs or if lecturer is not found
        }
        public void SetConsultationDetails(Lecturer_Consultations.Consultation consultation)
        {
            lblLectOrStud.Text = "STUDENT";
            lblLectureOrStudent.Text = GetStudentFullName(consultation.Student);
            lblDateAndTime.Text = string.Concat(consultation.Date.ToString("dd - MMMM - yyyy"), "; ", consultation.TimeSlot);
            lblcourseCode.Text = consultation.CourseCode;
            lblType.Text = consultation.Type;
            lblVenue.Text = consultation.Venue;
            lblStatus.Text = consultation.Status;
        }
        public void SetConsultationDetails(Student_Consultations.Consultation consultation)
        {
            lblLectOrStud.Text = "LECTURER";
            lblLectureOrStudent.Text = GetLecturerFullName(consultation.Lecturer);
            lblDateAndTime.Text = string.Concat(consultation.Date.ToString("dd - MMMM - yyyy"), "; ", consultation.TimeSlot);
            lblcourseCode.Text = consultation.CourseCode;
            lblType.Text = consultation.Type;
            lblVenue.Text = consultation.Venue;
            lblStatus.Text = consultation.Status;
        }
        public void MarkConsultationAsCompleted(Lecturer_Consultations.Consultation consultationn)
        {
            string connectionString = ConnectionHelper.GetConnectionString();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Define the SQL update query to set the status to "Completed"
                    string updateQuery = "UPDATE CONSULTATION SET Status = 'Completed' WHERE ConsultationId = @ConsultationId";

                    using (OleDbCommand command = new OleDbCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ConsultationId", consultationn.ConsultationId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Consultation marked as completed.");
                        }
                        else
                        {
                            Console.WriteLine("Consultation not found or status update failed.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error updating consultation status: " + ex.Message);
                }
            }
        }
        public void MarkConsultationAsCompleted(Student_Consultations.Consultation consultationn)
        { 
            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    // Define the SQL update query to set the status to "Completed"
                    string updateQuery = "UPDATE CONSULTATION SET Status = 'Completed' WHERE ConsultationId = @ConsultationId";

                    using (OleDbCommand command = new OleDbCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ConsultationId", consultationn.ConsultationId);

                        int rowsAffected = command.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Consultation marked as completed.");
                        }
                        else
                        {
                            Console.WriteLine("Consultation not found or status update failed.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error updating consultation status: " + ex.Message);
                }
            }
        }
        public void CancelConsultationAndReinsertTimeslot(Student_Consultations.Consultation consultation)
        {
            string connectionString = ConnectionHelper.GetConnectionString();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (OleDbTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Reinsert the taken timeslot into the TIMESLOT table
                            string reinsertTimeslotQuery = "INSERT INTO TIMESLOT (Lecturer_No, Course_Code, TimeSlot_Date, TimeSlot_Time) VALUES (@Lecturer_No, @Course_Code, @TimeSlot_Date, @TimeSlot_Time)";

                            using (OleDbCommand reinsertTimeslotCommand = new OleDbCommand(reinsertTimeslotQuery, connection, transaction))
                            {
                                reinsertTimeslotCommand.Parameters.AddWithValue("@Lecturer_No", consultation.Lecturer);
                                reinsertTimeslotCommand.Parameters.AddWithValue("@Course_Code", consultation.CourseCode);
                                reinsertTimeslotCommand.Parameters.AddWithValue("@TimeSlot_Date", consultation.Date);
                                reinsertTimeslotCommand.Parameters.AddWithValue("@TimeSlot_Time", consultation.TimeSlot);

                                reinsertTimeslotCommand.ExecuteNonQuery();
                            }
                            // Step 2: Delete the consultation
                            string deleteConsultationQuery = "DELETE FROM CONSULTATION WHERE ConsultationId = @ConsultationId";

                            using (OleDbCommand deleteConsultationCommand = new OleDbCommand(deleteConsultationQuery, connection, transaction))
                            {
                                deleteConsultationCommand.Parameters.AddWithValue("@ConsultationId", consultation.ConsultationId);

                                deleteConsultationCommand.ExecuteNonQuery();
                            }

                            // Commit the transaction if everything was successful
                            transaction.Commit();
                            Console.WriteLine("Consultation canceled and timeslot reinserted.");
                            MessageBox.Show("THE CONSULATION HAS BEEN CANCELED", "SUCCESS");
                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            // Rollback the transaction in case of an error
                            transaction.Rollback();
                            Console.WriteLine("Error canceling consultation: " + ex.Message);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error connecting to the database: " + ex.Message);
                }
            }
        }
        public void CancelConsultationAndReinsertTimeslot(Lecturer_Consultations.Consultation consultation)
        {
            string connectionString = ConnectionHelper.GetConnectionString();

            using (OleDbConnection connection = new OleDbConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    using (OleDbTransaction transaction = connection.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Reinsert the taken timeslot into the TIMESLOT table
                            string reinsertTimeslotQuery = "INSERT INTO TIMESLOT (Lecturer_No, Course_Code, TimeSlot_Date, TimeSlot_Time) VALUES (@Lecturer_No, @Course_Code, @TimeSlot_Date, @TimeSlot_Time)";

                            using (OleDbCommand reinsertTimeslotCommand = new OleDbCommand(reinsertTimeslotQuery, connection, transaction))
                            {
                                reinsertTimeslotCommand.Parameters.AddWithValue("@Lecturer_No", consultation.Student);
                                reinsertTimeslotCommand.Parameters.AddWithValue("@Course_Code", consultation.CourseCode);
                                reinsertTimeslotCommand.Parameters.AddWithValue("@TimeSlot_Date", consultation.Date);
                                reinsertTimeslotCommand.Parameters.AddWithValue("@TimeSlot_Time", consultation.TimeSlot);

                                reinsertTimeslotCommand.ExecuteNonQuery();
                            }

                            // Step 2: Delete the consultation
                            string deleteConsultationQuery = "DELETE FROM CONSULTATION WHERE ConsultationId = @ConsultationId";

                            using (OleDbCommand deleteConsultationCommand = new OleDbCommand(deleteConsultationQuery, connection, transaction))
                            {
                                deleteConsultationCommand.Parameters.AddWithValue("@ConsultationId", consultation.ConsultationId);

                                deleteConsultationCommand.ExecuteNonQuery();
                            }
                            // Commit the transaction if everything was successful
                            transaction.Commit();
                            Console.WriteLine("Consultation canceled and timeslot reinserted.");
                            MessageBox.Show("THE CONSULATION HAS BEEN CANCELED", "SUCCESS");
                            this.Close();
                        }
                        catch (Exception ex)
                        {
                            // Rollback the transaction in case of an error
                            transaction.Rollback();
                            Console.WriteLine("Error canceling consultation: " + ex.Message);
                        }
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error connecting to the database: " + ex.Message);
                }
            }
        }
        private void button3_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you mark this consultation as 'completed'?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
                //MarkConsultationAsCompleted(consultationn);
            }
            else if (result == DialogResult.Cancel)
            {
            }
        }
        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to cancel this booking?", "CONFIRMATION", MessageBoxButtons.OKCancel, MessageBoxIcon.Information);

            if (result == DialogResult.OK)
            {
            }
            else if (result == DialogResult.Cancel)
            {
            }
        }
    }
}
