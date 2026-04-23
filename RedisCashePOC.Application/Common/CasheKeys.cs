namespace RedisCashePOC.Application.Common
{
    public static class CasheKeys
    {
        public static string Product(int id) => $"product:{id}";
        public static string ProductList() => "product:list";
        public static string ProductPattern() => "product:*";
    }
}
