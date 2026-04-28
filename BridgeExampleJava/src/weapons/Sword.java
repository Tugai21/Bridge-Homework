package weapons;

import enchantments.IEnchantment;

public class Sword extends WeaponBase{
    @Override
    public void wield() {
        System.out.println("Swinging sword");
        super.wield();
    }
}
