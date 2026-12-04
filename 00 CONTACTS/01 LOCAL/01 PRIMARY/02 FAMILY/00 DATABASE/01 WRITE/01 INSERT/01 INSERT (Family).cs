//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using PRESET = CONTACTS.GLOBAL.VALUES.CONSTANT.Preset;
using DB_CONNECTION = CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;
//LOCAL
using FAMILY_ROW = CONTACTS.LOCAL.PRIMARY.FAMILY.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.PRIMARY.FAMILY
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public class Insert
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// INSERTs new, fully-qualified TDF_Family. Returns the PK of the INSERTed row.
			/// </summary>
			public class Family : DB_CONNECTION
			{
				private const string sql_text =
				@"		
					INSERT INTO TDF_Families	
					( 	
						fk_LeftPerson,
						fk_RightPerson,
						st_FamilyType,
						st_FamilyName,
						st_SortableName,
						st_JointName,
						st_NaturalName,
						st_PostalName,
						st_Notes,
						dt_WeddingDate,
						dt_CurrencyDate,
						is_Selected,		
						is_DefaultRow,	
						is_Export,		
						is_Blocked,		
						is_Inactive,		
						is_Christmas,		
						is_ExChristmas,	
						is_Dissolved,		
						is_CorlettRd,		
						is_StTheresa		
					) 	
					VALUES	
					(	
						= @fk_leftperson,
						= @fk_rightperson,
						= @st_familytype,
						= @st_familyname,
						= @st_sortablename,
						= @st_jointname,
						= @st_naturalname,
						= @st_postalname,
						= @st_notes,
						= @dt_weddingdate,
						= @dt_currencydate,
						= @is_selected,
						= @is_defaultrow,
						= @is_export,
						= @is_blocked,
						= @is_inactive,
						= @is_christmas,
						= @is_exchristmas,
						= @is_dissolved,
						= @is_corlettrd,
						= @is_sttheresa
					);	
				";
				//_______________________________________________________________________________________________________________________________
				public Family( FAMILY_ROW family_row ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( family_row.FkLeftPerson.DbParameter );
					base.DbCommand.Parameters.Add( family_row.FkRightPerson.DbParameter );
					base.DbCommand.Parameters.Add( family_row.FamilyType.DbParameter );
					base.DbCommand.Parameters.Add( family_row.FamilyName.DbParameter );
					base.DbCommand.Parameters.Add( family_row.SortableName.DbParameter );
					base.DbCommand.Parameters.Add( family_row.JointName.DbParameter );
					base.DbCommand.Parameters.Add( family_row.NaturalName.DbParameter );
					base.DbCommand.Parameters.Add( family_row.PostalName.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Notes.DbParameter );
					base.DbCommand.Parameters.Add( family_row.WeddingDate.DbParameter );
					base.DbCommand.Parameters.Add( family_row.CurrencyDate.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Selected.DbParameter );
					base.DbCommand.Parameters.Add( family_row.DefaultRow.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Export.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Blocked.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Inactive.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Christmas.DbParameter );
					base.DbCommand.Parameters.Add( family_row.ExChristmas.DbParameter );
					base.DbCommand.Parameters.Add( family_row.Dissolved.DbParameter );
					base.DbCommand.Parameters.Add( family_row.CorlettRd.DbParameter );
					base.DbCommand.Parameters.Add( family_row.StTheresa.DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns MaxPk if INSERT succeeds, -1 if INSERT fails.
				/// </summary>
				public int Execute
				{
					get
					{
						try
						{
							base.Connection.Open();
							base.DbCommand.ExecuteNonQuery();
							base.Connection.Close();
							return new Count.MaxPk().Execute;
						}
						catch ( Exception e )
						{
							Connection.Close();
							return PRESET.MINUS_ONE;
						}
					}
				}
			}
		}
	}
}
