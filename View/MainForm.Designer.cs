namespace View
{
    partial class frmMain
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
            btnShowPersons = new Button();
            btnShow_Products = new Button();
            SuspendLayout();
            // 
            // btnShowPersons
            // 
            btnShowPersons.Location = new Point(146, 119);
            btnShowPersons.Margin = new Padding(3, 4, 3, 4);
            btnShowPersons.Name = "btnShowPersons";
            btnShowPersons.Size = new Size(206, 96);
            btnShowPersons.TabIndex = 0;
            btnShowPersons.Text = "Show Pesonal Profiles";
            btnShowPersons.UseVisualStyleBackColor = true;
            btnShowPersons.Click += btnShowPersons_Click;
            // 
            // btnShow_Products
            // 
            btnShow_Products.Location = new Point(421, 119);
            btnShow_Products.Margin = new Padding(3, 4, 3, 4);
            btnShow_Products.Name = "btnShow_Products";
            btnShow_Products.Size = new Size(206, 96);
            btnShow_Products.TabIndex = 1;
            btnShow_Products.Text = "Show Products";
            btnShow_Products.UseVisualStyleBackColor = true;
            btnShow_Products.Click += btnShowProducts_Click;
            // 
            // frmMain
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(btnShow_Products);
            Controls.Add(btnShowPersons);
            Margin = new Padding(3, 4, 3, 4);
            Name = "frmMain";
            Text = "Persons & Products Information";
            Load += frmMain_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button btnShowPersons;
        private Button btnShow_Products;
    }
}