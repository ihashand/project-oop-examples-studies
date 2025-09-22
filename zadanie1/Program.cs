using System;

public enum WeaponType
{
	sword,
	bow,
	magic
}

public abstract class Hero
{
	private string name = "";
	private float strength;
	private float velocity;
	private Backpack backpack;

	public Hero(Backpack _backpack)
	{
		this.backpack = new Backpack(_backpack);
	}

	public abstract void atack();
	public abstract void defend();

	public virtual Backpack openBackpack()
	{
		return backpack;
	}
}

public class Wizard : Hero
{
	public Wizard(Backpack _backpack) : base(_backpack)
	{
	}

	public override void atack()
	{
		Console.WriteLine("\r\nCast spell");
	}

    public override void defend()
    {
		Console.WriteLine("Defend with spell\r\n");
	}
}

public class Knight : Hero
{
	public Knight(Backpack _backpack) : base(_backpack)
	{
	}

	public override void atack()
	{
		Console.WriteLine("\r\nAtack with sword");
	}

    public override void defend()
    {
		Console.WriteLine("Defend with shield\r\n");
	}
}

public class Archer : Hero
{
	public Archer(Backpack _backpack) : base(_backpack)
	{
	}

	public override void atack()
	{
		Console.WriteLine("\r\nAtack with bow");
	}

	public override void defend()
	{
		Console.WriteLine("Defend behind wall\r\n");
	}
}

public class Backpack
{
	private Item backpackContent;
    private Backpack backpack;

    public Backpack()
    {
    }

    public Backpack(Backpack _backpack)
    {
        this.backpack = _backpack;
    }

    public void addItem(Item obj)
	{
		Console.WriteLine("Item add");
	}

	public void deleteItem(int _id)
	{
		Console.WriteLine("Item deleted");
	}

	public Item getItem(int _id)
	{
		Console.WriteLine("Get item");
		return null;
	}
}

public class Item
{
	public int id;

	public Item(int _id)
	{
		this.id = _id;
	}

	public int getId()
	{
		return id;
	}
}

public class Weapon : Item
{
	private float dmg;
	private WeaponType id;

	public Weapon(int _id) : base(_id)
	{
	}
}

public class MagicWeapon : Weapon
{
	public MagicWeapon(int _id) : base(_id)
	{
	}
}

public class Sword : Weapon
{
	public Sword(int _id) : base(_id)
	{
	}
}

public class Bow : Weapon
{
	public Bow(int _id) : base(_id)
	{
	}
}

public class Program
{
	public static void Main(string[] args)
	{
		Item firstItem = new Sword(0);
		Item secondItem = new MagicWeapon(0);
		Item thirdItem = new Bow(0);

		Backpack firstBackpack = new Backpack();
		Backpack secondBackpack = new Backpack();
		Backpack thirdBackpack = new Backpack();

		Hero firstHero = new Knight(firstBackpack);
		Hero secondHero = new Wizard(secondBackpack);
		Hero thirdHero = new Archer(thirdBackpack);

		firstHero.atack();
		firstHero.defend();
		firstHero.openBackpack().addItem(firstItem);
		firstHero.openBackpack().deleteItem(firstItem.id);
		firstHero.openBackpack().getItem(firstItem.id);

		secondHero.atack();
		secondHero.defend();
		secondHero.openBackpack().addItem(secondItem);
		secondHero.openBackpack().deleteItem(secondItem.id);
		secondHero.openBackpack().getItem(secondItem.id);

		thirdHero.atack();
		thirdHero.defend();
		thirdHero.openBackpack().addItem(thirdItem);
		thirdHero.openBackpack().deleteItem(thirdItem.id);
		thirdHero.openBackpack().getItem(thirdItem.id);

		Console.ReadKey();
	}
}