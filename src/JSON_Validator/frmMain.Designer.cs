namespace JSON_Validator
{
    partial class frmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtJson = new TextBox();
            label1 = new Label();
            btnValidate = new Button();
            txtMsg = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // txtJson
            // 
            txtJson.BorderStyle = BorderStyle.FixedSingle;
            txtJson.Location = new Point(12, 62);
            txtJson.Multiline = true;
            txtJson.Name = "txtJson";
            txtJson.ScrollBars = ScrollBars.Both;
            txtJson.Size = new Size(1558, 532);
            txtJson.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Calibri", 20F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(167, 41);
            label1.TabIndex = 1;
            label1.Text = "Json String";
            // 
            // btnValidate
            // 
            btnValidate.Font = new Font("Calibri", 16F);
            btnValidate.Location = new Point(1438, 9);
            btnValidate.Name = "btnValidate";
            btnValidate.Size = new Size(132, 44);
            btnValidate.TabIndex = 2;
            btnValidate.Text = "Validate";
            btnValidate.UseVisualStyleBackColor = true;
            btnValidate.Click += btnValidate_Click;
            // 
            // txtMsg
            // 
            txtMsg.BorderStyle = BorderStyle.FixedSingle;
            txtMsg.ForeColor = Color.Blue;
            txtMsg.Location = new Point(12, 644);
            txtMsg.Multiline = true;
            txtMsg.Name = "txtMsg";
            txtMsg.ReadOnly = true;
            txtMsg.ScrollBars = ScrollBars.Both;
            txtMsg.Size = new Size(1558, 197);
            txtMsg.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Calibri", 16F);
            label2.Location = new Point(12, 608);
            label2.Name = "label2";
            label2.Size = new Size(172, 33);
            label2.TabIndex = 1;
            label2.Text = "Error Message";
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(10F, 24F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1582, 853);
            Controls.Add(btnValidate);
            Controls.Add(label2);
            Controls.Add(txtMsg);
            Controls.Add(label1);
            Controls.Add(txtJson);
            Font = new Font("Calibri", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            FormBorderStyle = FormBorderStyle.FixedToolWindow;
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JSON Validation and Formatting Tool";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtJson;
        private Label label1;
        private Button btnValidate;
        private TextBox txtMsg;
        private Label label2;
    }
}
