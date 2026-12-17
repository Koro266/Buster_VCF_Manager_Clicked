//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using Microsoft.VisualBasic.ApplicationServices;
using FACTORS = CONTACT.GLOBAL.BASE.FieldFactors;
C: \Users\Brusster\ContactsManager\VcfManager\00 CONTACTS\01 LOCAL\03 TERTIARY\05 TAGS\Constants\Tag, CONST.cs
//___________________________________________________________________________________________________________________________________________________
namespace CONTACT.LOCAL.TDF.TAG.CONST
{
	//_______________________________________________________________________________________________________________________________________________
	public static class FieldName
	{
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// pk_Tag : Primary Key, AutoNum, int.
		/// </summary>
		public const string PkTag = "pk_Tag";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// st_TagText : Tag category.
		/// </summary>
		public const string StTagText = "st_TagText";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// is_Selected : General-purpose selection flag.
		/// </summary>
		public const string IsSelected = "is_Selected";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// is_Deletable : TRUE: Tag is no longer used or no longer valid, etc. Default value = False.
		/// </summary>
		public const string IsDeletable = "is_Deletable";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// is_DataIssue : TRUE: Row is related to or has a connection with a data problem or some generic difficulty.
		/// </summary>
		public const string IsDataIssue = "is_DataIssue";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// is_DefaultRow : TRUE: Row is the designated DEFAULT row. Default value = False.
		/// </summary>
		public const string IsDefaultRow = "is_DefaultRow";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// is_NewRow : TRUE: Row is the designated NEW row. Default value = False.
		/// </summary>
		public const string IsNewRow = "is_NewRow";
		//___________________________________________________________________________________________________________________________________________
		/// <summary>
		/// is_NullRow : TRUE: Row is the designated NULL row. Default value = False.
		/// </summary>
		public const string IsNullRow = "is_NullRow";
	}
	//___________________________________________________________________________________________________________________________________________
	public static class FieldLength
	{
		public const int PkTag = 4;
		public const int StTagText = 80;
		public const int IsSelected = 1;
		public const int IsDeletable = 1;
		public const int IsDataIssue = 1;
	}
	//___________________________________________________________________________________________________________________________________________
	public static class ParameterName
	{
		public const string PkTag = "@pk_tag";
		public const string StTagText = "@st_tagtext";
		public const string IsSelected = "@is_selected";
		public const string IsDeletable = "@is_deletable";
		public const string IsDataIssue = "@is_dataissue";
	}
	//___________________________________________________________________________________________________________________________________________
	public static class Reconstruction
	{
		public const string PkTag = "/..";
		public const string StTagText = "/..";
		public const string IsSelected = "/..";
		public const string IsDeletable = "/..";
		public const string IsDataIssue = "/..";
	}
	//___________________________________________________________________________________________________________________________________________
	public static class Prompt
	{
		public static string[] PkTag = { "Primary Key, AutoNum, int." };
		public static string[] StTagText = { "Tag category." };
		public static string[] IsSelected = { "General-purpose selection flag." };
		public static string[] IsDeletable = { "TRUE: Tag is no longer used or no longer valid, etc. Default value = False." };
		public static string[] IsDataIssue = { "TRUE: Row is related to or has a connection with a data problem or some generic difficulty." };
	}
	//___________________________________________________________________________________________________________________________________________
	public static class Factors
	{
		public static FACTORS PkTag { get => new FACTORS( FieldName.PkTag, FieldLength.PkTag, ParameterName.PkTag, Reconstruction.PkTag, Prompt.PkTag ); }
		public static FACTORS StTagText { get => new FACTORS( FieldName.StTagText, FieldLength.StTagText, ParameterName.StTagText, Reconstruction.StTagText, Prompt.StTagText ); }
		public static FACTORS IsSelected { get => new FACTORS( FieldName.IsSelected, FieldLength.IsSelected, ParameterName.IsSelected, Reconstruction.IsSelected, Prompt.IsSelected ); }
		public static FACTORS IsDeletable { get => new FACTORS( FieldName.IsDeletable, FieldLength.IsDeletable, ParameterName.IsDeletable, Reconstruction.IsDeletable, Prompt.IsDeletable ); }
		public static FACTORS IsDataIssue { get => new FACTORS( FieldName.IsDataIssue, FieldLength.IsDataIssue, ParameterName.IsDataIssue, Reconstruction.IsDataIssue, Prompt.IsDataIssue ); }
	}
	//_______________________________________________________________________________________________________________________________________
	public static class Preset
	{
		public const int NullSuperText = 11;
		public const int NullSubText = 90;
	}
}