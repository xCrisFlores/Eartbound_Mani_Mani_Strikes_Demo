public class GiftmoonsidePickup : PickupBase
{
    protected override void Desbloquear(NessStats ness) => ness.giftmoon = true;
    protected override string Nombre() => "Pendiente de la noche";
    protected override bool isTrash() => false;
}