using Infrastructure.UserFolder;
using Microsoft.AspNetCore.Identity;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Text;

namespace WebApiProject.Services.UsernameGeneratorService
{
    public class UsernameGenerator :IUsernameGenerator
    {
        public UserManager<ModelUser> _userManager { get; }

        public UsernameGenerator(UserManager<ModelUser> userManager)
        {
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
        }

        /// <summary>
        /// Public entry: يولد اسم مستخدم فريد وصالح، أو يعيد اسم افتراضي إذا لزم.
        /// </summary>
        public async Task<string> GenerateUniqueUserNameAsync(string firstName)
        {
            // تأمين قيمة
            firstName = (firstName ?? string.Empty).Trim();

            // قاعدة مرشحة أولية مبسطة
            string baseCandidate = CreateBaseCandidate(firstName);

            // لو القاعدة الناتجة قصيرة جداً، اعطِ بديل "user" مع جزء مميز
            if (string.IsNullOrEmpty(baseCandidate) || baseCandidate.Length < 3)
            {
                baseCandidate = $"user{GetShortUniqueSuffix()}";
            }

            // نولد مرشحات مع إضافة أرقام إذا لزم
            string candidate = baseCandidate;
            int attempt = 0;
            var rnd = new Random();

            while (true)
            {
                // تحقق من صلاحية الحروف بالنسبة لإعدادات Identity (إذا متوفر)
                if (!IsAllowedByIdentityOptions(candidate))
                {
                    // إذا لم يكن مسموحاً شكل الاسم حسب إعدادات Identity، حاول تعديل القاعدة:
                    candidate = RemoveDisallowedChars(candidate);
                    if (string.IsNullOrEmpty(candidate))
                        candidate = $"user{GetShortUniqueSuffix()}";
                }

                // تحقق من الوجود في قاعدة البيانات
                var exists = await _userManager.FindByNameAsync(candidate);
                if (exists == null)
                {
                    // تبقى خطوة أخيرة: (اختياري) يمكنك أيضاً تشغيل validators هنا إذا أردت
                    return candidate;
                }

                // إن وجد - جرب suffix رقمية متزايدة أو عشوائية بعد محاولات
                attempt++;
                if (attempt <= 10)
                {
                    candidate = $"{baseCandidate}{attempt}";
                }
                else
                {
                    // بعد الكثير من المحاولات، نضيف طابع زمني + رقم عشوائي لضمان التفرد
                    candidate = $"{baseCandidate}{DateTime.UtcNow:yyMMddHHmmss}{rnd.Next(10, 99)}";
                }
            }
        }

        // ---------- دوال مساعدة ----------

        /// <summary>
        /// يبني اسم أساس من الاسم الأول: يزيل التشكيل، يحافظ على الأحرف ASCII/أرقام إن أمكن،
        /// يحول الحروف للمخفضة، يبدّل المسافات بـ '.' .
        /// </summary>
        private string CreateBaseCandidate(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;

            // 1. إزالة التشكيل (diacritics) مثل الحركات العربية (إن وجدت)
            string normalized = RemoveDiacritics(input);

            // 2. استبدال المسافات ببنقط
            normalized = Regex.Replace(normalized, @"\s+", ".");

            // 3. نحتفظ فقط بالحروف والأرقام والرموز المقبولة الشائعة (قبل التحقق النهائي)
            //    هذا يسمح بالحروف اللاتينية والأرقام و . _ -
            var kept = Regex.Replace(normalized.ToLowerInvariant(), @"[^a-z0-9\._\-]", string.Empty);

            // 4. تقليم الأطراف وقطع الطول المبالغ فيه
            kept = kept.Trim('.', '_', '-');
            if (kept.Length > 30) kept = kept.Substring(0, 30);

            return kept;
        }

        /// <summary>
        /// يزيل الحركات/العلامات النحوية من النص (مثال: removes accents, Arabic diacritics).
        /// </summary>
        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var formD = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(ch);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        /// <summary>
        /// يُرجع جزء مميز قصير (مثلاً من الوقت) لاستخدامه في fallback.
        /// </summary>
        private string GetShortUniqueSuffix()
        {
            return DateTime.UtcNow.ToString("HHmmss");
        }

        /// <summary>
        /// يراجع إعدادات Identity (AllowedUserNameCharacters) إن أمكن للتأكد من أن الاسم المولد مسموح به.
        /// </summary>
        private bool IsAllowedByIdentityOptions(string candidate)
        {
            try
            {
                var allowed = _userManager.Options?.User?.AllowedUserNameCharacters;
                if (string.IsNullOrEmpty(allowed)) return true; // إن لم يُحدد، نفترض مسموح
                var pattern = $"^[{Regex.Escape(allowed)}]+$";
                return Regex.IsMatch(candidate, pattern);
            }
            catch
            {
                // في حال أي خطأ في الوصول لإعدادات، نعتبره مسموحاً مؤقتًا
                return true;
            }
        }

        /// <summary>
        /// يزيل الأحرف التي لا تتطابق مع AllowedUserNameCharacters إن أمكن.
        /// إذا لم تتوفر إعدادات Identity فسنبقي الحروف ASCII الأساسية.
        /// </summary>
        private string RemoveDisallowedChars(string input)
        {
            try
            {
                var allowed = _userManager.Options?.User?.AllowedUserNameCharacters;
                if (string.IsNullOrEmpty(allowed))
                {
                    // لو لا توجد إعدادات، نمسح كل شيء غير ASCII letters/digits/._-
                    return Regex.Replace(input, @"[^a-z0-9\._\-]", string.Empty);
                }
                // بناء regex لعكس المجموعة المسموح بها
                var disallowedPattern = $"[^ {Regex.Escape(allowed)}]";
                return Regex.Replace(input, disallowedPattern, string.Empty);
            }
            catch
            {
                return Regex.Replace(input, @"[^a-z0-9\._\-]", string.Empty);
            }
        }
    }
}
