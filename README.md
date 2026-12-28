Kalkulator kalorii

Opis aplikacji
Prosta aplikacja konsolowa w C# do liczenia dziennych kalorii. Pozwala tworzyć produkty (jedzenie i napoje), łączyć je w posiłki i porównywać sumę z ustawionym limitem kalorii.

Lista klas i interfejsów

ICalorieSource (interfejs) - określa wspólną metodę GetCalories() dla obiektów, które liczą kalorie.

FoodItem (klasa abstrakcyjna) - baza dla produktów.
Właściwości: Id, Name, CaloriesPer100
Metody: GetCalories(), GetInfo()

SolidFood - jedzenie stałe (w gramach).
Właściwości: Grams (plus dziedziczone z FoodItem)
Metody: GetCalories(), GetInfo()

Drink - napój (w mililitrach).
Właściwości: Milliliters (plus dziedziczone z FoodItem)
Metody: GetCalories(), GetInfo()

CalorieGoal - dzienny limit kalorii.
Właściwości: Id, Limit
Metody: SetLimit(int newLimit)

Meal - pojedynczy posiłek złożony z produktów.
Właściwości: Id, Name (plus prywatna lista items)
Metody: AddFood(FoodItem item), GetCalories(), ShowMeal()

DailyIntake - dzienny bilans kalorii.
Właściwości: Id, Goal (plus prywatna lista meals)
Metody: AddMeal(Meal meal), GetCalories(), GetRemaining(), ShowSummary()

Program - klasa startowa z metodą Main(), która tworzy przykładowe dane i wyświetla podsumowanie.

Relacje między klasami
Dziedziczenie: SolidFood i Drink dziedziczą po FoodItem.
Implementacja interfejsu: FoodItem, Meal i DailyIntake implementują ICalorieSource.
Kolekcja / agregacja: Meal ma listę List<FoodItem> items, a DailyIntake ma listę List<Meal> meals.
Przekazanie obiektu przez metodę: AddFood(FoodItem) oraz AddMeal(Meal).
Przekazanie obiektu przez konstruktor: DailyIntake przyjmuje obiekt CalorieGoal w konstruktorze.

Enkapsulacja: listy items, meals oraz liczniki nextId są prywatne (private), właściwości mają private set, a w konstruktorach i metodach jest walidacja (np. brak pustych nazw, brak ujemnych kalorii i wartości <= 0).
Dziedziczenie: klasy SolidFood i Drink dziedziczą po klasie ogólnej FoodItem i dodają własne pola (Grams, Milliliters).
Polimorfizm: metody GetCalories() i GetInfo() są nadpisane (override) w SolidFood i Drink. W Meal są wywoływane przez wspólny typ FoodItem.
Abstrakcja: interfejs ICalorieSource definiuje wspólny kontrakt na liczenie kalorii, a klasa abstrakcyjna FoodItem jest ogólnym szablonem produktu (nie można utworzyć jej obiektu bezpośrednio).

Użycie AIUżycie AI:
AI posłużyło jako wsparcie przy analizie wymagań zadania, redagowaniu opisu projektu oraz skonsultowaniu problemu z ucinaniem ułamków przy dzieleniu całkowitym (int) podczas przeliczania kalorii w klasach SolidFood i Drink.

