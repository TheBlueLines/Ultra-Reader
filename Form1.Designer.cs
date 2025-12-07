namespace Ultra_Reader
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
			System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
			this.message = new System.Windows.Forms.ListBox();
			this.more = new System.Windows.Forms.Button();
			this.channel = new System.Windows.Forms.ListBox();
			this.SuspendLayout();
			// 
			// message
			// 
			this.message.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
			| System.Windows.Forms.AnchorStyles.Left) 
			| System.Windows.Forms.AnchorStyles.Right)));
			this.message.FormattingEnabled = true;
			this.message.ItemHeight = 15;
			this.message.Location = new System.Drawing.Point(218, 12);
			this.message.Name = "message";
			this.message.Size = new System.Drawing.Size(570, 394);
			this.message.TabIndex = 0;
			this.message.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.listBox1_MouseDoubleClick);
			// 
			// more
			// 
			this.more.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
			| System.Windows.Forms.AnchorStyles.Right)));
			this.more.Enabled = false;
			this.more.Font = new System.Drawing.Font("Roboto", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
			this.more.Location = new System.Drawing.Point(12, 412);
			this.more.Name = "more";
			this.more.Size = new System.Drawing.Size(776, 26);
			this.more.TabIndex = 1;
			this.more.Text = "LOAD MORE";
			this.more.UseVisualStyleBackColor = true;
			this.more.Click += new System.EventHandler(this.more_Click);
			// 
			// channel
			// 
			this.channel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
			| System.Windows.Forms.AnchorStyles.Left)));
			this.channel.FormattingEnabled = true;
			this.channel.ItemHeight = 15;
			this.channel.Location = new System.Drawing.Point(12, 12);
			this.channel.Name = "channel";
			this.channel.Size = new System.Drawing.Size(200, 394);
			this.channel.TabIndex = 2;
			this.channel.SelectedIndexChanged += new System.EventHandler(this.channels_SelectedIndexChanged);
			this.channel.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.channel_MouseDoubleClick);
			// 
			// Form1
			// 
			this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
			this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
			this.ClientSize = new System.Drawing.Size(800, 450);
			this.Controls.Add(this.channel);
			this.Controls.Add(this.more);
			this.Controls.Add(this.message);
			this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
			this.Name = "Form1";
			this.Text = "Ultra Reader";
			this.ResumeLayout(false);

		}

		#endregion

		private ListBox message;
		private Button more;
		private ListBox channel;
	}
}