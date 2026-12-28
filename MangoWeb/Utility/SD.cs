namespace Mango.Web.Utility
{
    public static class SD // Static Details
    {
        public static string CouponAPIBase { get; set; } 


        public enum ApiType
        {
            GET,
            POST,
            PUT,
            DELETE
        }

        public enum ContentType
        {
            Json,
            MultipartFormData
        }

    }
}
