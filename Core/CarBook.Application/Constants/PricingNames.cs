namespace CarBook.Application.Constants
{
    // Fiyat tiplerinin adları tek yerde dursun diye eklendi.
    // Önceden bazı yerlerde id (PricingID == 2), bazı yerlerde "Günlük" metni elle yazılıydı;
    // id'ye bağlı olan yerler başka veritabanında yanlış sonuç veriyordu.
    // Pricings tablosundaki Name değerleri bunlarla birebir aynı olmalı.
    public static class PricingNames
    {
        public const string Daily = "Günlük";
        public const string Weekly = "Haftalık";
        public const string Monthly = "Aylık";
    }
}
