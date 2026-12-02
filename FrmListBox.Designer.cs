namespace GUI26120201
{
    partial class FrmListBox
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
            txtInput = new TextBox();
            this.btnDeleteSelected = new Button();
            this.lsxItems = new ListBox();
            this.btnNewItem = new Button();
            btnDeleteAll = new Button();
            SuspendLayout();
            // 
            // txtInput
            // 
            txtInput.Location = new Point(14, 14);
            txtInput.Margin = new Padding(5);
            txtInput.Name = "txtInput";
            txtInput.PlaceholderText = "írd be az új tétel nevét...";
            txtInput.Size = new Size(286, 32);
            txtInput.TabIndex = 0;
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.Location = new Point(14, 483);
            this.btnDeleteSelected.Margin = new Padding(5);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new Size(286, 38);
            this.btnDeleteSelected.TabIndex = 1;
            this.btnDeleteSelected.Text = "kijelölt törlése";
            this.btnDeleteSelected.UseVisualStyleBackColor = true;
            // 
            // lsxItems
            // 
            this.lsxItems.FormattingEnabled = true;
            this.lsxItems.Location = new Point(14, 114);
            this.lsxItems.Margin = new Padding(5);
            this.lsxItems.Name = "lsxItems";
            this.lsxItems.Size = new Size(286, 354);
            this.lsxItems.TabIndex = 2;
            // 
            // btnNewItem
            // 
            this.btnNewItem.Location = new Point(14, 61);
            this.btnNewItem.Margin = new Padding(5);
            this.btnNewItem.Name = "btnNewItem";
            this.btnNewItem.Size = new Size(286, 38);
            this.btnNewItem.TabIndex = 1;
            this.btnNewItem.Text = "új tétel hozzáadása";
            this.btnNewItem.UseVisualStyleBackColor = true;
            // 
            // btnDeleteAll
            // 
            btnDeleteAll.Location = new Point(14, 536);
            btnDeleteAll.Margin = new Padding(5);
            btnDeleteAll.Name = "btnDeleteAll";
            btnDeleteAll.Size = new Size(286, 38);
            btnDeleteAll.TabIndex = 1;
            btnDeleteAll.Text = "összes törlése";
            btnDeleteAll.UseVisualStyleBackColor = true;
            // 
            // FrmListBox
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(314, 589);
            Controls.Add(this.lsxItems);
            Controls.Add(btnDeleteAll);
            Controls.Add(this.btnNewItem);
            Controls.Add(this.btnDeleteSelected);
            Controls.Add(txtInput);
            Font = new Font("Segoe UI", 14F);
            Margin = new Padding(5);
            Name = "FrmListBox";
            Text = "ListBox példa app";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtInput;
        private Button btnNewItem;
        private ListBox lsxItems;
        private Button btnDeleteSelected;
        private Button btnDeleteAll;
    }
}
