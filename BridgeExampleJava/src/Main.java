import enchantments.*;
import weapons.*;

void main() {
    WeaponBase weapon = new Sword();

    weapon.setEnchantment(new FireEnchantment());
    weapon.wield();

    weapon.setEnchantment(new IceEnchantment());
    weapon.wield();

    weapon = new Bow();

    weapon.setEnchantment(new FireEnchantment());
    weapon.wield();

    weapon.setEnchantment(new IceEnchantment());
    weapon.wield();
    }