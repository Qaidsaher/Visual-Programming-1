# ورقة عمل Lab 01
**المدة:** 120 دقيقة — العمل فردياً ثم ثنائياً.
## الأساسي
1. أنشئ Windows Forms App بلغة C#.
2. أضف txtFirst وtxtSecond وlblResult وأزرار العمليات الأربع بأسماء btnAdd وbtnSubtract وbtnMultiply وbtnDivide.
3. اربط Click واستخدم Convert.ToDouble وToString.
4. اختبر 12 و4 لكل العمليات، و7/2، و-5+2.
5. اشرح ما يفعله InitializeComponent والفرق بين Name وText.
## المتوسط
أضف btnClear مع Clear وFocus، امنع القسمة على صفر، وأثبت ماذا يحدث عند إدخال abc (لا يلزم TryParse بعد).
## المتقدم
أنشئ CalculatorService، افصل الحساب عن UI، وجرب استدعاء Add من Console. اختبر القسمة على صفر.
## اختبار فردي
توقع قيمة x بعد Convert.ToDouble("12")، ونوع lblResult.Text. ما سبب عدم تنفيذ Click إذا لم يرتبط المعالج؟ اكتب عملية جديدة مثل باقي القسمة مع اختبار مناسب.
