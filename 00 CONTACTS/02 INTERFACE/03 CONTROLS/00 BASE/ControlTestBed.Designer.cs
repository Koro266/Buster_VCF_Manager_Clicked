//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS
{
	partial class ControlTestBed
	{
		/// <summary>
		/// Required designer variable.
		/// </summary>
		private System.ComponentModel.IContainer components = null;

		/// <summary>
		/// Clean up any resources being used.
		/// </summary>
		/// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
		protected override void Dispose( bool disposing )
		{
			if ( disposing && ( components != null ) )
			{
				components.Dispose();
			}
			base.Dispose( disposing );
		}

		#region Windows Form Designer generated code

		/// <summary>
		/// Required method for Designer support - do not modify
		/// the contents of this method with the code editor.
		/// </summary>
		private void InitializeComponent()
		{
			ListViewItem listViewItem1 = new ListViewItem( new ListViewItem.ListViewSubItem[] { new ListViewItem.ListViewSubItem( null, "parent item", Color.FromArgb(     192,     0,     0 ), SystemColors.Window, new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point ) ), new ListViewItem.ListViewSubItem( null, "child item 1", Color.FromArgb(     192,     0,     0 ), SystemColors.Window, new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point ) ), new ListViewItem.ListViewSubItem( null, "child item 2" ) }, -1 );
			cbx_Developer = new ComboBox();
			lbx_Developer = new ListBox();
			lvw_Developer = new ListView();
			hdr_Parent = new ColumnHeader();
			hdr_Child1 = new ColumnHeader();
			hdr_Child2 = new ColumnHeader();
			tbx_1_Developer = new TextBox();
			gbx_ComboBox = new GroupBox();
			textBox1 = new TextBox();
			label1 = new Label();
			gbx_ListBox = new GroupBox();
			textBox2 = new TextBox();
			gbx_ListView = new GroupBox();
			gbx_TextBox_1 = new GroupBox();
			gbx_TextBox_M = new GroupBox();
			tbx_M_Developer = new TextBox();
			gbx_ComboBox.SuspendLayout();
			gbx_ListBox.SuspendLayout();
			gbx_ListView.SuspendLayout();
			gbx_TextBox_1.SuspendLayout();
			gbx_TextBox_M.SuspendLayout();
			SuspendLayout();
			// 
			// cbx_Developer
			// 
			cbx_Developer.FormattingEnabled = true;
			cbx_Developer.Items.AddRange( new object[] { "Item 1", "Item 2", "..." } );
			cbx_Developer.Location = new Point( 23, 40 );
			cbx_Developer.Name = "cbx_Developer";
			cbx_Developer.Size = new Size( 178, 25 );
			cbx_Developer.TabIndex = 0;
			// 
			// lbx_Developer
			// 
			lbx_Developer.FormattingEnabled = true;
			lbx_Developer.ItemHeight = 17;
			lbx_Developer.Items.AddRange( new object[] { "List item 1", "List item 2", "..." } );
			lbx_Developer.Location = new Point( 64, 25 );
			lbx_Developer.Name = "lbx_Developer";
			lbx_Developer.Size = new Size( 137, 72 );
			lbx_Developer.TabIndex = 1;
			// 
			// lvw_Developer
			// 
			lvw_Developer.Columns.AddRange( new ColumnHeader[] { hdr_Parent, hdr_Child1, hdr_Child2 } );
			lvw_Developer.Items.AddRange( new ListViewItem[] { listViewItem1 } );
			lvw_Developer.Location = new Point( 23, 25 );
			lvw_Developer.Name = "lvw_Developer";
			lvw_Developer.Size = new Size( 462, 109 );
			lvw_Developer.TabIndex = 2;
			lvw_Developer.UseCompatibleStateImageBehavior = false;
			lvw_Developer.View = View.Details;
			// 
			// hdr_Parent
			// 
			hdr_Parent.Text = "Parent";
			hdr_Parent.Width = 100;
			// 
			// hdr_Child1
			// 
			hdr_Child1.Text = "Child 1";
			hdr_Child1.Width = 100;
			// 
			// hdr_Child2
			// 
			hdr_Child2.Text = "Child 2";
			hdr_Child2.Width = 111;
			// 
			// tbx_1_Developer
			// 
			tbx_1_Developer.Location = new Point( 19, 49 );
			tbx_1_Developer.Name = "tbx_1_Developer";
			tbx_1_Developer.Size = new Size( 180, 25 );
			tbx_1_Developer.TabIndex = 3;
			tbx_1_Developer.Text = "Single line of text ...";
			// 
			// gbx_ComboBox
			// 
			gbx_ComboBox.Controls.Add( textBox1 );
			gbx_ComboBox.Controls.Add( label1 );
			gbx_ComboBox.Controls.Add( cbx_Developer );
			gbx_ComboBox.Location = new Point( 32, 25 );
			gbx_ComboBox.Name = "gbx_ComboBox";
			gbx_ComboBox.Size = new Size( 229, 158 );
			gbx_ComboBox.TabIndex = 8;
			gbx_ComboBox.TabStop = false;
			gbx_ComboBox.Text = "ComboBox";
			// 
			// textBox1
			// 
			textBox1.BackColor = SystemColors.Control;
			textBox1.Font = new Font( "Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point );
			textBox1.Location = new Point( 23, 71 );
			textBox1.Multiline = true;
			textBox1.Name = "textBox1";
			textBox1.Size = new Size( 117, 66 );
			textBox1.TabIndex = 13;
			textBox1.Text = "Has:\r\nDataSource,\r\nDisplayMember & \r\nValueMemberLine\r\n";
			// 
			// label1
			// 
			label1.AutoSize = true;
			label1.Location = new Point( 23, 84 );
			label1.Name = "label1";
			label1.Size = new Size( 8, 17 );
			label1.TabIndex = 1;
			label1.Text = "\r\n";
			// 
			// gbx_ListBox
			// 
			gbx_ListBox.Controls.Add( textBox2 );
			gbx_ListBox.Controls.Add( lbx_Developer );
			gbx_ListBox.Location = new Point( 290, 25 );
			gbx_ListBox.Name = "gbx_ListBox";
			gbx_ListBox.Size = new Size( 243, 177 );
			gbx_ListBox.TabIndex = 9;
			gbx_ListBox.TabStop = false;
			gbx_ListBox.Text = "ListBox";
			// 
			// textBox2
			// 
			textBox2.BackColor = SystemColors.Control;
			textBox2.Font = new Font( "Segoe UI", 8.25F, FontStyle.Bold, GraphicsUnit.Point );
			textBox2.Location = new Point( 73, 103 );
			textBox2.Multiline = true;
			textBox2.Name = "textBox2";
			textBox2.Size = new Size( 117, 66 );
			textBox2.TabIndex = 14;
			textBox2.Text = "Has:\r\nDataSource,\r\nDisplayMember & \r\nValueMemberLine\r\n";
			// 
			// gbx_ListView
			// 
			gbx_ListView.Controls.Add( lvw_Developer );
			gbx_ListView.Location = new Point( 32, 267 );
			gbx_ListView.Name = "gbx_ListView";
			gbx_ListView.Size = new Size( 501, 168 );
			gbx_ListView.TabIndex = 10;
			gbx_ListView.TabStop = false;
			gbx_ListView.Text = "ListView";
			// 
			// gbx_TextBox_1
			// 
			gbx_TextBox_1.Controls.Add( tbx_1_Developer );
			gbx_TextBox_1.Location = new Point( 603, 43 );
			gbx_TextBox_1.Name = "gbx_TextBox_1";
			gbx_TextBox_1.Size = new Size( 229, 113 );
			gbx_TextBox_1.TabIndex = 11;
			gbx_TextBox_1.TabStop = false;
			gbx_TextBox_1.Text = "TextBox: Single Line";
			// 
			// gbx_TextBox_M
			// 
			gbx_TextBox_M.Controls.Add( tbx_M_Developer );
			gbx_TextBox_M.Location = new Point( 603, 242 );
			gbx_TextBox_M.Name = "gbx_TextBox_M";
			gbx_TextBox_M.Size = new Size( 229, 193 );
			gbx_TextBox_M.TabIndex = 12;
			gbx_TextBox_M.TabStop = false;
			gbx_TextBox_M.Text = "TextBox: Multiline";
			// 
			// tbx_M_Developer
			// 
			tbx_M_Developer.Location = new Point( 19, 50 );
			tbx_M_Developer.Multiline = true;
			tbx_M_Developer.Name = "tbx_M_Developer";
			tbx_M_Developer.Size = new Size( 191, 71 );
			tbx_M_Developer.TabIndex = 3;
			tbx_M_Developer.Text = "Line 1\r\nLine 2\r\n...";
			// 
			// ControlTestBed
			// 
			AutoScaleDimensions = new SizeF( 8F, 17F );
			AutoScaleMode = AutoScaleMode.Font;
			ClientSize = new Size( 961, 510 );
			Controls.Add( gbx_TextBox_M );
			Controls.Add( gbx_TextBox_1 );
			Controls.Add( gbx_ListView );
			Controls.Add( gbx_ListBox );
			Controls.Add( gbx_ComboBox );
			Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			Name = "ControlTestBed";
			Text = "Controls, Develop & Test";
			gbx_ComboBox.ResumeLayout( false );
			gbx_ComboBox.PerformLayout();
			gbx_ListBox.ResumeLayout( false );
			gbx_ListBox.PerformLayout();
			gbx_ListView.ResumeLayout( false );
			gbx_TextBox_1.ResumeLayout( false );
			gbx_TextBox_1.PerformLayout();
			gbx_TextBox_M.ResumeLayout( false );
			gbx_TextBox_M.PerformLayout();
			ResumeLayout( false );
		}

		#endregion

		private ComboBox cbx_Developer;
		private ListBox lbx_Developer;
		private ListView lvw_Developer;
		private TextBox tbx_1_Developer;
		private TextBox tbx_M_Developer;
		private GroupBox gbx_ComboBox;
		private GroupBox gbx_ListBox;
		private GroupBox gbx_ListView;
		private GroupBox gbx_TextBox_1;
		private GroupBox gbx_TextBox_M;
		private ColumnHeader hdr_Parent;
		private ColumnHeader hdr_Child1;
		private ColumnHeader hdr_Child2;
		private Label label1;
		private TextBox textBox1;
		private TextBox textBox2;
	}
}