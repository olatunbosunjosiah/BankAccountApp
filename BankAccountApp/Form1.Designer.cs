namespace BankAccountApp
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
            Owner = new Label();
            label4 = new Label();
            OwnerTxt = new TextBox();
            AmountNum = new NumericUpDown();
            BankAccountsGrid = new DataGridView();
            DepositBtn = new Button();
            WithdrawBtn = new Button();
            CreateAccountBtn = new Button();
            label1 = new Label();
            InterestRateNum = new NumericUpDown();
            ((System.ComponentModel.ISupportInitialize)AmountNum).BeginInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).BeginInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).BeginInit();
            SuspendLayout();
            // 
            // Owner
            // 
            Owner.AutoSize = true;
            Owner.Location = new Point(85, 64);
            Owner.Margin = new Padding(6, 0, 6, 0);
            Owner.Name = "Owner";
            Owner.Size = new Size(105, 38);
            Owner.TabIndex = 0;
            Owner.Text = "Owner:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(85, 434);
            label4.Margin = new Padding(6, 0, 6, 0);
            label4.Name = "label4";
            label4.Size = new Size(122, 38);
            label4.TabIndex = 3;
            label4.Text = "Amount:";
            label4.Click += label4_Click;
            // 
            // OwnerTxt
            // 
            OwnerTxt.Location = new Point(199, 59);
            OwnerTxt.Name = "OwnerTxt";
            OwnerTxt.Size = new Size(381, 43);
            OwnerTxt.TabIndex = 4;
            OwnerTxt.TextChanged += textBox1_TextChanged;
            // 
            // AmountNum
            // 
            AmountNum.Location = new Point(216, 429);
            AmountNum.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            AmountNum.Minimum = new decimal(new int[] { 9999999, 0, 0, int.MinValue });
            AmountNum.Name = "AmountNum";
            AmountNum.Size = new Size(364, 43);
            AmountNum.TabIndex = 5;
            // 
            // BankAccountsGrid
            // 
            BankAccountsGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            BankAccountsGrid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            BankAccountsGrid.Location = new Point(628, 64);
            BankAccountsGrid.Name = "BankAccountsGrid";
            BankAccountsGrid.RowHeadersWidth = 51;
            BankAccountsGrid.Size = new Size(665, 335);
            BankAccountsGrid.TabIndex = 6;
            // 
            // DepositBtn
            // 
            DepositBtn.Location = new Point(628, 424);
            DepositBtn.Name = "DepositBtn";
            DepositBtn.Size = new Size(321, 48);
            DepositBtn.TabIndex = 7;
            DepositBtn.Text = "Deposit";
            DepositBtn.UseVisualStyleBackColor = true;
            DepositBtn.Click += DepositBtn_Click;
            // 
            // WithdrawBtn
            // 
            WithdrawBtn.Location = new Point(955, 424);
            WithdrawBtn.Name = "WithdrawBtn";
            WithdrawBtn.Size = new Size(338, 48);
            WithdrawBtn.TabIndex = 8;
            WithdrawBtn.Text = "Withdraw";
            WithdrawBtn.UseVisualStyleBackColor = true;
            WithdrawBtn.Click += WithdrawBtn_Click;
            // 
            // CreateAccountBtn
            // 
            CreateAccountBtn.Location = new Point(199, 191);
            CreateAccountBtn.Name = "CreateAccountBtn";
            CreateAccountBtn.Size = new Size(381, 48);
            CreateAccountBtn.TabIndex = 9;
            CreateAccountBtn.Text = "Create Account";
            CreateAccountBtn.UseVisualStyleBackColor = true;
            CreateAccountBtn.Click += CreateAccountBtn_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(85, 127);
            label1.Name = "label1";
            label1.Size = new Size(213, 38);
            label1.TabIndex = 10;
            label1.Text = "Interest rate (%)";
            label1.Click += label1_Click;
            // 
            // InterestRateNum
            // 
            InterestRateNum.Location = new Point(321, 122);
            InterestRateNum.Name = "InterestRateNum";
            InterestRateNum.Size = new Size(259, 43);
            InterestRateNum.TabIndex = 11;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(15F, 37F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1500, 832);
            Controls.Add(InterestRateNum);
            Controls.Add(label1);
            Controls.Add(CreateAccountBtn);
            Controls.Add(WithdrawBtn);
            Controls.Add(DepositBtn);
            Controls.Add(BankAccountsGrid);
            Controls.Add(AmountNum);
            Controls.Add(OwnerTxt);
            Controls.Add(label4);
            Controls.Add(Owner);
            Font = new Font("Segoe UI", 16.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(6);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)AmountNum).EndInit();
            ((System.ComponentModel.ISupportInitialize)BankAccountsGrid).EndInit();
            ((System.ComponentModel.ISupportInitialize)InterestRateNum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Owner;
        private Label label4;
        private TextBox OwnerTxt;
        private NumericUpDown AmountNum;
        private DataGridView BankAccountsGrid;
        private Button DepositBtn;
        private Button WithdrawBtn;
        private Button CreateAccountBtn;
        private Label label1;
        private NumericUpDown InterestRateNum;
    }
}
