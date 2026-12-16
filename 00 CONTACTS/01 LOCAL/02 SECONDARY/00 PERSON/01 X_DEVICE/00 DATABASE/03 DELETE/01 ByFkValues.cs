//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using DB_CONNECTION		= CONTACTS.GLOBAL.DATABASE.CONNECTION.DbConnection;
//LOCAL
using PERSON_X_DEVICE	= CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE.Row;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.LOCAL.SECONDARY.PERSON.XDEVICE
{
	//___________________________________________________________________________________________________________________________________________
	public partial class Database
	{
		//_______________________________________________________________________________________________________________________________________
		public partial class Delete
		{
			//___________________________________________________________________________________________________________________________________
			/// <summary>
			/// DELETEs the Person_X_Device row defined by fk_Person & fk_dEVICE. Returns TRUE iff DELETE succeeds.
			/// </summary>
			public class ByFkValues : DB_CONNECTION
			{
				private const string sql_text =
				@"
					DELETE FROM TDF_Persons_X_Devices
					WHERE
					(
						((TDF_Persons_X_Devices.fk_Person) = @fk_person)
						AND
						((TDF_Persons_X_Devices.fk_Address) = @fk_address)
					);
				";
				//_______________________________________________________________________________________________________________________________
				public ByFkValues( PERSON_X_DEVICE person_x_device ) : base( sql_text )
				{
					base.DbCommand.Parameters.Add( person_x_device.FkPerson.DbParameter );
					base.DbCommand.Parameters.Add( person_x_device.FkDevice.DbParameter );
				}
				//_______________________________________________________________________________________________________________________________
				/// <summary>
				/// Returns true iff DELETE succeeds.
				/// </summary>
				public bool Execute
				{
					get
					{
						try
						{
							base.Connection.Open();
							base.DbCommand.ExecuteNonQuery();
							base.Connection.Close();
							return true;
						}
						catch ( Exception e )
						{
							Connection.Close();
							return false;
						}
					}
				}
			}
		}
	}
}
