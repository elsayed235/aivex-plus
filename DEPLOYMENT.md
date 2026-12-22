<div dir="rtl">

# رفع موقع Aivex Plus على السيرفر

مشروع واحد فيه الموقع والداشبورد. قاعدة البيانات SQLite (ملف واحد)، فمفيش سيرفر داتابيز يتسطّب ولا connection string. أول تشغيل بيعمل الجداول ويحط محتوى الموقع كله وحساب الأدمن لوحده.

اختار طريقة واحدة: **لينكس (VPS)** أو **ويندوز (IIS / Plesk)**.

## أ) لينكس: Ubuntu 24.04 أو 22.04

### 1. البرامج

على Ubuntu 22.04 بس، شغّل ده الأول:

</div>

```bash
sudo add-apt-repository ppa:dotnet/backports
```

<div dir="rtl">

وبعدها على الاتنين:

</div>

```bash
sudo apt-get update
sudo apt-get install -y dotnet-sdk-10.0 git nginx sqlite3 curl certbot python3-certbot-nginx
```

<div dir="rtl">

### 2. الكود والإعدادات

</div>

```bash
sudo mkdir -p /opt/aivex
sudo git clone https://github.com/elsayed235/aivex-plus.git /opt/aivex/src
sudo install -m 600 /opt/aivex/src/deploy/aivex.env.example /etc/aivex.env
sudo nano /etc/aivex.env
sudo cp /opt/aivex/src/deploy/aivex.service /etc/systemd/system/
sudo systemctl daemon-reload
sudo systemctl enable aivex
```

<div dir="rtl">

في `/etc/aivex.env` اكتب إيميل وكلمة مرور أول أدمن. كلمة المرور 10 حروف أو أكتر، وفيها حروف إنجليزي صغيرة وأرقام.

### 3. التشغيل

</div>

```bash
sudo bash /opt/aivex/src/deploy/update.sh
```

<div dir="rtl">

لازم يطلع في الآخر `Done. The site is running.`

### 4. الدومين و HTTPS

وجّه الدومين على IP السيرفر، وبعدها:

</div>

```bash
sudo cp /opt/aivex/src/deploy/nginx.conf /etc/nginx/sites-available/aivex
sudo nano /etc/nginx/sites-available/aivex
sudo ln -s /etc/nginx/sites-available/aivex /etc/nginx/sites-enabled/
sudo nginx -t && sudo systemctl reload nginx
sudo certbot --nginx
```

<div dir="rtl">

في خطوة `nano` غيّر `example.com` للدومين الحقيقي.

### 5. بعد أول دخول

ادخل على `/admin`، غيّر كلمة المرور من الداشبورد، وبعدها امسح القيمتين من `/etc/aivex.env`. بيتستخدموا مرة واحدة بس.

### 6. نسخة احتياطية كل يوم

</div>

```bash
echo '0 3 * * * root bash /opt/aivex/src/deploy/backup.sh' | sudo tee /etc/cron.d/aivex-backup
```

<div dir="rtl">

النسخ في `/var/backups/aivex`، وبيفضل آخر 14 نسخة. انقل نسخة بره السيرفر كل فترة. لو إيميل التنبيهات متظبط، النسخة فيها كلمة مروره مشفّرة ومعاها مفتاح فكها، فاحفظها في مكان خاص.

### أي تحديث بعد كده

</div>

```bash
sudo bash /opt/aivex/src/deploy/update.sh
```

<div dir="rtl">

بيسحب آخر كود، ياخد نسخة احتياطية، ويبدّل النسخة. لو الجديدة مشتغلتش بيرجّع القديمة. محتوى الداشبورد والصور مش بيتلمسوا.

### استرجاع نسخة احتياطية

ده بيستبدل المحتوى الموجود، فخد نسخة منه الأول:

</div>

```bash
sudo bash /opt/aivex/src/deploy/backup.sh
sudo systemctl stop aivex
sudo rm -f /var/lib/aivex/aivex.db-wal /var/lib/aivex/aivex.db-shm
sudo tar -xzf /var/backups/aivex/aivex-DATE.tar.gz -C /var/lib/aivex
sudo chown -R www-data:www-data /var/lib/aivex
sudo systemctl start aivex
```

<div dir="rtl">

### أماكن الحاجات

| المكان | فيه إيه |
| --- | --- |
| `/opt/aivex/src` | الكود من GitHub |
| `/opt/aivex/app` | النسخة الشغالة، بتتبدّل مع كل تحديث |
| `/var/lib/aivex` | **البيانات:** قاعدة البيانات والصور المرفوعة والمفاتيح |
| `/etc/aivex.env` | بيانات أول أدمن |

## ب) ويندوز: IIS أو Plesk

1. السيرفر محتاج **ASP.NET Core 10 Hosting Bundle**. لو استضافة مشتركة، اتأكد إنها بتدعم ‎.NET 10.
2. على جهاز عليه ‎.NET 10 SDK:

</div>

```bash
git clone https://github.com/elsayed235/aivex-plus.git
cd aivex-plus
dotnet publish AivexPlus.Web -c Release -o publish
```

<div dir="rtl">

3. ارفع **محتويات** فولدر `publish` لجذر الموقع (`httpdocs` أو `wwwroot`). ملف `web.config` بيطلع جواه جاهز.
4. خلّي الـ Application Pool على **No Managed Code**، واديله صلاحية كتابة على فولدر `App_Data` جوه الموقع (اعمله لو مش موجود).
5. ضيف متغيّرين بيئة من إعدادات الموقع: `Admin__Email` و `Admin__Password`. شغّل الموقع، ادخل على `/admin`، غيّر كلمة المرور، وبعدها امسحهم.
6. فعّل شهادة SSL.

**في أي تحديث:** وقّف الموقع، ارفع الملفات الجديدة فوق القديمة، و**متمسحش `App_Data`**. فيه كل المحتوى والصور. خد منه نسخة قبلها والموقع واقف.

## قبل ما تسلّم

- [ ] الموقع بيفتح بـ https، والـ http بيتحوّل عليه
- [ ] `/en` و `/ar` شغالين
- [ ] الدخول على `/admin` شغال، وكلمة المرور اتغيّرت
- [ ] رفع صورة من الداشبورد شغال
- [ ] طلب سعر تجريبي من الموقع وصل الداشبورد
- [ ] إيميل التنبيهات اتظبط من الداشبورد واتجرّب
- [ ] أول نسخة احتياطية اتاخدت

## لو حاجة مشتغلتش

| المشكلة | السبب والحل |
| --- | --- |
| الموقع مش بيقوم | لينكس: `journalctl -u aivex -n 50`. ويندوز: Event Viewer، أو `stdoutLogEnabled="true"` في `web.config` بعد ما تعمل فولدر `logs` |
| مفيش حساب يدخل | المتغيّرات فاضية أو كلمة المرور ضعيفة، والسبب مكتوب في اللوج. ظبّطها وأعد التشغيل |
| رفع الصور بيرجّع 413 | `client_max_body_size` ناقصة في nginx |
| 502 من nginx | الخدمة واقفة: `systemctl status aivex` |

الموقع معمول لنسخة واحدة شغالة. متشغّلش نسختين على نفس البيانات.

</div>
