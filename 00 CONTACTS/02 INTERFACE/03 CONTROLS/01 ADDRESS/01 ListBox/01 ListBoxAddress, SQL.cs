//___________________________________________________________________________________________________________________________________________________
//GLOBAL
using SCOPE				= CONTACTS.GLOBAL.VALUES.CONSTANT.Scope;
using BASE_ROW			= CONTACTS.GLOBAL.DATABASE.ROW.BaseRow ;
//LOCAL
using ADDRESS_ROW		= CONTACTS.LOCAL.TERTIARY.ADDRESS.Row;
using ADDRESS_SELECT	= CONTACTS.LOCAL.TERTIARY.ADDRESS.Database.Select;
//PERSON_X_ADDRESS
using XADDRESS_ROW		= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Row;
using XADDRESS_SELECT	= CONTACTS.LOCAL.SECONDARY.PERSON.XADDRESS.Database.Select;

//___________________________________________________________________________________________________________________________________________________
namespace CONTACTS.INTERFACE.CONTROLS.ADDRESS.LISTBOX
{
	//_______________________________________________________________________________________________________________________________________________
	public partial class ListBoxAddress
	{
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Retrieves 0, 1, or more P_X_A rows attached to a person from the DB.
		/// </summary>
		private Dictionary<int, BASE_ROW> RetrieveBaseRows
		{
			get { return new XADDRESS_SELECT.ByPkPerson( FkPerson ).Execute; }
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Defines the 'breadth' of the job that the control has to deal with.
		/// </summary>
		private SCOPE DetermineScope
		{
			get
			{
				switch ( _BaseRows.Count )
				{
					case 0:
						//There are no addresses attached to the person.
						return SCOPE.Zero;

					case 1:
						//There is exactly 1 address attached to the person, retrieve and recast that row.
						XAddressRow = ( XADDRESS_ROW )_BaseRows.Values.First();
						return SCOPE.One;

					case > 1:
						//There are 2+ addresses attached to the person, retrieve and recast the first row. 
						XAddressRow = ( XADDRESS_ROW )_BaseRows.Values.First();
						return SCOPE.Many;
				}

				return SCOPE.Zero;
			}
		}
		//___________________________________________________________________________________________________________________________________
		/// <summary>
		/// Scope defines the 'breadth' of the job that the control has to deal with.
		/// </summary>
		private ADDRESS_ROW RetrieveAddressRow
		{
			get
			{
				if ( _Scope == SCOPE.Zero )
					return new ADDRESS_SELECT.DefaultAddress().Execute;
				else
					return new ADDRESS_SELECT.ByPkAddress( _XAddressRow.FkAddress.Value ).Execute;
			}
		}

		/*
		//___________________________________________________________________________________________________________________________________________
		public ADDRESS_ROW DefaultAddress
		{
			get { return new SELECT_ADDRESS.DefaultAddress().Execute; }
		}


		#region STREET ADDRESS
		//___________________________________________________________________________________________________________________________________________
		public string HouseNumber
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.HouseNumber( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string StreetName
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.StreetName( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		#endregion


		#region 'BURB, CITY
		//___________________________________________________________________________________________________________________________________________
		public string Suburb
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.SuburbName( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string City
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.CityName( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		#endregion


		#region POSTAL
		//___________________________________________________________________________________________________________________________________________
		public string PoBox
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.BoxNumber( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string RuralDelivery
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.RuralDelivery( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string PostCode
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.PostalCode( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		#endregion


		#region EXTENSIONS
		//___________________________________________________________________________________________________________________________________________
		public string Assemblage
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.Assemblage( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string Level
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.LevelNumber( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string Unit
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.UnitName( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string Extentions
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.Extension( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		#endregion


		#region METROPOLITAN/PROVINCE
		//___________________________________________________________________________________________________________________________________________
		public string Metropolitan
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.Metropolitan( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string ProvinceName
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.ProvinceName( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		//___________________________________________________________________________________________________________________________________________
		public string ProvinceAbbrev
		{
			set
			{
				Dictionary<int, BASE_ROW> base_rows = new LIKE.ProvinceAbbreviation( value ).Execute;
				DisplayAddresses( base_rows );
			}
		}
		#endregion
		*/
	}
}
