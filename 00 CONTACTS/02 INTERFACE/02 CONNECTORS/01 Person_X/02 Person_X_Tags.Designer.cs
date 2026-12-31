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
			GroupBox grp_Person;
			GroupBox grp_Tags;
			TreeNode treeNode4 = new TreeNode( "Child 1" );
			TreeNode treeNode5 = new TreeNode( "Child 2" );
			TreeNode treeNode6 = new TreeNode( "ROOT", new TreeNode[] { treeNode4, treeNode5 } );
			GroupBox grp_SelectedTag;
			tbx_PersonName = new TextBox();
			tbx_PkPerson = new TextBox();
			tbx_Notes = new TextBox();
			label4 = new Label();
			tvw_Tags = new TreeView();
			ctx_Menu = new ContextMenuStrip( components );
			itm_Attach = new ToolStripMenuItem();
			itm_Detach = new ToolStripMenuItem();
			tbx_SelectedTag = new TextBox();
			tbx_Messages = new TextBox();
			btn_Close = new Button();
			mnu_Connect_Person_X_Tag = new ToolStripMenuItem();
			mnu_Disconnect_Person_X_Tag = new ToolStripMenuItem();
			mnu_Strip = new MenuStrip();
			mnu_DirectAccess_Person_X_Tag = new ToolStripMenuItem();
			mnu_GenderMale = new ToolStripMenuItem();
			mnu_GenderFemale = new ToolStripMenuItem();
			mnu_StTsConnection = new ToolStripMenuItem();
			mnu_StTs_BaptismRite = new ToolStripMenuItem();
			mnu_Archive_Deceased = new ToolStripMenuItem();
			grp_Person = new GroupBox();
			grp_Tags = new GroupBox();
			grp_SelectedTag = new GroupBox();
			grp_Person.SuspendLayout();
			grp_Tags.SuspendLayout();
			ctx_Menu.SuspendLayout();
			grp_SelectedTag.SuspendLayout();
			mnu_Strip.SuspendLayout();
			SuspendLayout();
			// 
			// grp_Person
			// 
			grp_Person.Controls.Add( tbx_PersonName );
			grp_Person.Controls.Add( tbx_PkPerson );
			grp_Person.FlatStyle = FlatStyle.System;
			grp_Person.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Person.ForeColor = Color.FromArgb(     192,     0,     0 );
			grp_Person.Location = new Point( 12, 33 );
			grp_Person.Name = "grp_Person";
			grp_Person.Size = new Size( 429, 61 );
			grp_Person.TabIndex = 143;
			grp_Person.TabStop = false;
			grp_Person.Text = "Person";
			// 
			// tbx_PersonName
			// 
			tbx_PersonName.Location = new Point( 67, 24 );
			tbx_PersonName.Name = "tbx_PersonName";
			tbx_PersonName.ReadOnly = true;
			tbx_PersonName.Size = new Size( 349, 29 );
			tbx_PersonName.TabIndex = 1;
			// 
			// tbx_PkPerson
			// 
			tbx_PkPerson.Location = new Point( 11, 24 );
			tbx_PkPerson.Name = "tbx_PkPerson";
			tbx_PkPerson.ReadOnly = true;
			tbx_PkPerson.Size = new Size( 50, 29 );
			tbx_PkPerson.TabIndex = 3;
			// 
			// grp_Tags
			// 
			grp_Tags.Controls.Add( tbx_Notes );
			grp_Tags.Controls.Add( label4 );
			grp_Tags.Controls.Add( tvw_Tags );
			grp_Tags.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			grp_Tags.ForeColor = Color.Blue;
			grp_Tags.Location = new Point( 12, 168 );
			grp_Tags.Name = "grp_Tags";
			grp_Tags.Size = new Size( 429, 463 );
			grp_Tags.TabIndex = 151;
			grp_Tags.TabStop = false;
			grp_Tags.Text = "Tags";
			// 
			// tbx_Notes
			// 
			tbx_Notes.Location = new Point( 11, 49 );
			tbx_Notes.Name = "tbx_Notes";
			tbx_Notes.Size = new Size( 405, 29 );
			tbx_Notes.TabIndex = 149;
			// 
			// label4
			// 
			label4.AutoSize = true;
			label4.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			label4.ForeColor = Color.Black;
			label4.Location = new Point( 11, 29 );
			label4.Name = "label4";
			label4.Size = new Size( 44, 17 );
			label4.TabIndex = 150;
			label4.Text = "Notes";
			// 
			// tvw_Tags
			// 
			tvw_Tags.BackColor = Color.WhiteSmoke;
			tvw_Tags.ContextMenuStrip = ctx_Menu;
			tvw_Tags.Font = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			tvw_Tags.ItemHeight = 20;
			tvw_Tags.Location = new Point( 11, 84 );
			tvw_Tags.Name = "tvw_Tags";
			treeNode4.Name = "nde_RootChild_01";
			treeNode4.NodeFont = new Font( "Microsoft Sans Serif", 8.25F, FontStyle.Regular, GraphicsUnit.Point );
			treeNode4.Text = "Child 1";
			treeNode5.ForeColor = Color.FromArgb(     192,     0,     0 );
			treeNode5.Name = "nde_RootChild_02";
			treeNode5.NodeFont = new Font( "Microsoft Sans Serif", 11.25F, FontStyle.Bold, GraphicsUnit.Point );
			treeNode5.Text = "Child 2";
			treeNode6.ForeColor = Color.Blue;
			treeNode6.Name = "nde_Root";
			treeNode6.NodeFont = new Font( "Rockwell", 12F, FontStyle.Bold, GraphicsUnit.Point );
			treeNode6.Text = "ROOT";
			tvw_Tags.Nodes.AddRange( new TreeNode[] { treeNode6 } );
			tvw_Tags.Size = new Size( 405, 364 );
			tvw_Tags.TabIndex = 0;
			tvw_Tags.AfterSelect +=  tvw_Tags_AfterSelect ;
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
			// grp_SelectedTag
			// 
			grp_SelectedTag.Controls.Add( tbx_SelectedTag );
			grp_SelectedTag.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			grp_SelectedTag.ForeColor = Color.Blue;
			grp_SelectedTag.Location = new Point( 12, 100 );
			grp_SelectedTag.Name = "grp_SelectedTag";
			grp_SelectedTag.Size = new Size( 429, 62 );
			grp_SelectedTag.TabIndex = 152;
			grp_SelectedTag.TabStop = false;
			grp_SelectedTag.Text = "Selected Tag";
			// 
			// tbx_SelectedTag
			// 
			tbx_SelectedTag.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_SelectedTag.Location = new Point( 11, 22 );
			tbx_SelectedTag.Name = "tbx_SelectedTag";
			tbx_SelectedTag.Size = new Size( 405, 25 );
			tbx_SelectedTag.TabIndex = 147;
			// 
			// tbx_Messages
			// 
			tbx_Messages.BackColor = Color.FromArgb(     255,     255,     192 );
			tbx_Messages.Font = new Font( "Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point );
			tbx_Messages.ForeColor = Color.ForestGreen;
			tbx_Messages.Location = new Point( 23, 641 );
			tbx_Messages.Name = "tbx_Messages";
			tbx_Messages.Size = new Size( 296, 23 );
			tbx_Messages.TabIndex = 145;
			tbx_Messages.TabStop = false;
			// 
			// btn_Close
			// 
			btn_Close.Font = new Font( "Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point );
			btn_Close.ForeColor = Color.Maroon;
			btn_Close.Location = new Point( 330, 639 );
			btn_Close.Name = "btn_Close";
			btn_Close.Size = new Size( 111, 27 );
			btn_Close.TabIndex = 144;
			btn_Close.Text = "Close";
			btn_Close.UseVisualStyleBackColor = true;
			btn_Close.Click +=  btn_Close_Click ;
			// 
			// mnu_Connect_Person_X_Tag
			// 
			mnu_Connect_Person_X_Tag.Name = "mnu_Connect_Person_X_Tag";
			mnu_Connect_Person_X_Tag.Size = new Size( 96, 21 );
			mnu_Connect_Person_X_Tag.Text = "Connect Tag";
			mnu_Connect_Person_X_Tag.ToolTipText = "Connect Person to selected Tag (INSERT).";
			mnu_Connect_Person_X_Tag.Click +=  mnu_ConnectPersonXTag_Click ;
			// 
			// mnu_Disconnect_Person_X_Tag
			// 
			mnu_Disconnect_Person_X_Tag.Name = "mnu_Disconnect_Person_X_Tag";
			mnu_Disconnect_Person_X_Tag.Size = new Size( 114, 21 );
			mnu_Disconnect_Person_X_Tag.Text = "Disconnect Tag";
			mnu_Disconnect_Person_X_Tag.ToolTipText = "Disconnect Person from selected tag  (DELETE).";
			mnu_Disconnect_Person_X_Tag.Click +=  mnu_DisconnectPersonXTag_Click ;
			// 
			// mnu_Strip
			// 
			mnu_Strip.Font = new Font( "Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point );
			mnu_Strip.Items.AddRange( new ToolStripItem[] { mnu_Connect_Person_X_Tag, mnu_Disconnect_Person_X_Tag, mnu_DirectAccess_Person_X_Tag } );
			mnu_Strip.Location = new Point( 0, 0 );
			mnu_Strip.Name = "mnu_Strip";
			mnu_Strip.ShowItemToolTips = true;
			mnu_Strip.Size = new Size( 457, 25 );
			mnu_Strip.TabIndex = 147;
			mnu_Strip.Text = "menuStrip1";
			// 
			// mnu_DirectAccess_Person_X_Tag
			// 
			mnu_DirectAccess_Person_X_Tag.DropDownItems.AddRange( new ToolStripItem[] { mnu_GenderMale, mnu_GenderFemale, mnu_StTsConnection, mnu_StTs_BaptismRite, mnu_Archive_Deceased } );
			mnu_DirectAccess_Person_X_Tag.Name = "mnu_DirectAccess_Person_X_Tag";
			mnu_DirectAccess_Person_X_Tag.Size = new Size( 101, 21 );
			mnu_DirectAccess_Person_X_Tag.Text = "Direct Access";
			// 
			// mnu_GenderMale
			// 
			mnu_GenderMale.Name = "mnu_GenderMale";
			mnu_GenderMale.Size = new Size( 195, 22 );
			mnu_GenderMale.Text = "Gender: Male";
			mnu_GenderMale.Click +=  mnu_GenderMale_Click ;
			// 
			// mnu_GenderFemale
			// 
			mnu_GenderFemale.Name = "mnu_GenderFemale";
			mnu_GenderFemale.Size = new Size( 195, 22 );
			mnu_GenderFemale.Text = "Gender: Female";
			mnu_GenderFemale.Click +=  mnu_GenderFemale_Click ;
			// 
			// mnu_StTsConnection
			// 
			mnu_StTsConnection.Name = "mnu_StTsConnection";
			mnu_StTsConnection.Size = new Size( 195, 22 );
			mnu_StTsConnection.Text = "St T's: Connection";
			mnu_StTsConnection.Click +=  mnu_StTsConnection_Click ;
			// 
			// mnu_StTs_BaptismRite
			// 
			mnu_StTs_BaptismRite.Name = "mnu_StTs_BaptismRite";
			mnu_StTs_BaptismRite.Size = new Size( 195, 22 );
			mnu_StTs_BaptismRite.Text = "St T's: Baptism Rite";
			mnu_StTs_BaptismRite.Click +=  mnu_StTs_BaptismRite_Click ;
			// 
			// mnu_Archive_Deceased
			// 
			mnu_Archive_Deceased.Name = "mnu_Archive_Deceased";
			mnu_Archive_Deceased.Size = new Size( 195, 22 );
			mnu_Archive_Deceased.Text = "Archive: Deceased";
			mnu_Archive_Deceased.Click +=  mnu_Archive_Deceased_Click ;
			// 
			// Person_X_Tags
			// 
			AutoScaleDimensions = new SizeF( 7F, 15F );
			AutoScaleMode = AutoScaleMode.Font;
			BackColor = Color.FromArgb(     255,     224,     192 );
			CancelButton = btn_Close;
			ClientSize = new Size( 457, 683 );
			Controls.Add( grp_SelectedTag );
			Controls.Add( grp_Tags );
			Controls.Add( mnu_Strip );
			Controls.Add( tbx_Messages );
			Controls.Add( btn_Close );
			Controls.Add( grp_Person );
			Name = "Person_X_Tags";
			StartPosition = FormStartPosition.CenterParent;
			Text = "Person_X_Tags";
			grp_Person.ResumeLayout( false );
			grp_Person.PerformLayout();
			grp_Tags.ResumeLayout( false );
			grp_Tags.PerformLayout();
			ctx_Menu.ResumeLayout( false );
			grp_SelectedTag.ResumeLayout( false );
			grp_SelectedTag.PerformLayout();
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
		private ContextMenuStrip ctx_Menu;
		private ToolStripMenuItem itm_Attach;
		private ToolStripMenuItem itm_Detach;
		private TextBox tbx_SelectedTag;
		private ToolStripMenuItem mnu_Connect_Person_X_Tag;
		private ToolStripMenuItem mnu_Disconnect_Person_X_Tag;
		private MenuStrip mnu_Strip;
		private TreeView treeView1;
		private Label label3;
		private Label label4;
		private TextBox tbx_Notes;
		private GroupBox grp_Tags;
		private GroupBox grp_SelectedTag;
		private ToolStripMenuItem mnu_DirectAccess_Person_X_Tag;
		private ToolStripMenuItem mnu_GenderMale;
		private ToolStripMenuItem mnu_GenderFemale;
		private ToolStripMenuItem mnu_StTsConnection;
		private ToolStripMenuItem mnu_StTs_BaptismRite;
		private ToolStripMenuItem mnu_Archive_Deceased;
	}
}