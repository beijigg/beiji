namespace game
{
    public class SKUDetail
    {
        public string productId;
        public string ProdKey;
        public string ProdID;
        public string title;
        public string price;
        public string ProdPriceStr;
        public string localeCurrencySymbol;
        public string price_currency_code;
        public float ProdPrice;
    }

    public class PaymentInfo
    {
        public bool isSuccess;
        public bool isSuccessFromSdk;
        public string code;
        public string msg;
        public string orderId;

        public bool Check(string orderId, string productId)
        {
            return true;
        }
    }
}
