# Lab 01 — From OOP to Visual Programming
جامعة إب — المستوى الثاني — 120 دقيقة

[المحاضرة التفاعلية](https://qaidsaher.github.io/Visual-Programming-1/labs/lab-01/) · [تمارين الطالب](exercises/student.md) · [كود المشروع](source-code/CalculatorDemo/) 

## من OOP إلى الواجهة
الزر كائن من Button. الخصائص تصف حالته، والدوال تنفذ أعمالاً، والأحداث تتيح الاشتراك في التفاعل. Form1 يرث من Form، ويحتوي عناصر الواجهة. الوراثة ليست الاحتواء.

```csharp
Button btnAdd = new Button();
btnAdd.Text = "Add";
btnAdd.Click += btnAdd_Click;
Controls.Add(btnAdd);
```
المقتطف داخل Form بعد تعريف المعالج. المصمم يولّد ما يشبه ذلك تلقائياً؛ لا تربط الحدث مرتين.

```mermaid
flowchart LR
    U[User] --> E[Click]
    E --> H[Event handler]
    H --> C[Calculation]
    C --> L[Label.Text]
```

## الملفات
Program.cs نقطة التشغيل وحلقة الرسائل؛ Form1.cs منطق ومعالجات؛ Form1.Designer.cs تهيئة الأدوات؛ partial يجمع أجزاء الفئة نفسها. Constructor يستدعي InitializeComponent.

## الأدوات
Label للعرض، TextBox للإدخال النصي، Button للأمر. Name اسم الأداة، Text النص المعروض، Enabled التفعيل، Visible الظهور. Clear وFocus دوال. Click وTextChanged أحداث.

## التطبيق
```csharp
private void btnAdd_Click(object sender, EventArgs e)
{
    double x = Convert.ToDouble(txtFirst.Text);
    double y = Convert.ToDouble(txtSecond.Text);
    lblResult.Text = (x + y).ToString();
}
```
غيّر العملية إلى - و* و/. اختبر الأعداد السالبة والكسور والصفر. القسمة على صفر مع double قد تنتج Infinity أو NaN. النص الخاطئ قد يسبب FormatException. هذا نموذج تأسيسي غير محمي، وLab 02 يقدم TryParse.

## Debugging
F9 breakpoint، F10 Step Over، Locals لفحص المتغيرات. توقع الناتج قبل التشغيل.

## التدرج
- أساسي: أربع عمليات بأسماء واضحة.
- متوسط: Clear وFocus ومنع القسمة على صفر.
- متقدم: فصل CalculatorService عن الفورم وإعادة استخدامها.

راجع [Microsoft Learn](https://learn.microsoft.com/dotnet/desktop/winforms/).

## أسئلة جوهرية
- لماذا تغيير Text لا يغير Name؟ لأن النص المعروض مستقل عن اسم الأداة.
- لماذا a وb يتغيران معاً إذا كان b = a؟ لأنهما يشيران إلى الكائن نفسه.
- كيف تعمل حلقة الرسائل؟ تنتظر وتعالج رسائل الواجهة وتستدعي المعالجات عند الأحداث المرتبطة.
- لماذا 7 / 2 يختلف عن 7.0 / 2؟ الأولى قسمة صحيحة والثانية عائمة.
- لماذا نفصل CalculatorService؟ لتسهيل إعادة الاستخدام والاختبار دون الواجهة.

## تحديث الاستوديو
مختبر Designer/Code/Runtime و12 سؤالاً تفاعلياً؛ وضع العرض يتيح التنقل بالأيقونات والأسهم وPageUp/PageDown واختيار القسم. المحاكاة لا تجمع C# فعلياً.
