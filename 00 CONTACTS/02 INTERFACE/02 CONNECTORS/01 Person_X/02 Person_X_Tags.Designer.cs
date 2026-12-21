namespace CONTACTS.INTERFACE.CONNECTORS
{
	partial class Person_X_Tags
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
			components = new System.ComponentModel.Container();
			TreeNode treeNode1 = new TreeNode( "Child 1" );
			TreeNode treeNode2 = new TreeNode( "Child 2" );
			TreeNode treeNode3 = new TreeNode( "ROOT", new TreeNode[] { treeNode1, treeNode2 } );
			tvw_Tags = new TreeView();
			ctx_Menu = new ContextMenuStrip( components );
			itm_Attach = new ToolStripMenuItem();
			itm_Detach = new ToolStripMenuItem();
			tbx_Messages = new TextBox();
			btn_Close = new Button();
			grp_Person = new GroupBox();
			label2 = new Label();
			tbx_SelectedTag = new TextBox();
			tbx_PersonName = new TextBox();
			tbx_PkPerson = new TextBox();
			groupBox1 = new GroupBox();
			mnu_ConnectPersonXAddress = new ToolStripMenuItem();
			mnu_DisconnectPersonXAddress = new ToolStripMenuItem();
			mnu_Strip = new MenuStrip();
			ctx_Menu.SuspendLayout();
			grp_Person.SuspendLayout();
			groupBox1.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// tvw_Tags
			// 
			tvw_Tags.BackColor = Color.WhiteSmoke;
			tvw_Tags.CheckBoxes = true;
			tvw_Tags.ContextMenuStrip = ctx_Menu;
			tvw_Tags.Font = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			tvw_Tags.ItemHeight = 20;
			tvw_Tags.Location = new Point( 24, 26 );
			tvw_Tags.Name = "tvw_Tags";
			treeNode1.Name = "nde_RootChild_01";
			treeNode1.NodeFont = new Font( "Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point );
			treeNode1.Text = "Child 1";
			treeNode2.ForeColor = Color.FromArgb(     192,     0,     0 );
			treeNode2.Name = "nde_RootChild_02";
			treeNode2.NodeFont = new Font( "Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point );
			treeNode2.Text = "Child 2";
			treeNode3.ForeColor = Color.Blue;
			treeNode3.Name = "nde_Root";
			treeNode3.NodeFont = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			treeNode3.Text = "ROOT";
			tvw_Tags.Nodes.AddRange( new TreeNode[] { treeNode3 } );
			tvw_Tags.Size = new Size( 392, 343 );
			tvw_Tags.TabIndex = 0;
			// 
			// ctx_Menu
			// 
			ctx_Menu.Items.AddRange( new ToolStripItem[] { itm_Attach, itm_Detach } );
			ctx_Menu.Name = "ctx_Menu";
			ctx_Menu.Size = new Size( 205, 48 );
			// 
			// itm_Attach
			// 
			itm_Attach.Name = "itm_Attach";
			itm_Attach.Size = new Size( 204, 22 );
			itm_Attach.Text = "Attach Tag to Person";
			// 
			// itm_Detach
			// 
			itm_Detach.Name = "itm_Detach";
			itm_Detach.Size = new Size( 204, 22 );
			itm_Detach.Text = "Dettach Tag from Person";
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 36, 559 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 301, 23 );
			tbx_Messages.TabIndex = 145;
			tbx_Messages.TabStop = false;
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 343, 557 );
			btn_Close.Name = "btn_Close";
			btn_Close.Size = new Size( 98, 33 );
			btn_Close.TabIndex = 144;
			btn_Close.Text = "Close";
			btn_Close.UseVisualStyleBackColor = true;
			btn_Close.Click +=  btn_Close_Click ;
			// 
			// grp_Person
			// 
			grp_Person.Controls.Add( label2 );
			grp_Person.Controls.Add( tbx_SelectedTag );
			grp_Person.Controls.Add( tbx_PersonName );
			grp_Person.Controls.Add( tbx_PkPerson );
			grp_Person.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Person.ForeColor = Color.Blue;
			grp_Person.Location = new Point( 12, 33 );
			grp_Person.Name = "grp_Person";
			grp_Person.Size = new Size( 429, 113 );
			grp_Person.TabIndex = 143;
			grp_Person.TabStop = false;
			grp_Person.Text = "Person";
			// 
			// label2
			// 
			label2.AutoSize = true;
			label2.Location = new Point( 24, 55 );
			label2.Name = "label2";
			label2.Size = new Size( 85, 17 );
			label2.TabIndex = 148;
			label2.Text = "Selected Tag";
			// 
			// tbx_SelectedTag
			// 
			tbx_SelectedTag.Location = new Point( 24, 76 );
			tbx_SelectedTag.Name = "tbx_SelectedTag";
			tbx_SelectedTag.Size = new Size( 283, 25 );
			tbx_SelectedTag.TabIndex = 147;
			// 
			// tbx_PersonName
			// 
			tbx_PersonName.Location = new Point( 79, 24 );
			tbx_PersonName.Name = "tbx_PersonName";
			tbx_PersonName.ReadOnly = true;
			tbx_PersonName.Size = new Size( 337, 25 );
			tbx_PersonName.TabIndex = 1;
			// 
			// tbx_PkPerson
			// 
			tbx_PkPerson.Location = new Point( 24, 24 );
			tbx_PkPerson.Name = "tbx_PkPerson";
			tbx_PkPerson.ReadOnly = true;
			tbx_PkPerson.Size = new Size( 50, 25 );
			tbx_PkPerson.TabIndex = 3;
			// 
			// groupBox1
			// 
			groupBox1.Controls.Add( tvw_Tags );
			groupBox1.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			groupBox1.ForeColor = Color.Blue;
			groupBox1.Location = new Point( 12, 164 );
			groupBox1.Name = "groupBox1";
			groupBox1.Size = new Size( 429, 387 );
			groupBox1.TabIndex = 146;
			groupBox1.TabStop = false;
			groupBox1.Text = "Tags";
			// 
			// mnu_ConnectPersonXAddress
			// 
			mnu_ConnectPersonXAddress.Name = "mnu_ConnectPersonXAddress";
			mnu_ConnectPersonXAddress.Size = new Size( 96, 21 );
			mnu_ConnectPersonXAddress.Text = "Connect Tag";
			mnu_ConnectPersonXAddress.ToolTipText = "Connect displayed Person to Selected Tag.";
			// 
			// mnu_DisconnectPersonXAddress
			// 
			mnu_DisconnectPersonXAddress.Name = "mnu_DisconnectPersonXAddress";
			mnu_DisconnectPersonXAddress.Size = new Size( 114, 21 );
			mnu_DisconnectPersonXAddress.Text = "Disconnect Tag";
			mnu_DisconnectPersonXAddress.ToolTipText = "Disconnect displayed Person from Selected Tag.";
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_ConnectPersonXAddress, mnu_DisconnectPersonXAddress } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.ShowItemToolTips = true;
			mnu_Strip.Size = new Size( 456, 25 );
			mnu_Strip.TabIndex = 147;
			mnu_Strip.Text = "menuStrip1";
			// 
			// Person_X_Tags
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 456, 609 );
			Controls.Add( mnu_Strip );
			Controls.Add( groupBox1 );
			Controls.Add( tbx_Messages );
			Controls.Add( btn_Close );
			Controls.Add( grp_Person );
			Name = "Person_X_Tags";
			Text = "Person_X_Tags";
			ctx_Menu.ResumeLayout( false );
			grp_Person.ResumeLayout( false );
			grp_Person.PerformLayout();
			groupBox1.ResumeLayout( false );
			mnu_Strip.ResumeLayout( false );
			mnu_Strip.PerformLayout();
			ResumeLayout( false );
			PerformLayout();
		}

		#endregion

		private TreeView tvw_Tags;
		private TextBox tbx_Messages;
		private Button btn_Close;
		private GroupBox grp_Person;
		private TextBox tbx_PkPerson;
		private TextBox tbx_PersonName;
		private GroupBox groupBox1;
		private ContextMenuStrip ctx_Menu;
		private ToolStripMenuItem itm_Attach;
		private ToolStripMenuItem itm_Detach;
		private Label label2;
		private TextBox tbx_SelectedTag;
		private ToolStripMenuItem mnu_ConnectPersonXAddress;
		private ToolStripMenuItem mnu_DisconnectPersonXAddress;
		private MenuStrip mnu_Strip;
	}
}