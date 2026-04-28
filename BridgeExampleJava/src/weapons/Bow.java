package weapons;

public class Bow extends WeaponBase{
    @Override
    public void wield() {
        System.out.println("Shooting arrow");
        super.wield();
    }
}
