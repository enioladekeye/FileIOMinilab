namespace FileIOMinilab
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
            ListViewItem listViewItem1 = new ListViewItem("");
            ListViewItem listViewItem2 = new ListViewItem("");
            ListViewItem listViewItem3 = new ListViewItem("");
            ListViewItem listViewItem4 = new ListViewItem("");
            txtMessage = new TextBox();
            btnSave = new Button();
            btnLoad = new Button();
            fileName = new TextBox();
            listView1 = new ListView();
            btnClear = new Button();
            SuspendLayout();
            // 
            // txtMessage
            // 
            txtMessage.Location = new Point(186, 67);
            txtMessage.Multiline = true;
            txtMessage.Name = "txtMessage";
            txtMessage.ScrollBars = ScrollBars.Vertical;
            txtMessage.Size = new Size(559, 259);
            txtMessage.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(186, 359);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(125, 57);
            btnSave.TabIndex = 1;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(620, 359);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(125, 57);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // fileName
            // 
            fileName.Location = new Point(186, 31);
            fileName.Name = "fileName";
            fileName.Size = new Size(559, 23);
            fileName.TabIndex = 3;
            fileName.TextChanged += fileName_TextChanged;
            // 
            // listView1
            // 
            listView1.Items.AddRange(new ListViewItem[] { listViewItem1, listViewItem2, listViewItem3, listViewItem4 });
            listView1.Location = new Point(40, 31);
            listView1.Name = "listView1";
            listView1.Size = new Size(124, 385);
            listView1.TabIndex = 4;
            listView1.UseCompatibleStateImageBehavior = false;
            listView1.View = View.List;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(317, 359);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(297, 57);
            btnClear.TabIndex = 5;
            btnClear.Text = "Clear";
            btnClear.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnClear);
            Controls.Add(listView1);
            Controls.Add(fileName);
            Controls.Add(btnLoad);
            Controls.Add(btnSave);
            Controls.Add(txtMessage);
            Name = "Form1";
            Text = "Form1";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtMessage;
        private Button btnSave;
        private Button btnLoad;
        private TextBox fileName;
        private ListView listView1;
        private Button btnClear;
    }
}
