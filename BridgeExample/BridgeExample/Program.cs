using BridgeExample.Enchantments;
using BridgeExample.Weapons;

WeaponBase weapon = new Sword();

weapon.Enchantment = new FireEnchantment();
weapon.Wield();

weapon.Enchantment = new IceEnchantment();
weapon.Wield();

weapon = new Bow();

weapon.Enchantment = new FireEnchantment();
weapon.Wield();

weapon.Enchantment = new IceEnchantment();
weapon.Wield();