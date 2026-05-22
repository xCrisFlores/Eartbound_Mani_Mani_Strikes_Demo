public class GiftshPickup : PickupBase
{
    protected override void Desbloquear(NessStats ness) => ness.giftsh = true;
    protected override string Nombre() => "Brazalete de Plata";
    protected override bool isTrash() => false;
}