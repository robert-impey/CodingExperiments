namespace AsyncForms
{
    partial class UrlFetcher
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
            fetchAsyncButton = new System.Windows.Forms.Button();
            urlTextBox = new System.Windows.Forms.TextBox();
            urlContentTextBox = new System.Windows.Forms.TextBox();
            fetchButton = new System.Windows.Forms.Button();
            statusTextBox = new System.Windows.Forms.TextBox();
            SuspendLayout();
            // 
            // fetchAsyncButton
            // 
            fetchAsyncButton.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right;
            fetchAsyncButton.Location = new System.Drawing.Point(254, 69);
            fetchAsyncButton.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            fetchAsyncButton.Name = "fetchAsyncButton";
            fetchAsyncButton.Size = new System.Drawing.Size(199, 44);
            fetchAsyncButton.TabIndex = 2;
            fetchAsyncButton.Text = "Fetch Async";
            fetchAsyncButton.UseVisualStyleBackColor = true;
            fetchAsyncButton.Click += FetchAsyncButton_Click;
            // 
            // urlTextBox
            // 
            urlTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            urlTextBox.Location = new System.Drawing.Point(20, 19);
            urlTextBox.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            urlTextBox.Name = "urlTextBox";
            urlTextBox.Size = new System.Drawing.Size(431, 31);
            urlTextBox.TabIndex = 0;
            urlTextBox.Text = "http://www.gutenberg.org/ebooks/10.txt.utf-8";
            // 
            // urlContentTextBox
            // 
            urlContentTextBox.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            urlContentTextBox.Location = new System.Drawing.Point(20, 127);
            urlContentTextBox.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            urlContentTextBox.Multiline = true;
            urlContentTextBox.Name = "urlContentTextBox";
            urlContentTextBox.ReadOnly = true;
            urlContentTextBox.Size = new System.Drawing.Size(431, 300);
            urlContentTextBox.TabIndex = 3;
            // 
            // fetchButton
            // 
            fetchButton.Location = new System.Drawing.Point(20, 71);
            fetchButton.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            fetchButton.Name = "fetchButton";
            fetchButton.Size = new System.Drawing.Size(125, 44);
            fetchButton.TabIndex = 1;
            fetchButton.Text = "Fetch";
            fetchButton.UseVisualStyleBackColor = true;
            fetchButton.Click += FetchButton_Click;
            // 
            // statusTextBox
            // 
            statusTextBox.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            statusTextBox.Location = new System.Drawing.Point(20, 440);
            statusTextBox.Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            statusTextBox.Name = "statusTextBox";
            statusTextBox.ReadOnly = true;
            statusTextBox.Size = new System.Drawing.Size(431, 31);
            statusTextBox.TabIndex = 4;
            // 
            // UrlFetcher
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(473, 502);
            Controls.Add(statusTextBox);
            Controls.Add(fetchButton);
            Controls.Add(urlContentTextBox);
            Controls.Add(urlTextBox);
            Controls.Add(fetchAsyncButton);
            Margin = new System.Windows.Forms.Padding(5, 6, 5, 6);
            Name = "UrlFetcher";
            Text = "Async Forms";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button fetchAsyncButton;
        private System.Windows.Forms.TextBox urlTextBox;
        private System.Windows.Forms.TextBox urlContentTextBox;
        private System.Windows.Forms.Button fetchButton;
        private System.Windows.Forms.TextBox statusTextBox;
    }
}
