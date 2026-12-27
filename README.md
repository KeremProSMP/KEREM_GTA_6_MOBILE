# KEREM GTA 6 MOBILE — Unity başlangıç projesi

Bu depo, özgün ve GTA tarzından esinlenen üçüncü şahıs açık dünya mobil oyun prototipidir. GTA VI'nın resmi oyunu veya varlıkları değildir.

## Gereksinimler
- Unity 2022.3 LTS veya Unity 6
- Android Build Support (SDK, NDK, OpenJDK)
- Android cihaz / emülatör

## İlk sahneyi oluşturma
1. Projeyi Unity Hub ile aç.
2. `Assets/Scripts/Editor/ProjectBootstrap.cs` dosyasının derlenmesini bekle.
3. Menüden **Kerem Game > Create Playable City Scene** seç.
4. Oluşan `Assets/Scenes/Main.unity` sahnesini aç.
5. Build Settings > Android > Switch Platform > Build.

## Kontroller
- Sol sanal joystick: hareket
- Sağ ekrana sürükleme: kamera
- Ekrandaki araç düğmesi: araca bin / in
- Koşma düğmesi: hızlı hareket

## GitHub Actions APK derlemesi
`.github/workflows/android-apk.yml` Unity Builder kullanır. Depo ayarlarında Actions secrets olarak
`UNITY_LICENSE`, `UNITY_EMAIL` ve `UNITY_PASSWORD` tanımlanmadan Unity lisanslı derleme yapılamaz.
Workflow çalışırsa APK, Actions çalışmasının **Artifacts** bölümüne yüklenir.

Bu depo henüz tamamlanmış, büyük ölçekli bir açık dünya oyunu değildir; sahne ve sistemleri geliştirmek için oynanabilir prototip temelidir.
