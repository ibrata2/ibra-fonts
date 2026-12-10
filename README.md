<p align="center"><img src="assets/ibrafont-256.png" width="120" alt="IBRA FONT DOCTOR"></p>

# IBRA FONT DOCTOR — طبيب الخطوط

برنامج متخصص بالخطوط لـ Windows، بواجهة عربية (من اليمين لليسار) وإنجليزية كاملة.
**برمجة وتطوير ابراهيم الخزرجي** — [موقع برامجي](https://ibraprogram.netlify.app/) · [Telegram](https://t.me/ibraprogram) · [TikTok](https://www.tiktok.com/@ibraprogram)

## التحميل
آخر إصدار: **[IBRA-Font-Doctor-Setup.exe](https://github.com/ibrata2/ibra-fonts/releases/latest/download/IBRA-Font-Doctor-Setup.exe)**
أو النسخة المحمولة: **[IBRA-Font-Doctor-Portable-x64.zip](https://github.com/ibrata2/ibra-fonts/releases/latest/download/IBRA-Font-Doctor-Portable-x64.zip)**
(إذا ظهر تحذير Windows: More info ← Run anyway)

## المميزات
- **فحص كل الخطوط** (لكل المستخدمين ولحسابك) بمحلل OpenType داخل البرنامج: الخطوط **التالفة**، **المكررة**، **تسجيلات الريجستري المعطوبة**، وخطوط Type 1.
- **دعم العربية والإنجليزية**: الحروف، گ چ پ ژ ڤ، التشكيل، الأرقام، وقواعد الوصل، مع **اختبار حي** للاتصال والاتجاه.
- **تحويل الخطوط العربية القديمة** (FS_ و MCS و Al-Hadith وأمثالها) إلى Unicode لتشتغل في Photoshop الحديث: وصل الحروف، لام ألف، تموضع التشكيل، مع الحفاظ على الشكل والاسم.
- **تشخيص Photoshop**: الإصدارات المثبتة، تفريغ ذاكرة الخطوط (CT Font Cache)، وخطوات World-Ready Layout.
- **المكرر بالشكل**: يقارن رسم الحروف نفسه، مع «دمج» أو «حذف».
- **نسخ الخطوط لحاسبة ثانية**: ملف ZIP واحد مع «تثبيت الخطوط» بضغطة واحدة.
- **خطوط موثوقة**: 32 خطاً عربياً من Google Fonts مع التحقق من الرخصة.
- **السجل والنسخ الاحتياطية**: نسخة قبل كل إصلاح، وتراجع، وتقارير HTML.

## البناء
كل دفع (push) إلى `main` يشغّل الاختبارات، ويبني البرنامج على Windows، ويشغّل فحصاً ذاتياً، ويبني المثبّت، وينشر إصداراً جديداً.

على جهازك: ثبّت .NET 10 SDK و Inno Setup 6 ثم `BUILD-ON-WINDOWS.ps1`. الاختبارات: `tests/run.sh`.

النسخة القديمة من هذا المستودع محفوظة في فرع `old-version`.
