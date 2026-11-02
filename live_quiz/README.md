# Proje nasil calistirilir

proje git clone ile klonlandiktan sonra Vs Code, Visual Studio veya herhangi
bir c# IDE ile acilir 

daha sonra bir terminal penceresi acilarak ``` dotnet restore ``` komutu calistirilir 

``` dotnet restore ``` komutunun calistirilabilmesi icin onceden dotnet sdk ve dotnet runtime
kurulumlarinin yapilmis olmasi gerekmektedir. 

onerilen dotnet surumu : ``` 9.0.318 ``` dir.

restore komutu calistirildiktan sonra veritabani baglanti bilgilerini
kendi bilgisayariniza gore ayarlamaniz gerekmektedir. <br>

veritabani baglanti bilgileri : ``` appsettings.json ``` dosyasi icerisindedir.
projede karar verilen veritabani sorgu dili ``` postgresql ``` oldugu icin 
bilgisayarinizda postgresql kurulu olmasi gerekmektedir. 

veritabani baglanti bilgileri duzenlendikten sonra terminalde ``` dotnet ef database update``` veya package manager console uzerinde
``` Update Database ``` komutu calistirilmalidir. 

veritabani olusturulduktan sonra proje calistirilabilir olacaktir. 

projeyi calistirdiktan sonra tarayicida ``` http://localhost:5249/swagger ``` adresine eriserek
swagger arayuzune erismis olacaksiniz. 