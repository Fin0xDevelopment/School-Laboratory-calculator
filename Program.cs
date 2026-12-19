using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projekt1_nrAlbumu
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // deklaracja zmiennej dla przechowania kodu naciśniętego klawisza
            ConsoleKeyInfo WybranaFunkcjonalonosc;

            // konfigurowanie okna konsoli
            Console.SetWindowSize(125, 30);
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            // wizualizacja interfejsu programu
            do
            {
                // Wypisanie metryki Projektu Nr 1

                Console.WriteLine("\n\n\t\tProjekt Nr 1");
                Console.WriteLine("\tumożliwia wielokrotne obliczanie wybranych wielkosci " +
                    "matematycznych");

                // Wypisanie Menu
                Console.WriteLine("\n\tMenu Projektu Nr 1");

                // wypisanie pozycji Menu
                Console.WriteLine("\n\tA. Kalkulator Laboratoryjny");
                Console.WriteLine("\n\tB. Kalkulator Indywidualny");
                Console.WriteLine("\n\tX. Zakończenie działania programu");

                // Podpowiedź dla Użytkownika
                Console.WriteLine("\n\n\tNaciśnij jeden z klawiszy: A, B lub X dla wybrania wymaganej funkcjonalności: ");

                // Wczytanie kodu naciśniętego klawisza
                WybranaFunkcjonalonosc = Console.ReadKey();

                // Rozpoznanie wybranej funkcjonalności
                if (WybranaFunkcjonalonosc.Key == ConsoleKey.A)
                    // przejście do kalkulatora Laboratoryjnego 
                    KalkulatorLaboratoryjny();
                else
                    if (WybranaFunkcjonalonosc.Key == ConsoleKey.B)
                        // przejście do kalkulatora Indywidualnego
                        KalkulatorIndywidualny();
                    else
                        if (WybranaFunkcjonalonosc.Key != ConsoleKey.X)
                            // sygnalizacja błędu: omyłkowo został naciśnięty inny klawisz niż A, B lub X
                            Console.WriteLine("\n\n\tERROR: omyłkowo został naciśnięty klawisz, inny niż A, B lub X.");

                // zakończnie zapisu instrukcji iteracyjnej: do_while
            } while (WybranaFunkcjonalonosc.Key != ConsoleKey.X);

            // Zakończenie działania programu 
            Console.WriteLine("\n\n\tDziałanie programu zostało zakończone!");
            Console.WriteLine("\n\tKalkulator laboratoryjny - projekt studencki");
            Console.WriteLine("\n\tData: {0}", DateTime.Now);

            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu, naciśnij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();


        }

        // Deklaracja regionu (pojemnika) dla deklarowanych Kalkulatorów
        #region Deklaracje Kalkulatorów

        // Działanie kalkulatora laboratoryjnego
        static void KalkulatorLaboratoryjny()
        {

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

            //// Wypisanie komunikatu o statusie prac
            //Console.Write("\n\n\tDziałanie w tle...");

            //Implementacja Kalkulatora laboratoryjnego
            // deklaracje zmiennej dla przechowania "kodu" wciśniętego klawisza
            ConsoleKeyInfo WybranaFunkcjonalnosc;

            // wizualizacja menu Kalkulatora Laboratoryjnego
            do
            {
                Console.WriteLine("\n\n\tMenu Kalkulatora Laboratoryjnego");
                Console.WriteLine("\n\n\tA. Wyznaczenie sumy wyrazów ciągu liczbowego");
                Console.WriteLine("\n\n\tB. Wyznaczenie pierwiastków równania kwadratowego");
                Console.WriteLine("\n\n\tC. Funkcja - wyznaczanie wartości wielomianu");
                Console.WriteLine("\n\n\tD. Wyznaczenie pierwiastków równania kwadratowego");
                // ...
                Console.WriteLine("\n\tX. Zamknięcie kalkulatora laboratoryjnego");

                // wypisanie odpowiedzi dla Użytkownika
                Console.WriteLine("\n\n\tNaciśnij jeden z  klawiszy: A, B, C, lub X dla wybrania wybranych funkcjonalności: ");

                // wczytanie kodu naciśniętego klawisza
                WybranaFunkcjonalnosc = Console.ReadKey();

                // rozpoznanie wybranej funkcjonalności 
                switch (WybranaFunkcjonalnosc.Key)
                {
                    case ConsoleKey.A: // wywołanie metody obliczeniwej sumę wyrazów ciągu liczbowego 
                        SumaWyrazowCiaguLiczbowego();
                        break;
                    case ConsoleKey.B: // wywołanie metody wyznaczającej wartości pierwiastków równania kwadratowego
                        WyznaczeniePierwiastkowRownaniaKwadratowego();         //    PierwiastkiRownania();
                        break;
                    case ConsoleKey.C: //
                        WyznaczenieWartosciWielomianu();    //
                        break;
                    // ... Pozostałe case'y
                    default:
                        if (WybranaFunkcjonalnosc.Key != ConsoleKey.X)
                            Console.WriteLine("\n\n\t ERROR: Omyłkowo został naciśnięty inny klawisz ");
                        break;
                }
            } while (WybranaFunkcjonalnosc.Key != ConsoleKey.X);

            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu kliknij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli z metody Main

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();
        }
        #endregion

        //deklaracja nowego Regionu dla mmetod Kalkulatora Laboratoryjego
        #region Metody kalkulatora Laboratoryjnego
        static void SumaWyrazowCiaguLiczbowego()
        {
            // zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.Gray;
            Console.ForegroundColor = ConsoleColor.Black;
            // zresetowanie atrybutow konsoli
            Console.Clear();

            //wypisanie potwierdzenia wybranej funkcji
            Console.WriteLine("\n\n\t Wybrana funkcjonalonsc A: Wyznacznie sumy wyrazow ciągu liczbowego");

            //deklaracja zmiennych dla przechowywania wczytanych danych wyjsciowych
            ushort N;
            float a, Suma;

            // wczytanie licznosci ciagu liczbowego
            //WERSJA 1
            do
            {
                //wypisanie zaproszenia do podania liczności ciągu liczbowego
                Console.WriteLine("\n\tPodaj liczność ciągu liczbowego: ");
                N = ushort.Parse(Console.ReadLine());

                //sprawdzenie warunku wejściowego, czy N > 0
                if (N == 0)
                    Console.WriteLine("\n\tERROR: Liczność ciągu liczbowego nie może być równa ZERO (0)");

            } while (N == 0);
            //tutaj na pewno: N > 0
            //obliczanie sumy wyrazów ciągu liczbowego 
            Suma = 0.0F; //ustalenie początkowego stanu obliczeń
            for (int i = 0; i <= N; i++)
            {
                // wypisanie zaproszenia do podania i-tego wyrazu ciągu liczbowego 
                Console.Write("\n\tPodaj wartość {0}-ego wyrazu ciągu liczbowego: ", i);
                a = float.Parse(Console.ReadLine());
                // iteracyjne sumowanie wyrazu ciągu liczbowego
                Suma = Suma + a;

            }
            //wypisanie wyniku olbiczeń 
            Console.WriteLine("\n\n\tWYNIK OBLICZEŃ: suma wyrazów ciągu liczbowego o liczności N = {0} jest równa: Suma = {1, 6:F2}", N, Suma);

            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli z metody Main

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

        }

        static void WyznaczeniePierwiastkowRownaniaKwadratowego()
        {
            // Zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            // Zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();



        }

        static void WyznaczenieWartosciWielomianu()
        {
            // Zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;

            // Zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

            // Potwierdzenie wybranej funkcjonalnosci
            Console.WriteLine("\n\n\tWybrana funkcjonalność: obliczenie wartości wielomianu n-tego stopnia wedlug schematu Hornera");

            // Zmienne
            ushort n;
            float a;
            float X, Wx;
            string TextZaproszenia;

            // Wczytanie stopnia wielomianu
            do
            {
                n = WczytajLiczbeNaturalna("Podaj stopien wielomianu n = ");

                // Sprawdzenie
                if (n == 0)
                    Console.WriteLine("\n\tERROR: stopień wielomianu powinien spełniać warunek n > 0");

            } while (n == 0);

            // wczytanie wartosci zmiennej niezaleznej x
            X = WczytajLiczbeRzeczywista("Podaj wartość zmiennej niezaleznej x = ");

            // obliczenie wartości wielomianu
            Wx = 0.0F; // stan poczatkowy

            for (ushort i = 0; i <= n; i++)
            {
                // tekst zaproszenia
                TextZaproszenia = string.Format("Podaj wartość {0}-tego współczynnika wielomianu: ", (n - 1));

                a = WczytajLiczbeRzeczywista(TextZaproszenia);

                // iteracyjne obliczanie wartosci wielomianu
                Wx = Wx * X + a;

            }

            // wypisanie wyniku
            Console.WriteLine("\n\n\tWYNIKI (1 sposob): wartosc wielomianu" + "-ego stopnia jest równa: " + Wx);
            Console.WriteLine("\n\n\tWYNIKI (2 sposob): wartosc wielomianu" + $"{n}-ego stopnia jest równa: {Wx}");
            Console.WriteLine("\n\n\tWYNIKI (3 sposob): wartosc wielomianu" + "stopnia: {0} jest rowna: {1, 8:F3}", n, Wx);

            Console.WriteLine("\n\n\tDla kontynuacji dzialania programu nacisnij dowolny klawisz");
            Console.ReadKey();

            Console.BackgroundColor = ConsoleColor.Cyan;



        }

        #region Metody pomocnicze
        //metody pomocnicze
        static ushort WczytajLiczbeNaturalna(string TextZaproszenia)
        {
            ushort N;
            string Zaproszenie = "\n\t" + TextZaproszenia + ": ";
            Console.WriteLine(Zaproszenie);

            while (!ushort.TryParse(Console.ReadLine(), out N))
            {
                Console.WriteLine("\n\tERROR: w podanej liczbie wystąpił zły znak");

                // Wymuszenie podania liczby jeszcze raz
                Console.WriteLine(Zaproszenie);

            }
            return N;
        }

        static float WczytajLiczbeRzeczywista(string TextZaproszenia)
        {
            float Liczba;

            string Zaproszenie = "\n\t" + TextZaproszenia + ": ";
            Console.WriteLine(Zaproszenie);

            while (!float.TryParse(Console.ReadLine(), out Liczba))
            {
                Console.WriteLine("\n\tERROR: w podanej liczbie wystąpił zły znak");

                // Wymuszenie podania liczby jeszcze raz
                Console.WriteLine(Zaproszenie);

            }

            // zwrotne przekazanie wyniku
            return Liczba;

        }

        #endregion

        // Działanie kalkulatora Indywidualnego
        static void KalkulatorIndywidualny()
        {

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.DarkYellow;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

            //// Wypisanie komunikatu o statusie prac
            //Console.Write("\n\n\tDziałanie w tle...");

            //Implementacja Kalkulatora laboratoryjnego
            // deklaracje zmiennej dla przechowania "kodu" wciśniętego klawisza
            ConsoleKeyInfo WybranaFunkcjonalnosc;

            // wizualizacja menu Kalkulatora Laboratoryjnego
            do
            {
                Console.WriteLine("\n\n\tMenu Kalkulatora indywidualnego");
                Console.WriteLine("\n\n\tA. Obliczenie średniej harmonicznej wyrazów ciągu liczbowego z przedziału: [d, g]");
                Console.WriteLine("\n\n\tB. Obliczenie ceny jednostki paszy (według średniej ważonej) składającej się (utworzonej)\n\tz kilku składników");
                Console.WriteLine("\n\n\tC. Wyznaczenie (alternatywnymi algorytmami) największego wspólnego dzielnika dwóch liczb: NWD(a, b)");
                Console.WriteLine("\n\n\tD. Wyznaczenie (alternatywnymi algorytmami) wszystkich liczb pierwszych (ang. primes) z podanego\n\tprzedziału: [d, g]");
                Console.WriteLine("\n\n\tE. Wyznaczenie (alternatywnymi algorytmami) pierwiastka kwadratowego liczb z podanego przedziału\n\tliczbowego: [d, g]");
                Console.WriteLine("\n\n\tF. Podnoszenie (alternatywnymi algorytmami) do potęgi liczby z podanego przedziału liczbowego: [d, g]");
                Console.WriteLine("\n\n\tG. Konwersja (alternatywnymi algorytmami) znakowego zapisu liczby (typu: short, int i float) zapisanej\n\tw systemie liczbowym o podstawie 'p' na równoważną liczbę (typu: short, int i float) zapisaną znakowo\n\tw systemie liczbowym o podstawie liczbowej 'q'");
                Console.WriteLine("\n\n\tH. Zaszyfruj (alternatywnymi algorytmami) podany tekst (napis) znakowy");
                // ...
                Console.WriteLine("\n\tX. Zamknięcie kalkulatora laboratoryjnego");

                // wypisanie odpowiedzi dla Użytkownika
                Console.WriteLine("\n\n\tNaciśnij jeden z  klawiszy: A, B, C, D, E, F, G, H lub X dla wybrania wybranych funkcjonalności: ");

                // wczytanie kodu naciśniętego klawisza
                WybranaFunkcjonalnosc = Console.ReadKey();

                // rozpoznanie wybranej funkcjonalności 
                switch (WybranaFunkcjonalnosc.Key)
                {
                    case ConsoleKey.A: // obliczanie średniej harmonicznej 
                        bkSredniaHarmoniczna();
                        break;
                    case ConsoleKey.B: // obliczenie ceny paszy
                        bkCenaPaszy();
                        break;
                    case ConsoleKey.C: // nwd
                        bkNWD();
                        break;
                    case ConsoleKey.D:
                        bkLiczbyPierwsze();
                        break;
                    case ConsoleKey.E:
                        bkPierwiastekKwadratowy();
                        break;
                    case ConsoleKey.F:
                        bkPotęgiLiczby();
                        break;
                    case ConsoleKey.G:
                        bkKonwersjaSystemow();
                        break;
                    case ConsoleKey.H:
                        bkSzyfrowanieTekstu();
                        break;
                    // ... Pozostałe case'y
                    default:
                        if (WybranaFunkcjonalnosc.Key != ConsoleKey.X)
                            Console.WriteLine("\n\n\t ERROR: Omyłkowo został naciśnięty inny klawisz ");
                        break;
                }
            } while (WybranaFunkcjonalnosc.Key != ConsoleKey.X);

            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu kliknij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli z metody Main

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

        }

        //deklaracja nowego Regionu dla mmetod Kalkulatora indywidualnego
        #region Metody kalkulatora Indywidualnego

        // Średnia Harmoniczna
        static void bkSredniaHarmoniczna()
        {

            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            // zresetowanie atrybutow konsoli
            Console.Clear();

            // Wypisanie potwierdzenia wybranej funkcji
            Console.WriteLine("\n\n\t Wybrana funkcjonalonsc A: Obliczenie średniej harmonicznej wyrazów ciągu liczbowego z przedziału: [d, g]");

            // Wypisanie prośby o podanie wyrazów z ciągu liczbowego
            Console.WriteLine("\n\tPodaj liczność ciągu liczbowego");

            // Wczytanie liczności ciągu liczbowego (składników średniej harmonicznej)
            ushort N = ushort.Parse(Console.ReadLine());
            
            // Deklaracje zmiennych
            float bkMianownik = 0.0F; //dla obliczen mianownika
            float bkSredniaHarmoniczna; //dla przechowania obliczen
            float bka; //deklaracja zmiennej 'a' dla przechowania wartości wyrazu ciągu liczbowego

            // Wczytanie wyrazów ciągu liczbowego oraz obliczanie wartości mianownika średniej harmonicznej
            for (int i = 1; i <= N; i++)
            {
                // Wczytanie wyrazu ciagu
                do
                {
                    Console.WriteLine("\n\tPodaj n-ty wyraz ciągu liczbowego");
                    bka = WczytajLiczbeRzeczywista();

                    // Sprawdzenie warunku wejscia
                    if (bka < 0.0F)
                    {
                        // Sygnalizacja błędu
                        Console.WriteLine("\n\tERROR: Wyraz ciągu liczbowego 'a' nie może być równy zero");
                    }

                }
                while (bka <= 0.0F);
                bkMianownik = bkMianownik + (1.0F / bka);
            }
            bkSredniaHarmoniczna = N / bkMianownik;

            // Wypisanie wyniku
            Console.WriteLine($"\n\tWynik: średnia harmoniczna = {bkSredniaHarmoniczna:F2}");


            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli z metody Main

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

        }

        // metoda TryParse tekst na liczbę.
        static float WczytajLiczbeRzeczywista()
        {
            float Wynik;
            while (!float.TryParse(Console.ReadLine(), out Wynik))
            {
                Console.Write("\n\tERROR: Wprowadzono niepoprawny znak! Podaj poprawną liczbę: ");
            }
            return Wynik;
        }

        // Cena jednostki paszy
        static void bkCenaPaszy()
        {

            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            // zresetowanie atrybutow konsoli
            Console.Clear();

            // Wypisanie potwierdzenia wybranej funkcji
            Console.WriteLine("\n\n\t Wybrana funkcjonalonsc B: Obliczenie ceny jednostki paszy (według średniej ważonej) składającej się (utworzonej)\n\tz kilku składników");

            Console.Write("\n\tPodaj liczbę składników paszy: ");
            ushort N = ushort.Parse(Console.ReadLine());

            // Zmienne
            float bkLicznik = 0.0F; // wartość
            float bkMianownik = 0.0F; // waga
            float bkCenaSkladnika;
            float bkMasaSkladnika;
            float bkSredniaWazona;

            // Wczytanie ceny skladnikow
            for (int i = 1; i <= N; i++)
            {
                
                // podanie ceny składnika
                do
                {
                    Console.WriteLine($"\n\tPodaj cene {i}-ego składnika paszy: ");
                    bkCenaSkladnika = WczytajLiczbeRzeczywista();

                    if (bkCenaSkladnika <= 0.0F)
                    {
                        Console.WriteLine("\n\tERROR: Cena musi być większa od zera!");
                    }
                }
                while (bkCenaSkladnika <= 0.0F);

                // podanie masa składnika
                do
                {
                    Console.WriteLine($"\n\tPodaj mase {i}-ego składnika paszy: ");
                    bkMasaSkladnika = WczytajLiczbeRzeczywista();

                    if (bkMasaSkladnika <= 0.0F)
                    {
                        Console.WriteLine("\n\tERROR: Masa składnika musi być większa od zera!");
                    }
                }
                while (bkMasaSkladnika <= 0.0F);

                bkLicznik = bkLicznik + bkCenaSkladnika * bkMasaSkladnika;
                bkMianownik = bkMianownik + bkMasaSkladnika;
            }

            bkSredniaWazona = bkLicznik / bkMianownik;

            Console.WriteLine($"\n\tWynik: średnia ważona ceny 1 jednostki paszy = {bkSredniaWazona:F2}");

            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli z metody Main

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

        }

        // Najwiekszy wspolny dzielnik
        static void bkNWD()
        {

            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            // Zresetowanie atrybutow konsoli
            Console.Clear();

            // Wypisanie potwierdzenia wybranej funkcji
            Console.WriteLine("\n\n\t Wybrana funkcjonalonsc C: Wyznaczenie (alternatywnymi algorytmami) największego wspólnego dzielnika dwóch liczb: NWD(a, b)\n\tz kilku składników");

            // Zmienne
            int a;
            int b;

            // Prośba o podanie pierwszej liczby
            do
            {
                Console.WriteLine("\n\tPodaj pierwszą liczbę dodatnią: ");
                a = int.Parse(Console.ReadLine());
                if (a <= 0) Console.WriteLine("\n\tERROR: Liczba musi być większa od zera!");
            } while (a <= 0);

            // Prośba o podanie drugiej liczby
            do {
                Console.WriteLine("\n\tPodaj drugą liczbę dodatnią: ");
                b = int.Parse(Console.ReadLine());
                if (b <= 0) Console.WriteLine("\n\tERROR: Liczba musi być większa od zera!");
            } while (b <= 0);

            // Menu wyboru algorytmu
            Console.WriteLine("\n\tWybierz algorytm obliczania NWD:");
            Console.WriteLine("\n\t1. Algorytm z odejmowaniem");
            Console.WriteLine("\n\t2. Algorytm z resztą z dzielenia (modulo)");
            Console.Write("\n\tTwój wybór (1 lub 2): ");

            // Odczytanie wyboru
            ConsoleKeyInfo WyborAlgorytmu = Console.ReadKey();

            switch (WyborAlgorytmu.Key)
            {
                case ConsoleKey.D1:
                    // Algorytm 1: Odejmowanie
                    while (a != b)
                    {
                        if (a > b)
                            a -= b;
                        else
                            b -= a;
                    }
                    Console.WriteLine($"\n\n\tNajwiększy wspólny dzielnik (NWD) to: {a}");
                    break;

                case ConsoleKey.D2:
                    // Algorytm 2: Reszta z dzielenia modulo
                    int reszta;
                    while (b != 0)
                    {
                        reszta = a % b;
                        a = b;
                        b = reszta;
                    }
                    // Wypisanie wyniku
                    Console.WriteLine($"\n\n\tNajwiększy wspólny dzielnik (NWD) to: {a}");
                    break;

                default:
                    Console.WriteLine("\n\n\tERROR: Omyłkowo został naciśnięty inny klawisz. Brak obliczeń.");
                    break;
            }

            // Chwilowe zatrzymanie okna konsoli (czyli programu)
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");

            // Wczytanie kodu naciśniętego klawisza
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli z metody Main

            // zmiana kolorów okna konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;

            // zresetowanie ustawień właściwości (atrybutu) Konsoli
            Console.Clear();

        }

        static void bkLiczbyPierwsze()
        {
            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("\n\n\tWybrana funkcjonalnosc D: Wyznaczenie (alternatywnymi algorytmami) wszystkich liczb pierwszych z\n\tpodanego przedziału [d, g]");

            int d; // d = dolna granica
            int g; // g = górna granica

            // Wczytanie dolnej granicy
            do
            {
                Console.Write("\n\tPodaj dolną granicę przedziału 'd' (musi być >= 2): ");
                // Odczytanie dolnej granicy
                d = int.Parse(Console.ReadLine());
                if (d < 2) Console.WriteLine("\n\tERROR: Najmniejsza liczba pierwsza to 2!");
            } while (d < 2);

            // Wczytanie górnej granicy
            do
            {
                Console.Write($"\n\tPodaj górną granicę przedziału 'g' (musi być > {d}): ");
                // Odczytanie górnej granicy
                g = int.Parse(Console.ReadLine());
                if (g < d) Console.WriteLine("\n\tERROR: Górna granica musi być większa od dolnej!");
            } while (g < d);

            // Menu wyboru algorytmu
            Console.WriteLine("\n\tWybierz algorytm sprawdzania liczb pierwszych:");
            Console.WriteLine("\n\t1. Tradycyjny (dzielenie przez wszystkie liczby do n-1)");
            Console.WriteLine("\n\t2. Zoptymalizowany (dzielenie tylko do pierwiastka z n)");
            Console.Write("\n\tTwój wybór (1 lub 2): ");

            ConsoleKeyInfo WyborAlgorytmu = Console.ReadKey();
            Console.WriteLine("\n\n\tZnalezione liczby pierwsze w przedziale:");

            switch (WyborAlgorytmu.Key)
            {
                case ConsoleKey.D1:
                    // Algorytm 1: Tradycyjny
                    for (int i = d; i <= g; i++)
                    {
                        bool czyPierwsza = true;
                        for (int j = 2; j < i; j++)
                        {
                            if (i % j == 0)
                            {
                                czyPierwsza = false;
                                break; // Przerwanie pętli
                            }
                        }
                        if (czyPierwsza) Console.Write($"{i}, ");
                    }
                    break;

                case ConsoleKey.D2:
                    // Algorytm 2: sprawdza do momentu, gdy j*j <= i
                    for (int i = d; i <= g; i++)
                    {
                        bool czyPierwsza = true;
                        for (int j = 2; j * j <= i; j++)
                        {
                            if (i % j == 0)
                            {
                                czyPierwsza = false;
                                break;
                            }
                        }
                        if (czyPierwsza) Console.Write($"{i}, ");
                    }
                    break;

                default:
                    Console.WriteLine("\n\tERROR: Omyłkowo został naciśnięty inny klawisz. Brak obliczeń.");
                    break;
            }

            // Chwilowe zatrzymanie okna konsoli
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
        }

        static void bkPierwiastekKwadratowy()
        {
            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("\n\n\tWyznaczenie (alternatywnymi algorytmami) pierwiastka kwadratowego liczb z podanego przedziału liczbowego: [d, g]");

            // Zmienne
            int d; // d = dolna granica
            int g; // g = górna granica
            double epsilon = 0.00001; // Dokładność obliczeń

            // Wczytanie dolnej granicy
            do
            {
                Console.Write("\n\tPodaj dolną granicę przedziału 'd': ");
                // Odczytanie dolnej granicy
                d = int.Parse(Console.ReadLine());
                if (d < 0) Console.WriteLine("\n\tERROR: Liczba nie może być ujemna!");
            } while (d < 0);

            // Wczytanie górnej granicy
            do
            {
                Console.Write($"\n\tPodaj górną granicę przedziału 'g' (musi być >= {d}): ");
                // Odczytanie górnej granicy
                g = int.Parse(Console.ReadLine());
                if (g <= d) Console.WriteLine("\n\tERROR: Górna granica musi być większa od dolnej!");
            } while (g <= d);

            // Menu wyboru algorytmu
            Console.WriteLine("\n\tWybierz algorytm obliczania pierwiastka kwadratowego:");
            Console.WriteLine("\n\t1. Metoda biblioteczna (Math.Sqrt)");
            Console.WriteLine("\n\t2. Metoda numeryczna Herona (Newtona-Raphsona)");
            Console.Write("\n\tTwój wybór (1 lub 2): ");

            // Wypisanie wyniku
            ConsoleKeyInfo WyborAlgorytmu = Console.ReadKey();
            Console.WriteLine("\n\n\tWyniki obliczeń w przedziale [d, g]:");

            // Algorytmy
            switch (WyborAlgorytmu.Key)
            {
                case ConsoleKey.D1:
                    // Algorytm 1
                    for (int i = d; i <= g; i++)
                    {
                        var pierwiastek = Math.Sqrt(i);
                        Console.WriteLine($"\tSqrt({i}) = {pierwiastek:F4}");
                    }
                    break;

                case ConsoleKey.D2:
                    // Algorytm 2
                    for (int i = d; i <= g; i++)
                    {
                        if (i == 0)
                        {
                            Console.WriteLine($"\tSqrt(0) = 0.0000");
                            continue;
                        }

                        // Przybliżenie początkowe
                        var x = i / 2.0;
                        if (x == 0) x = 1.0;

                        // Wzór Herona
                        while (Math.Abs(x - (i / x)) > epsilon)
                        {
                            x = (x + (i / x)) / 2.0;
                        }

                        Console.WriteLine($"\tSqrt({i}) = {x:F4}");
                    }
                    break;

                default:
                    // Wyświetlenie błędu
                    Console.WriteLine("\n\tERROR: Omyłkowo został naciśnięty inny klawisz");
                    break;
            }

            // Chwilowe zatrzymanie okna konsoli
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
        }

        static void bkPotęgiLiczby()
        {
            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("\n\n\tWybrana funkcjonalnosc F: Podnoszenie (alternatywnymi algorytmami) do potęgi liczby z przedziału [d, g]");

            // Zmienne
            int d; // d = dolna granica
            int g; // g = górna granica
            int k; // liczba całkowita

            // Wczytanie dolnej granicy
            Console.Write("\n\tPodaj dolną granicę przedziału 'd': ");
            d = int.Parse(Console.ReadLine());

            // Wczytanie górnej granicy
            do
            {
                Console.Write($"\n\tPodaj górną granicę przedziału 'g' (musi być >= {d}): ");
                g = int.Parse(Console.ReadLine());
                if (g < d) Console.WriteLine("\n\tERROR: Górna granica nie może być mniejsza od dolnej!");
            } while (g < d);

            // Wczytanie wykładnika potęgi
            do
            {
                Console.Write("\n\tPodaj wykładnik potęgi 'k' (k >= 0): ");
                k = int.Parse(Console.ReadLine());
                if (k < 0) Console.WriteLine("\n\tERROR: Wykładnik potęgi musi być nieujemny!");
            } while (k < 0);

            // Wybór algorytmu
            Console.WriteLine("\n\tWybierz algorytm potęgowania:");
            Console.WriteLine("\n\t1. Metoda biblioteczna (Math.Pow)");
            Console.WriteLine("\n\t2. Własny algorytm iteracyjny (mnożenie w pętli)");
            Console.Write("\n\tTwój wybór (1 lub 2): ");

            // Odczytanie wyboru
            ConsoleKeyInfo WyborAlgorytmu = Console.ReadKey();

            // Wypisanie wyniku
            Console.WriteLine("\n\n\tWyniki potęgowania w przedziale [d, g]:");

            switch (WyborAlgorytmu.Key)
            {
                case ConsoleKey.D1:
                    // Algorytm 1
                    for (int i = d; i <= g; i++)
                    {
                        double wynik = Math.Pow(i, k);
                        Console.WriteLine($"\t{i}^{k} = {wynik}");
                    }
                    break;

                case ConsoleKey.D2:
                    // Algorytm 2
                    for (int i = d; i <= g; i++)
                    {
                        long wynik = 1;
                        for (int j = 1; j <= k; j++)
                        {
                            wynik *= i;
                        }
                        Console.WriteLine($"\t{i}^{k} = {wynik}");
                    }
                    break;

                default:
                    Console.WriteLine("\n\tERROR: Omyłkowo został naciśnięty inny klawisz.");
                    break;
            }

            // Chwilowe zatrzymanie okna konsoli
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
        }

        static void bkKonwersjaSystemow()
        {
            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("\n\n\tWybrana funkcjonalnosc G: Konwersja znakowego zapisu liczby z systemu 'p' na system 'q'");

            // Zmienne
            int p;
            int q;

            // Podstawa wejściowa
            do
            {
                Console.Write($"\n\tPodaj podstawę systemu wejściowego:  ");
                p = int.Parse(Console.ReadLine());
                if (p < 2 || p > 16) Console.WriteLine("\n\tERROR: Podstawa systemu musi być w przedziale od 2 do 16!");
            } while (p < 2 || p > 16);

            // Podstawa wyjściowa
            do
            {
                Console.Write("\n\tPodaj podstawę systemu docelowego ");
                q = int.Parse(Console.ReadLine());
                if (q < 0) Console.WriteLine("\n\tERROR: Podstawa musi być ujemna!");
            } while (q < 0);

            // 3. Wczytanie zapisu liczby
            Console.Write($"\n\tPodaj liczbę całkowitą w systemie o podstawie {p}: ");
            var bkLiczbaWejsciowa = Console.ReadLine().Trim().ToUpper();

            // 4. Menu wyboru algorytmu
            Console.WriteLine("\n\tWybierz algorytm konwersji do postaci dziesiętnej:");
            Console.WriteLine("\n\t1. Schemat Hornera");
            Console.WriteLine("\n\t2. Klasyczna suma wag potęg (pozycyjny)");
            Console.Write("\n\tTwój wybór (1 lub 2): ");

            ConsoleKeyInfo WyborAlgorytmu = Console.ReadKey();
            var bkWartoscDziesietna = 0;

            switch (WyborAlgorytmu.Key)
            {
                case ConsoleKey.D1:
                    // Algorytm 1 - hornera
                    for (int i = 0; i < bkLiczbaWejsciowa.Length; i++)
                    {
                        var znak = bkLiczbaWejsciowa[i];
                        var wartoscZnaku = (znak >= '0' && znak <= '9') ? (znak - '0') : (znak - 'A' + 10);
                        bkWartoscDziesietna = bkWartoscDziesietna * p + wartoscZnaku;
                    }
                    break;

                case ConsoleKey.D2:
                    // Algorytm 2 - suma wag poteg
                    int dlugosc = bkLiczbaWejsciowa.Length;
                    for (int i = 0; i < dlugosc; i++)
                    {
                        var bkZnak = bkLiczbaWejsciowa[i];
                        var bkWartoscZnaku = (bkZnak >= '0' && bkZnak <= '9') ? (bkZnak - '0') : (bkZnak - 'A' + 10);
                        var bkPotega = 1;
                        for (int j = 0; j < (dlugosc - 1 - i); j++)
                        {
                            bkPotega *= p;
                        }
                        bkWartoscDziesietna += bkWartoscZnaku * bkPotega;
                    }
                    break;

                default:
                    Console.WriteLine("\n\tERROR: Omyłkowo został naciśnięty inny klawisz.");
                    return;
            }

            var bkwynik = "";
            if (bkWartoscDziesietna == 0)
            {
                bkwynik = "0";
            }
            else
            {
                var temp = bkWartoscDziesietna;
                while (temp > 0)
                {
                    var bkReszta = temp % q;
                    var bkZnakReszty = (bkReszta < 10) ? (char)('0' + bkReszta) : (char)('A' + (bkReszta - 10));
                    bkwynik = bkZnakReszty + bkwynik;
                    temp /= q;
                }
            }

            Console.WriteLine($"\n\n\tLiczba {bkLiczbaWejsciowa}_({p}) w systemie o podstawie {q} wynosi: {bkwynik}_({q})");

            // Chwilowe zatrzymanie okna konsoli
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
        }

        static void bkSzyfrowanieTekstu()
        {
            // Zmiana kolorow okna konsoli
            Console.BackgroundColor = ConsoleColor.White;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();

            Console.WriteLine("\n\n\tWybrana funkcjonalnosc H: Szyfrowanie tekstu (alternatywnymi algorytmami)");

            Console.Write("\n\tPodaj tekst do zaszyfrowania: ");
            var bkJawnyTekst = Console.ReadLine();

            // Zmienne
            int p;
            int q;

            Console.WriteLine("\n\tWybierz algorytm szyfrowania:");
            Console.WriteLine("\n\t1. Szyfr Cezara (przesunięcie o stałą wartość klucza)");
            Console.WriteLine("\n\t2. Szyfrowanie symetryczne XOR");
            Console.Write("\n\tTwój wybór (1 lub 2): ");

            ConsoleKeyInfo WyborAlgorytmu = Console.ReadKey();
            var bkZaszyfrowanyTekst = "";

            switch (WyborAlgorytmu.Key)
            {
                case ConsoleKey.D1:
                    // Algorytm 1: Szyfr Cezara (klucz=3)
                    var bkKluczCezara = 3;
                    foreach (var c in bkJawnyTekst)
                    {
                        if (char.IsLetter(c))
                        {
                            var d = char.IsUpper(c) ? 'A' : 'a';
                            bkZaszyfrowanyTekst += (char)((((c + bkKluczCezara) - d) % 26) + d);
                        }
                        else
                        {
                            bkZaszyfrowanyTekst += c;
                        }
                    }
                    Console.WriteLine($"\n\n\tWynik szyfrowania (Szyfr Cezar, klucz={bkKluczCezara}): {bkZaszyfrowanyTekst}");
                    break;

                case ConsoleKey.D2:
                    // Algorytm 2: Szyfr XOR (klucz = 0x5A)
                    var bkKluczXor = 'K';
                    foreach (var c in bkJawnyTekst)
                    {
                        bkZaszyfrowanyTekst += (char)(c ^ bkKluczXor);
                    }
                    Console.WriteLine($"\n\n\tWynik szyfrowania (XOR, klucz='{bkKluczXor}'): {bkZaszyfrowanyTekst}");
                    break;

                default:
                    Console.WriteLine("\n\tERROR: Omyłkowo został naciśnięty inny klawisz.");
                    break;
            }

            // Chwilowe zatrzymanie okna konsoli
            Console.WriteLine("\n\n\tdla zakończenia działania programu naciśnij dowolny klawisz: ");
            Console.ReadKey();

            // Przywrócenie atrybutów Konsoli
            Console.BackgroundColor = ConsoleColor.Green;
            Console.ForegroundColor = ConsoleColor.Black;
            Console.Clear();
        }

        #endregion

        #endregion
    }
}
