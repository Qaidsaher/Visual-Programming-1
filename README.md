# Visual Programming 1 — جامعة إب
منهج إلكتروني تفاعلي للمستوى الثاني — CS & IT.

- [الموقع](https://qaidsaher.github.io/Visual-Programming-1/)
- [Lab 01](labs/lab-01/README.md)
- [إدارة التصميم والنشر](docs/platform-guide.md)

## النشر دون Workflow مخصص
Settings → Pages → Deploy from a branch → main → /(root) → Save.
ملف .nojekyll موجود وCSS مبني مسبقاً. GitHub قد يشغّل آلية Pages الداخلية للنشر، ولكن لا حاجة إلى workflow مخصص أو npm في الاستضافة.

## التشغيل محلياً
نزّل المستودع وافتح index.html. لا يلزم الإنترنت للمحتوى التفاعلي الأساسي؛ الروابط الخارجية تحتاج اتصالاً.
Tailwind CSS v4.1.10: ملف utilities مبني مسبقاً في shared/css/tailwind.css. إذا غيرت utility classes نفّذ npm install ثم npm run build محلياً وارفع CSS الناتج. لا حاجة إلى CDN.
الإعدادات المركزية: shared/js/theme-config.js وshared/css/theme.css؛ لا توجد لوحة ثيم للطلاب. جميع المعامل مستقلة تحت labs/.
المحاكاة تعليمية، وليست تنفيذ C# فعلياً. لا تنشر بيانات الطلاب أو درجاتهم في المستودع العام.

- [Lab 02 — تطبيقات آمنة وتفاعلية](labs/lab-02/README.md)

- [استضافة مستقلة واختبار الوصول](docs/deployment.md)
