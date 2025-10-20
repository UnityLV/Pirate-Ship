public class CoinDropOnDisable : CoinDropSource
{
    public void OnDisable()
    {
        Drop();
    }
}