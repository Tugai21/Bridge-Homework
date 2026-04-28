package enchantments;

public class FireEnchantment implements IEnchantment {
    @Override
    public void applyEffect() {
        System.out.println("Applying fire damage.");
    }
}
