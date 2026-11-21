namespace ObjectOrientedPractics.View.Tabs
{
    partial class DiscountsTab
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            discountAmountValueLabel = new Label();
            discountAmountLabel = new Label();
            productsAmountValueLabel = new Label();
            productsAmountLabel = new Label();
            updateButton = new Button();
            applyButton = new Button();
            calculateButton = new Button();
            infoLabel = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.Controls.Add(discountAmountValueLabel);
            panel1.Controls.Add(discountAmountLabel);
            panel1.Controls.Add(productsAmountValueLabel);
            panel1.Controls.Add(productsAmountLabel);
            panel1.Controls.Add(updateButton);
            panel1.Controls.Add(applyButton);
            panel1.Controls.Add(calculateButton);
            panel1.Controls.Add(infoLabel);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(494, 222);
            panel1.TabIndex = 0;
            // 
            // discountAmountValueLabel
            // 
            discountAmountValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            discountAmountValueLabel.AutoSize = true;
            discountAmountValueLabel.Location = new Point(241, 173);
            discountAmountValueLabel.Name = "discountAmountValueLabel";
            discountAmountValueLabel.Size = new Size(13, 15);
            discountAmountValueLabel.TabIndex = 7;
            discountAmountValueLabel.Text = "0";
            // 
            // discountAmountLabel
            // 
            discountAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            discountAmountLabel.AutoSize = true;
            discountAmountLabel.Location = new Point(186, 137);
            discountAmountLabel.Name = "discountAmountLabel";
            discountAmountLabel.Size = new Size(104, 15);
            discountAmountLabel.TabIndex = 6;
            discountAmountLabel.Text = "Discount Amount:";
            // 
            // productsAmountValueLabel
            // 
            productsAmountValueLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productsAmountValueLabel.AutoSize = true;
            productsAmountValueLabel.Location = new Point(59, 165);
            productsAmountValueLabel.Name = "productsAmountValueLabel";
            productsAmountValueLabel.Size = new Size(13, 15);
            productsAmountValueLabel.TabIndex = 5;
            productsAmountValueLabel.Text = "0";
            // 
            // productsAmountLabel
            // 
            productsAmountLabel.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            productsAmountLabel.AutoSize = true;
            productsAmountLabel.Location = new Point(4, 137);
            productsAmountLabel.Name = "productsAmountLabel";
            productsAmountLabel.Size = new Size(104, 15);
            productsAmountLabel.TabIndex = 4;
            productsAmountLabel.Text = "Products Amount:";
            // 
            // updateButton
            // 
            updateButton.Location = new Point(296, 44);
            updateButton.Name = "updateButton";
            updateButton.Size = new Size(140, 48);
            updateButton.TabIndex = 3;
            updateButton.Text = "Update";
            updateButton.UseVisualStyleBackColor = true;
            updateButton.Click += updateButton_Click;
            // 
            // applyButton
            // 
            applyButton.Location = new Point(150, 44);
            applyButton.Name = "applyButton";
            applyButton.Size = new Size(140, 48);
            applyButton.TabIndex = 2;
            applyButton.Text = "Apply";
            applyButton.UseVisualStyleBackColor = true;
            applyButton.Click += applyButton_Click;
            // 
            // calculateButton
            // 
            calculateButton.Location = new Point(4, 44);
            calculateButton.Name = "calculateButton";
            calculateButton.Size = new Size(140, 48);
            calculateButton.TabIndex = 1;
            calculateButton.Text = "Calculate";
            calculateButton.UseVisualStyleBackColor = true;
            calculateButton.Click += calculateButton_Click;
            // 
            // infoLabel
            // 
            infoLabel.AutoSize = true;
            infoLabel.Location = new Point(4, 7);
            infoLabel.Name = "infoLabel";
            infoLabel.Size = new Size(31, 15);
            infoLabel.TabIndex = 0;
            infoLabel.Text = "Info:";
            // 
            // DiscountsTab
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Name = "DiscountsTab";
            Size = new Size(494, 222);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Button updateButton;
        private Button applyButton;
        private Button calculateButton;
        private Label infoLabel;
        private Label discountAmountValueLabel;
        private Label discountAmountLabel;
        private Label productsAmountValueLabel;
        private Label productsAmountLabel;
    }
}
