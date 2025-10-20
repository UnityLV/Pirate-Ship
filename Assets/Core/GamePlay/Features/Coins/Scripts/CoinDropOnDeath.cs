public class CoinDropOnDeath : CoinDropSource, IDeadCallbackReceiver
{
    public void OnDead()
    {
        Drop();
    }
}