[English](README.md) · **Magyar**

# BSc-szakdolgozat: könyvesbolti rendszer

BSc-szakdolgozatom a Szegedi Tudományegyetemen, magyar nyelven, 2018–2019-ben készült. Címe: *Könyvesbolti rendszer elemzése, digitális alapokra helyezése, új implementáció készítése C# nyelven, SQL adatbázis felhasználásával*.

Ez a tároló a szakdolgozat dokumentumát, a forráskódot és a munka idejéből származó adatbázis-mentéseket tartalmazza. A beadott, csomagolt implementáció külön tárolóban van: **bsc-thesis-implementation** ([GitHub](https://github.com/bozsikarmand/bsc-thesis-implementation) · [GitLab](https://gitlab.com/bozsikarmand/bsc-thesis-implementation)).

## A dolgozat tartalma

- A jelenlegi könyvesbolti rendszer elemzése fizikai és logikai adatfolyam-diagramokkal.
- Az új rendszer tervezése SSADM-módszertannal: követelményspecifikáció, adatfolyam-diagramok, egyedmodell, egyed-kapcsolat diagram és annak relációsémája, normalizálás, egyed-esemény és szerep-funkció mátrix, táblatervek.
- Windows asztali alkalmazás megvalósítása, főbb komponensei és az adatbázis-elérés LINQ to SQL-lel.
- Tesztelés és továbbfejlesztési tervek.

## Az alkalmazás

WPF asztali alkalmazás vásárlóknak és adminisztrátoroknak.

- Töltőképernyő, belépés jogosultság-ellenőrzéssel, regisztráció, elfelejtett jelszó e-mailben, jelszómódosítás.
- Vásárlói oldal: felhasználói adatok, legújabb könyvek, az érdeklődési körök alapján ajánlott könyvek, vásárlások listája, rendelés PDF-e-számlával, kapcsolatfelvételi űrlap.
- Adminisztrátori oldal: könyvek, szerzők és felhasználók kezelése (adminisztrátor felvételével együtt), diagramok a főablakon.
- A jelszavak BCrypt-hash-sel tárolódnak.

## Könyvtárszerkezet

```
Szakdolgozat/      a dolgozat (.docx; korábbi PDF-változatok, korrektúrázott változatok),
                   képernyőképek (Kepek/), használati eset és adatmodell diagramok (UseCase/, ArgoUML .zargo)
Implementacio/     Visual Studio 2017 megoldás: WPF-alkalmazás és egységteszt-projekt
  .../FelhasznaltForrasok/FelhasznaltForrasok.md   felhasznált források és licencek
Adatbazis/         SQL Server-mentések (.bak), 2019. február–május
```

A dolgozat legutóbb frissített szövege (2019. június): `Szakdolgozat/Jelenlegi/0519/szakdolgozatSZTEBozsikArmandViktor.docx`.

## Technológia

- C#, WPF, .NET Framework 4.6.1, Visual Studio 2017.
- Microsoft SQL Server 2017, LINQ to SQL (`AdatbazisOsztaly.dbml`).
- NuGet-csomagok: BCrypt.Net-Next 3.1.3, Extended WPF Toolkit 3.5.0, FontAwesome.WPF 4.7.0.9, iTextSharp 5.5.13, LiveCharts és LiveCharts.Wpf 0.9.7.
- Egységteszt-projekt MSTest keretrendszerrel.

## Futtatás

1. Windows alatt állítsa vissza az `Adatbazis/` mappa egyik mentését (a legfrissebb a `0514.bak`) egy helyi SQL Server-példányra `KONYVESBOLT` nevű adatbázisként. Az `App.config` kapcsolati karakterlánca az alapértelmezett helyi példányt (`Data Source=.`) és Windows-hitelesítést használ.
2. Nyissa meg Visual Studióban az `Implementacio/Szakdolgozat_Implementacio_BozsikArmandViktor/Szakdolgozat_Implementacio_BozsikArmandViktor.sln` fájlt, állítsa vissza a NuGet-csomagokat, majd fordítsa és futtassa.
3. Az e-mailes funkciók (elfelejtett jelszó, kapcsolatfelvétel, e-számla) a mögöttes kódfájlokba írt SMTP-beállításokat használják. Használat előtt cserélje le őket a sajátjára.
4. A felület nyelve magyar (az eredeti) vagy angol. Alapértelmezésben az alkalmazás a Windows megjelenítési nyelvét követi: magyar Windowson magyar, egyébként angol. Adott nyelv kényszerítéséhez indítsa `--lang hu` vagy `--lang en` kapcsolóval, vagy állítsa az `App.config` `UiLanguage` beállítását `hu` vagy `en` értékre. A parancssori kapcsoló erősebb a beállításnál.

Mostanában nem lett újra kipróbálva.

## Tesztadatok

Az adatbázis felhasználói rekordjai a [Fake Name Generator](https://www.fakenamegenerator.com/) segítségével készültek, nem valós személyek. A Fake Name Generator identitásai GNU GPLv3 és CC BY-SA 3.0 US kettős licenc alatt állnak, és forrásmegjelölést kérnek. A részletek a `FelhasznaltForrasok.md` fájlban vannak.

## Állapot

2019-ben elkészült. Referenciának megőrizve, nem karbantartott.

- A felület magyar (az eredeti szövegek, ékezetek nélkül, ahogy a kódban is) és angol. A szövegek a `Properties/Strings.resx` (magyar, semleges) és a `Properties/Strings.en.resx` (angol) fájlban vannak. Az e-mailek és a PDF e-számla magyarul maradnak.
- Az angol felület 2026 decemberében készült, és csak fordítva lett, futtatva nem; lásd a „Futtatás” részt.
- Élő demó nincs, és demó-belépés sincs dokumentálva; a futtatáshoz Windows,
  SQL Server és Visual Studio kell, a fent leírt módon.

## Licenc

Licencfájl nincs mellékelve. Minden jog fenntartva. A külső csomagokra és a generált tesztadatokra saját licencük vonatkozik.

## Szerző

Bozsik Armand Viktor
