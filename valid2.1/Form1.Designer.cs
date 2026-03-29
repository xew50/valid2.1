namespace Validator2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtFio;
        private System.Windows.Forms.Button btnApi;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.Button btnWord;
        private System.Windows.Forms.Label lblResult;
        private System.Windows.Forms.Label lblAuthor;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.txtFio = new System.Windows.Forms.TextBox();
            this.btnApi = new System.Windows.Forms.Button();
            this.btnValidate = new System.Windows.Forms.Button();
            this.btnWord = new System.Windows.Forms.Button();
            this.lblResult = new System.Windows.Forms.Label();
            this.lblAuthor = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 20);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(91, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Введите ФИО";
            // 
            // txtфио
            // 
            this.txtFio.Location = new System.Drawing.Point(27, 48);
            this.txtFio.Name = "txtFio";
            this.txtFio.Size = new System.Drawing.Size(335, 22);
            this.txtFio.TabIndex = 1;
            // 
            // кнопкаApi
            // 
            this.btnApi.Location = new System.Drawing.Point(27, 89);
            this.btnApi.Name = "btnApi";
            this.btnApi.Size = new System.Drawing.Size(150, 35);
            this.btnApi.TabIndex = 2;
            this.btnApi.Text = "Получить из API";
            this.btnApi.UseVisualStyleBackColor = true;
            this.btnApi.Click += new System.EventHandler(this.btnApi_Click);
            // 
            // btnValidate
            // 
            this.btnValidate.Location = new System.Drawing.Point(212, 89);
            this.btnValidate.Name = "btnValidate";
            this.btnValidate.Size = new System.Drawing.Size(150, 35);
            this.btnValidate.TabIndex = 3;
            this.btnValidate.Text = "Проверить";
            this.btnValidate.UseVisualStyleBackColor = true;
            this.btnValidate.Click += new System.EventHandler(this.btnValidate_Click);
            // 
            // btnWord
            // 
            this.btnWord.Location = new System.Drawing.Point(27, 136);
            this.btnWord.Name = "btnWord";
            this.btnWord.Size = new System.Drawing.Size(335, 35);
            this.btnWord.TabIndex = 4;
            this.btnWord.Text = "Сформировать отчет Word";
            this.btnWord.UseVisualStyleBackColor = true;
            this.btnWord.Click += new System.EventHandler(this.btnWord_Click);
            // 
            // lblResult
            // 
            this.lblResult.AutoSize = true;
            this.lblResult.Location = new System.Drawing.Point(24, 186);
            this.lblResult.Name = "lblResult";
            this.lblResult.Size = new System.Drawing.Size(0, 16);
            this.lblResult.TabIndex = 5;
            // 
            // lblAuthor
            // 
            this.lblAuthor.AutoSize = true;
            this.lblAuthor.Location = new System.Drawing.Point(24, 225);
            this.lblAuthor.Name = "lblAuthor";
            this.lblAuthor.Size = new System.Drawing.Size(0, 16);
            this.lblAuthor.TabIndex = 6;
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(400, 280);
            this.Controls.Add(this.lblAuthor);
            this.Controls.Add(this.lblResult);
            this.Controls.Add(this.btnWord);
            this.Controls.Add(this.btnValidate);
            this.Controls.Add(this.btnApi);
            this.Controls.Add(this.txtFio);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Валидатор ФИО";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}