using System;
using Sandbox.Enums;

namespace Sandbox;

public class InventoryBase : Component
{
	private Dictionary<ItemType, int> Inventory = [];

	protected override void OnStart()
	{
		foreach ( ItemType type in Enum.GetValues( typeof(ItemType) ) )
		{
			Inventory.Add( type, 0 );
		}
	}

	public void AddItem( ItemBase item )
	{
		if ( item == null )
			return;
		
		Inventory[item.Type]++;
	}
}
