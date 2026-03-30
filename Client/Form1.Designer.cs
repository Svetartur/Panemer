namespace Client
{
    partial class Form1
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
            btnCon = new Button();
            lblConnect = new Label();
            btnSee = new Button();
            txtWrite = new TextBox();
            txtRead = new TextBox();
            btnChange = new Button();
            SuspendLayout();
            // 
            // btnCon
            // 
            btnCon.Location = new Point(10, 121);
            btnCon.Margin = new Padding(3, 2, 3, 2);
            btnCon.Name = "btnCon";
            btnCon.Size = new Size(164, 208);
            btnCon.TabIndex = 0;
            btnCon.Text = "Connect";
            btnCon.UseVisualStyleBackColor = true;
            btnCon.Click += btnCon_Click;
            // 
            // lblConnect
            // 
            lblConnect.AutoSize = true;
            lblConnect.Location = new Point(49, 52);
            lblConnect.Name = "lblConnect";
            lblConnect.Size = new Size(79, 15);
            lblConnect.TabIndex = 1;
            lblConnect.Text = "Disconnected";
            // 
            // btnSee
            // 
            btnSee.Location = new Point(242, 52);
            btnSee.Margin = new Padding(3, 2, 3, 2);
            btnSee.Name = "btnSee";
            btnSee.Size = new Size(188, 130);
            btnSee.TabIndex = 2;
            btnSee.Text = "Посмотреть";
            btnSee.UseVisualStyleBackColor = true;
            btnSee.Click += btnSee_Click;
            // 
            // txtWrite
            // 
            txtWrite.Location = new Point(242, 17);
            txtWrite.Margin = new Padding(3, 2, 3, 2);
            txtWrite.Name = "txtWrite";
            txtWrite.Size = new Size(189, 23);
            txtWrite.TabIndex = 3;
            // 
            // txtRead
            // 
            txtRead.Location = new Point(477, 15);
            txtRead.Margin = new Padding(3, 2, 3, 2);
            txtRead.Multiline = true;
            txtRead.Name = "txtRead";
            txtRead.Size = new Size(193, 312);
            txtRead.TabIndex = 4;
            // 
            // btnChange
            // 
            btnChange.Location = new Point(242, 196);
            btnChange.Margin = new Padding(3, 2, 3, 2);
            btnChange.Name = "btnChange";
            btnChange.Size = new Size(188, 133);
            btnChange.TabIndex = 5;
            btnChange.Text = "Изменить";
            btnChange.UseVisualStyleBackColor = true;
            btnChange.Click += btnChange_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(700, 338);
            Controls.Add(btnChange);
            Controls.Add(txtRead);
            Controls.Add(txtWrite);
            Controls.Add(btnSee);
            Controls.Add(lblConnect);
            Controls.Add(btnCon);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCon;
        private Label lblConnect;
        private Button btnSee;
        private TextBox txtWrite;
        private TextBox txtRead;
        private Button btnChange;
    }
}
