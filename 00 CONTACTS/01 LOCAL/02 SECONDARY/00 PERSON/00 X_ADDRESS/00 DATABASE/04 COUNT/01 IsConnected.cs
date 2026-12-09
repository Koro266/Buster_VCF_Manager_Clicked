//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using COUNT			= CONTACTS.GLOBAL.DATABASE.READ.Count;
//LOCAL
using FK_PERSON		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Column.FK_Person;
using FK_ADDRESS	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Column.FK_Address;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//___________________________________________________________________________________________________________________________________________
		public partial class Count
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// Returns true if TDF_Persons_X_Addresses contains a row connecting a defined person to a defined address.
			/// </summary>
			public class IsConnected : COUNT
			{
				private const string sql_text =
				@"
					SELECT 
					    Count(pk_Person_X_Address) 
					FROM 
						TDF_Persons_X_Addresses 
					WHERE
					(
						((TDF_Persons_X_Addresses.fk_Person) = @fk_person) 
						AND 
						((TDF_Persons_X_Addresses.fk_Address) = @fk_address)
					);
				";

				//_______________________________________________________________________________________________________________________________
				public IsConnected( int fk_person, int fk_address ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( new FK_PERSON( fk_person ).DbParameter );
					base.DbCommand.Parameters.Add( new FK_ADDRESS( fk_address ).DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns TRUE if TDF_Persons_X_Addresses contains a row with fk_Person == fk_person AND fk_Address == fk_address.
				/// </summary>
				public bool Execute 
				{
					get { return base.RowCount > 0; } 
				}
			}

		}
	}
}
