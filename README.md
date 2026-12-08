# Object-Oriented-Programming-Lab-Course

## HAFTA 3
CihazYoneticisi neden oluşturuldu?
- Cihaz listesini tutma ve cihazlar üzerindeki tüm eylemleri (ekleme, bulma, listeleme, açma, kapatma, ayarlama) düzenli bir şekilde toplamak için.
CihazYoneticisi neden doğrudan KonsolBildirimServisi'ne bağlı değildir?
- İleride SMS ve E-posta gibi farklı bildirim yöntemlerini ekleyebilmek için.
Bildirim servisi neden constructor üzerinden verilmektedir?
- Dışarıdan kolayca bir IBildirimServisi uygulamasının verilebilmesi için.
Kullanılan SOLID prensipleri ve kullanım amaçları:
S prensibi: Cihaz alt sınıfları sadece kendi durum/davranışlarını, KonsolBildirimServisi sadece bildirim yazdırmayı, CihazYoneticisi ise sadece cihaz yönetimini üstlenir yani bir sınıfa gereğinden fazla özellik yüklemedik.
O prensibi: Sisteme yeni bir bildirim türü veya yeni bir cihaz eklenmek istendiğinde direkt yeni sınıf eklenebilir.
I prensibi: Ayarlanabilme özelliği tüm cihazlara zorunlu tutulmayıp IAyarlanabilir arayüzüyle ayrıldı, aynı şekilde bildirim serviside IBildirimServisi olarak ayrıldı.
D prensibi: CihazYoneticisi sınıfı, KonsolBildirimServisi sınıfına değil, abstract olan IBildirimServisi arayüzüne bağımlı.
