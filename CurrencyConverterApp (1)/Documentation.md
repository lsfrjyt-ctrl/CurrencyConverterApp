# التوثيق البرمجي — نظام تحويل العملات (Currency Converter Application)

## 1. نظرة عامة
تطبيق مكتبي بلغة **C# Windows Forms (.NET Framework 4.7.2)** لإدارة أسعار صرف العملات اليومية المخزنة في ملفات JSON، وتحويل العملات، وحفظ الأزواج المفضلة مؤقتاً، وتحليل تغير الأسعار تاريخياً مقابل الدولار الأمريكي.

## 2. الأصناف (Classes) ومبادئ البرمجة الكائنية (OOP)
- **التغليف (Encapsulation)**:
  - `ExchangeRateDay`: يغلف الحقول `_date` و`_baseCurrency` و`_rates` مع التحقق من أن العملة المرجعية هي `USD` بسعر `1.0` وأن جميع الأسعار موجبة.
  - `UserAccount`: يغلف بيانات الدخول مع دالة `VerifyCredentials`.
- **التجريد (Abstraction)**:
  - `RateDataLoader`: صنف مجرد يحدد العقد الأساسي لقراءة ملفات الأسعار عبر `LoadFromFile(string filePath)`.
- **الوراثة (Inheritance)**:
  - `JsonRateLoader : RateDataLoader`: يرث الصنف المجرد لتنفيذ قراءة ملفات JSON.
  - `BaseRtlForm : Form`: نافذة أساسية توحّد اتجاه العرض العربي (`RightToLeft = Yes`) والألوان والخطوط لجميع النوافذ.
- **تعدد الأشكال (Polymorphism)** و **الواجهات (Interfaces)**:
  - `IAuthService` (`AuthService`)
  - `IRateRepository` (`RateArchiveService`)
  - `ICurrencyConverter` (`CurrencyConverterService`)
  - `IFavoritesManager` (`FavoritesService`)
  - إعادة تعريف `LoadFromFile` و`LoaderDescription` في `JsonRateLoader`.

## 3. تراكيب البيانات المستخدمة (Data Structures)
- `Dictionary<string, decimal>`: لتخزين أسعار العملات اليومية داخل `ExchangeRateDay`.
- `SortedList<DateTime, ExchangeRateDay>`: لأرشيف الأيام مرتباً زمنياً داخل `RateArchiveService`.
- `List<Tuple<string, string>>`: لتخزين أزواج العملات المفضلة مؤقتاً في الذاكرة فقط داخل `FavoritesService`.
- `List<CurrencyRateRow>` و`List<HistoricalPoint>`: لتغذية `DataGridView` والرسم البياني `Chart`.

## 4. حالات الاختبار (Test Cases)
1. **تسجيل الدخول**: الدخول بـ `Admin / 123` يفتح الشاشة الرئيسية؛ إدخال كلمة مرور خاطئة يظهر رسالة تحذير ويمسح حقل كلمة المرور.
2. **أسعار العملات**: اختيار `2026-12-01` ثم `2026-12-05` يغيّر سعر `ILS` من `3.2482` إلى `3.2839` مع عرض 11 عملة.
3. **تحويل العملات**: تحويل `100 USD` إلى `ILS` في `2026-12-05` يعطي `328.3900 ILS`.
4. **المفضلة**: إضافة `USD -> ILS` مرتين يحفظ صفاً واحداً فقط؛ النقر المزدوج يفتح التحويل بالزوج الصحيح.
5. **التحليل التاريخي**: اختيار `ILS` من `2026-12-01` إلى `2026-12-05` يعرض 5 نقاط وأعلى سعر `3.2904`.

## 5. المصادر التعليمية
- Microsoft Learn: `System.Web.Script.Serialization.JavaScriptSerializer`
- Microsoft Learn: `System.Windows.Forms.DataGridView` & `CellDoubleClick`
- Microsoft Learn: `System.Windows.Forms.DataVisualization.Charting.Chart`
- Microsoft Learn: `SortedList<TKey, TValue>` & `Tuple<T1, T2>`
