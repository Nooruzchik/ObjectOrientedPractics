namespace ObjectOrientedPractics.View
{
    partial class AddDiscountForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            okButton = new Button();
            categoryComboBox = new ComboBox();
            percentDiscountLabel = new Label();
            categoryLabel = new Label();
            cancelButton = new Button();
            SuspendLayout();
            // 
            // okButton
            // 
            okButton.DialogResult = DialogResult.OK;
            okButton.Location = new Point(93, 120);
            okButton.Name = "okButton";
            okButton.Size = new Size(128, 56);
            okButton.TabIndex = 0;
            okButton.Text = "OK";
            okButton.UseVisualStyleBackColor = true;
            okButton.Click += okButton_Click;
            // 
            // categoryComboBox
            // 
            categoryComboBox.FormattingEnabled = true;
            categoryComboBox.Location = new Point(93, 67);
            categoryComboBox.Name = "categoryComboBox";
            categoryComboBox.Size = new Size(276, 23);
            categoryComboBox.TabIndex = 1;
            // 
            // percentDiscountLabel
            // 
            percentDiscountLabel.AutoSize = true;
            percentDiscountLabel.Location = new Point(29, 28);
            percentDiscountLabel.Name = "percentDiscountLabel";
            percentDiscountLabel.Size = new Size(100, 15);
            percentDiscountLabel.TabIndex = 2;
            percentDiscountLabel.Text = "Percent Discount:";
            // 
            // categoryLabel
            // 
            categoryLabel.AutoSize = true;
            categoryLabel.Location = new Point(29, 70);
            categoryLabel.Name = "categoryLabel";
            categoryLabel.Size = new Size(55, 15);
            categoryLabel.TabIndex = 3;
            categoryLabel.Text = "Category";
            // 
            // cancelButton
            // 
            cancelButton.DialogResult = DialogResult.Cancel;
            cancelButton.Location = new Point(241, 120);
            cancelButton.Name = "cancelButton";
            cancelButton.Size = new Size(128, 56);
            cancelButton.TabIndex = 4;
            cancelButton.Text = "Cancel";
            cancelButton.UseVisualStyleBackColor = true;
            // 
            // AddDiscountForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(415, 211);
            Controls.Add(cancelButton);
            Controls.Add(categoryLabel);
            Controls.Add(percentDiscountLabel);
            Controls.Add(categoryComboBox);
            Controls.Add(okButton);
            Name = "AddDiscountForm";
            Text = "AddDiscountForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button okButton;
        private ComboBox categoryComboBox;
        private Label percentDiscountLabel;
        private Label categoryLabel;
        private Button cancelButton;
    }
}