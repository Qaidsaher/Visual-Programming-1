# Visual Programming 1 | جامعة إب

منصة المعامل التفاعلية — المستوى الرابع، علوم الحاسوب وتقنية المعلومات.

## المعامل
- [Lab 01 — From OOP to Windows Forms](labs/lab-01/README.md)
- [الموقع التعليمي](https://qaidsaher.github.io/Visual-Programming-1/)

## تشغيل محلي
يتطلب Node.js. نفّذ `npm install` ثم `npm run build` وافتح `index.html` في المتصفح. بعد البناء لا يحتاج الموقع إلى الإنترنت. جميع المحاكاة تعليمية بـ JavaScript ولا تنفذ C# فعلياً.

## النشر
في Settings → Pages → Source اختر GitHub Actions. شغّل workflow النشر من Actions إذا لزم.
إن لم يتوفر workflow: نفّذ البناء محلياً، ارفع shared/css/tailwind.css، ثم اختر Deploy from a branch → main → /(root).

## الهيكل
كل معمل مستقل في labs/lab-XX ويحتوي الشرح، التفاعل، الرسومات، التمارين والأكواد. لا ترفع بيانات الطلاب أو درجاتهم إلى المستودع العام.
