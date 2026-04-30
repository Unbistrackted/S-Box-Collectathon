using Sandbox;
using Sandbox.Enums;

public abstract class ItemBase : Component, Component.ITriggerListener
{
	public abstract ItemType Type { get; }

	[Property]
	private BoxCollider _collider;

	protected override void OnUpdate()
	{

	}

	public void OnTriggerEnter( GameObject other )
	{
		if ( other.GetComponent<InventoryBase>() is { } inventory )
		{
			inventory.AddItem(this);
			DestroyGameObject();
		}
	}
}
