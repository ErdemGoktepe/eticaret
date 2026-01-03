using System.Text.Json;

namespace ECommerceApp.Helpers
{
    /// <summary>
    /// Session'da karmaşık nesneleri (List, Object) saklamak için yardımcı sınıf
    /// JSON serileştirme kullanır
    /// </summary>
    public static class SessionExtensions
    {
        /// <summary>
        /// Nesneyi JSON formatında Session'a kaydeder
        /// </summary>
        public static void SetObject<T>(this ISession session, string key, T value)
        {
            var json = JsonSerializer.Serialize(value);
            session.SetString(key, json);
        }

        /// <summary>
        /// Session'dan JSON formatındaki nesneyi okur
        /// </summary>
        public static T? GetObject<T>(this ISession session, string key)
        {
            var json = session.GetString(key);
            if (string.IsNullOrEmpty(json))
            {
                return default;
            }
            return JsonSerializer.Deserialize<T>(json);
        }
    }

    /// <summary>
    /// Session key sabitleri
    /// </summary>
    public static class SessionKeys
    {
        public const string UserId = "UserId";
        public const string UserName = "UserName";
        public const string UserEmail = "UserEmail";
        public const string UserRole = "UserRole";
        public const string Cart = "Cart";
    }
}
