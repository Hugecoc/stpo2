using System.Windows.Forms;

namespace стпо2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.labelUrl = new System.Windows.Forms.Label();
            this.textBoxUrl = new System.Windows.Forms.TextBox();
            this.labelRegex = new System.Windows.Forms.Label();
            this.textBoxRegex = new System.Windows.Forms.TextBox();
            this.buttonSearch = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.buttonSaveTests = new System.Windows.Forms.Button();
            this.buttonRunTests = new System.Windows.Forms.Button();
            this.richTextBoxResult = new System.Windows.Forms.RichTextBox();
            this.flowLayoutPanelTests = new System.Windows.Forms.FlowLayoutPanel();
            this.dataGridViewTests = new System.Windows.Forms.DataGridView();
            this.openFileDialogTests = new System.Windows.Forms.OpenFileDialog();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTests)).BeginInit();
            this.SuspendLayout();
            // 
            // labelUrl
            // 
            this.labelUrl.AutoSize = true;
            this.labelUrl.Location = new System.Drawing.Point(12, 15);
            this.labelUrl.Name = "labelUrl";
            this.labelUrl.Size = new System.Drawing.Size(84, 13);
            this.labelUrl.TabIndex = 0;
            this.labelUrl.Text = "URL страницы:";
            // 
            // textBoxUrl
            // 
            this.textBoxUrl.Location = new System.Drawing.Point(15, 33);
            this.textBoxUrl.Name = "textBoxUrl";
            this.textBoxUrl.Size = new System.Drawing.Size(650, 20);
            this.textBoxUrl.TabIndex = 1;
            // 
            // labelRegex
            // 
            this.labelRegex.AutoSize = true;
            this.labelRegex.Location = new System.Drawing.Point(12, 70);
            this.labelRegex.Name = "labelRegex";
            this.labelRegex.Size = new System.Drawing.Size(130, 13);
            this.labelRegex.TabIndex = 2;
            this.labelRegex.Text = "Регулярное выражение:";
            // 
            // textBoxRegex
            // 
            this.textBoxRegex.Location = new System.Drawing.Point(15, 88);
            this.textBoxRegex.Name = "textBoxRegex";
            this.textBoxRegex.Size = new System.Drawing.Size(650, 20);
            this.textBoxRegex.TabIndex = 3;
            // 
            // buttonSearch
            // 
            this.buttonSearch.Location = new System.Drawing.Point(22, 124);
            this.buttonSearch.Name = "buttonSearch";
            this.buttonSearch.Size = new System.Drawing.Size(120, 30);
            this.buttonSearch.TabIndex = 4;
            this.buttonSearch.Text = "Поиск";
            this.buttonSearch.Click += new System.EventHandler(this.buttonSearch_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Location = new System.Drawing.Point(148, 124);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(167, 30);
            this.buttonSave.TabIndex = 5;
            this.buttonSave.Text = "Сохранить результат поиска";
            this.buttonSave.Click += new System.EventHandler(this.buttonSave_Click);
            // 
            // buttonSaveTests
            // 
            this.buttonSaveTests.Location = new System.Drawing.Point(491, 124);
            this.buttonSaveTests.Name = "buttonSaveTests";
            this.buttonSaveTests.Size = new System.Drawing.Size(165, 30);
            this.buttonSaveTests.TabIndex = 6;
            this.buttonSaveTests.Text = "Сохранить тест-кейс";
            this.buttonSaveTests.UseVisualStyleBackColor = true;
            this.buttonSaveTests.Click += new System.EventHandler(this.buttonSaveTests_Click);
            // 
            // buttonRunTests
            // 
            this.buttonRunTests.Location = new System.Drawing.Point(325, 124);
            this.buttonRunTests.Name = "buttonRunTests";
            this.buttonRunTests.Size = new System.Drawing.Size(160, 30);
            this.buttonRunTests.TabIndex = 7;
            this.buttonRunTests.Text = "Запуск тест-кейсов";
            this.buttonRunTests.Click += new System.EventHandler(this.buttonRunTests_Click);
            // 
            // richTextBoxResult
            // 
            this.richTextBoxResult.Location = new System.Drawing.Point(15, 170);
            this.richTextBoxResult.Name = "richTextBoxResult";
            this.richTextBoxResult.ReadOnly = true;
            this.richTextBoxResult.Size = new System.Drawing.Size(650, 180);
            this.richTextBoxResult.TabIndex = 8;
            this.richTextBoxResult.Text = "";
            this.richTextBoxResult.LinkClicked += new System.Windows.Forms.LinkClickedEventHandler(this.richTextBoxResult_LinkClicked);
            // 
            // flowLayoutPanelTests
            // 
            this.flowLayoutPanelTests.AutoScroll = true;
            this.flowLayoutPanelTests.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.flowLayoutPanelTests.Location = new System.Drawing.Point(680, 15);
            this.flowLayoutPanelTests.Name = "flowLayoutPanelTests";
            this.flowLayoutPanelTests.Size = new System.Drawing.Size(180, 335);
            this.flowLayoutPanelTests.TabIndex = 9;
            // 
            // dataGridViewTests
            // 
            this.dataGridViewTests.AllowUserToAddRows = false;
            this.dataGridViewTests.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4});
            this.dataGridViewTests.Location = new System.Drawing.Point(15, 360);
            this.dataGridViewTests.Name = "dataGridViewTests";
            this.dataGridViewTests.ReadOnly = true;
            this.dataGridViewTests.Size = new System.Drawing.Size(845, 180);
            this.dataGridViewTests.TabIndex = 10;
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "№";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Совпадение";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            this.dataGridViewTextBoxColumn2.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Контекст";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            this.dataGridViewTextBoxColumn3.ReadOnly = true;
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Номер строки";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            this.dataGridViewTextBoxColumn4.ReadOnly = true;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(880, 560);
            this.Controls.Add(this.labelUrl);
            this.Controls.Add(this.textBoxUrl);
            this.Controls.Add(this.labelRegex);
            this.Controls.Add(this.textBoxRegex);
            this.Controls.Add(this.buttonSearch);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.buttonSaveTests);
            this.Controls.Add(this.buttonRunTests);
            this.Controls.Add(this.richTextBoxResult);
            this.Controls.Add(this.flowLayoutPanelTests);
            this.Controls.Add(this.dataGridViewTests);
            this.Name = "Form1";
            this.Text = "Поиск данных на сайте";
            ((System.ComponentModel.ISupportInitialize)(this.dataGridViewTests)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label labelUrl;
        private TextBox textBoxUrl;
        private Label labelRegex;
        private TextBox textBoxRegex;
        private Button buttonSearch;
        private Button buttonSave;
        private System.Windows.Forms.Button buttonSaveTests;
        private Button buttonRunTests;
        private RichTextBox richTextBoxResult;
        private FlowLayoutPanel flowLayoutPanelTests;
        private DataGridView dataGridViewTests;
        private OpenFileDialog openFileDialogTests;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
    }
}